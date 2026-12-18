using NUnit.Framework;
using Moq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using ProjetoRPD.Api.Interface;
using ProjetoRPD.Api.Negocio;
using ProjetoRPD.Shared.Model.DiarioAlimentar;
using ProjetoRPD.Shared.Model.Enums;

namespace Conscientia.Tests
{
    [TestFixture]
    public class BLDiarioAlimentarTests
    {
        private Mock<IDiarioAlimentarRepositorio> _mockRepo;
        private BLDiarioAlimentar _blDiarioAlimentar;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IDiarioAlimentarRepositorio>();
            _blDiarioAlimentar = new BLDiarioAlimentar(_mockRepo.Object);
        }

        private static CriarDiarioAlimentarModel CriarModelValido()
        {
            return new CriarDiarioAlimentarModel
            {
                DataDiario = DateTime.Today,
                Refeicoes = new List<CriarRefeicaoDiarioModel>
                {
                    new CriarRefeicaoDiarioModel
                    {
                        Horario = new TimeSpan(7, 30, 0),
                        OQueComi = "Pão e café",
                        FomeInicio = 6,
                        SaciedadeFim = 7,
                        Emocoes = { EnumsSistema.EmocaoEnum.Alegria },
                        TiposFome = { EnumsSistema.TipoFomeEnum.Estomago },
                        SentimentoApos = "Satisfeito"
                    },
                    new CriarRefeicaoDiarioModel
                    {
                        Horario = new TimeSpan(12, 0, 0),
                        OQueComi = "Arroz, feijão e salada",
                        FomeInicio = 8,
                        SaciedadeFim = 9,
                        Emocoes = { EnumsSistema.EmocaoEnum.Ansiedade, EnumsSistema.EmocaoEnum.Culpa },
                        TiposFome = { EnumsSistema.TipoFomeEnum.Coracao, EnumsSistema.TipoFomeEnum.Boca },
                        SentimentoApos = "Pesado"
                    }
                }
            };
        }

        #region Testes do CriarDiario

        [Test]
        public void CriarDiario_JaExisteDiarioNaData_DeveLancarArgumentException()
        {
            // 1. Arrange
            var model = CriarModelValido();
            _mockRepo.Setup(repo => repo.ExisteDiarioNaData(3, model.DataDiario, null)).ReturnsAsync(true);

            // 2 & 3. Act e Assert
            var erro = Assert.ThrowsAsync<ArgumentException>(async () => await _blDiarioAlimentar.CriarDiario(model, 3));
            Assert.That(erro.Message, Is.EqualTo("Já existe um diário alimentar para esta data. Edite o diário existente."));
            _mockRepo.Verify(repo => repo.CriarDiario(It.IsAny<DiarioAlimentarModel>()), Times.Never);
            _mockRepo.Verify(repo => repo.CriarRefeicoes(It.IsAny<IEnumerable<RefeicaoDiarioModel>>()), Times.Never);
        }

        [Test]
        public async Task CriarDiario_DadosValidos_DeveSalvarDiarioERetornarComIdGerado()
        {
            // 1. Arrange
            var model = CriarModelValido();
            _mockRepo.Setup(repo => repo.ExisteDiarioNaData(3, model.DataDiario, null)).ReturnsAsync(false);
            _mockRepo.Setup(repo => repo.CriarDiario(It.IsAny<DiarioAlimentarModel>())).ReturnsAsync(10);

            // 2. Act
            var resultado = await _blDiarioAlimentar.CriarDiario(model, 3);

            // 3. Assert
            Assert.That(resultado.IdDiario, Is.EqualTo(10));
            Assert.That(resultado.IdUsuario, Is.EqualTo(3));
            Assert.That(resultado.DataDiario, Is.EqualTo(DateTime.Today));
            Assert.That(resultado.Refeicoes.Count, Is.EqualTo(2));
            _mockRepo.Verify(repo => repo.CriarDiario(It.IsAny<DiarioAlimentarModel>()), Times.Once);
        }

        [Test]
        public async Task CriarDiario_DeveVincularTodasAsRefeicoesAoIdDoDiarioCriado()
        {
            // 1. Arrange
            var model = CriarModelValido();
            List<RefeicaoDiarioModel>? refeicoesEnviadas = null;

            _mockRepo.Setup(repo => repo.ExisteDiarioNaData(3, model.DataDiario, null)).ReturnsAsync(false);
            _mockRepo.Setup(repo => repo.CriarDiario(It.IsAny<DiarioAlimentarModel>())).ReturnsAsync(10);
            _mockRepo.Setup(repo => repo.CriarRefeicoes(It.IsAny<IEnumerable<RefeicaoDiarioModel>>()))
                     .Callback<IEnumerable<RefeicaoDiarioModel>>(r => refeicoesEnviadas = r.ToList())
                     .Returns(Task.CompletedTask);

            // 2. Act
            await _blDiarioAlimentar.CriarDiario(model, 3);

            // 3. Assert
            Assert.That(refeicoesEnviadas, Is.Not.Null);
            Assert.That(refeicoesEnviadas!.Count, Is.EqualTo(2));
            Assert.That(refeicoesEnviadas.All(r => r.IdDiario == 10), Is.True, "Todas as refeições devem apontar para o diário criado.");
        }

        [Test]
        public async Task CriarDiario_DeveCopiarOsCamposDasRefeicoes()
        {
            // 1. Arrange
            var model = CriarModelValido();
            List<RefeicaoDiarioModel>? refeicoesEnviadas = null;

            _mockRepo.Setup(repo => repo.ExisteDiarioNaData(3, model.DataDiario, null)).ReturnsAsync(false);
            _mockRepo.Setup(repo => repo.CriarDiario(It.IsAny<DiarioAlimentarModel>())).ReturnsAsync(10);
            _mockRepo.Setup(repo => repo.CriarRefeicoes(It.IsAny<IEnumerable<RefeicaoDiarioModel>>()))
                     .Callback<IEnumerable<RefeicaoDiarioModel>>(r => refeicoesEnviadas = r.ToList())
                     .Returns(Task.CompletedTask);

            // 2. Act
            await _blDiarioAlimentar.CriarDiario(model, 3);

            // 3. Assert
            var origem = model.Refeicoes[1];
            var enviada = refeicoesEnviadas![1];
            Assert.That(enviada.Horario, Is.EqualTo(origem.Horario));
            Assert.That(enviada.OQueComi, Is.EqualTo(origem.OQueComi));
            Assert.That(enviada.FomeInicio, Is.EqualTo(origem.FomeInicio));
            Assert.That(enviada.SaciedadeFim, Is.EqualTo(origem.SaciedadeFim));
            Assert.That(enviada.Emocoes, Is.EquivalentTo(origem.Emocoes));
            Assert.That(enviada.TiposFome, Is.EquivalentTo(origem.TiposFome));
            Assert.That(enviada.SentimentoApos, Is.EqualTo(origem.SentimentoApos));
        }

        [Test]
        public async Task CriarDiario_SelecoesRepetidas_DeveEnviarSemDuplicidadeEEmOrdem()
        {
            // 1. Arrange
            var model = CriarModelValido();
            model.Refeicoes[0].Emocoes = new List<EnumsSistema.EmocaoEnum> { EnumsSistema.EmocaoEnum.Medo, EnumsSistema.EmocaoEnum.Alegria, EnumsSistema.EmocaoEnum.Medo };
            model.Refeicoes[0].TiposFome = new List<EnumsSistema.TipoFomeEnum> { EnumsSistema.TipoFomeEnum.Coracao, EnumsSistema.TipoFomeEnum.Olhos, EnumsSistema.TipoFomeEnum.Coracao };
            List<RefeicaoDiarioModel>? refeicoesEnviadas = null;

            _mockRepo.Setup(repo => repo.ExisteDiarioNaData(3, model.DataDiario, null)).ReturnsAsync(false);
            _mockRepo.Setup(repo => repo.CriarDiario(It.IsAny<DiarioAlimentarModel>())).ReturnsAsync(10);
            _mockRepo.Setup(repo => repo.CriarRefeicoes(It.IsAny<IEnumerable<RefeicaoDiarioModel>>()))
                     .Callback<IEnumerable<RefeicaoDiarioModel>>(r => refeicoesEnviadas = r.ToList())
                     .Returns(Task.CompletedTask);

            // 2. Act
            await _blDiarioAlimentar.CriarDiario(model, 3);

            // 3. Assert
            var enviada = refeicoesEnviadas![0];
            Assert.That(enviada.Emocoes, Is.EqualTo(new[] { EnumsSistema.EmocaoEnum.Alegria, EnumsSistema.EmocaoEnum.Medo }));
            Assert.That(enviada.TiposFome, Is.EqualTo(new[] { EnumsSistema.TipoFomeEnum.Olhos, EnumsSistema.TipoFomeEnum.Coracao }));
        }

        [Test]
        public async Task CriarDiario_DataComHorario_DeveSalvarSomenteAData()
        {
            // 1. Arrange
            var model = CriarModelValido();
            model.DataDiario = DateTime.Today.AddHours(15).AddMinutes(42);
            DiarioAlimentarModel? diarioEnviado = null;

            _mockRepo.Setup(repo => repo.ExisteDiarioNaData(3, model.DataDiario, null)).ReturnsAsync(false);
            _mockRepo.Setup(repo => repo.CriarDiario(It.IsAny<DiarioAlimentarModel>()))
                     .Callback<DiarioAlimentarModel>(d => diarioEnviado = d)
                     .ReturnsAsync(10);

            // 2. Act
            await _blDiarioAlimentar.CriarDiario(model, 3);

            // 3. Assert
            Assert.That(diarioEnviado!.DataDiario, Is.EqualTo(DateTime.Today));
        }

        #endregion


        #region Testes do BuscarDiariosProprios / BuscarDiariosDePaciente

        [Test]
        public async Task BuscarDiariosProprios_SemDiarios_DeveRetornarListaVaziaSemBuscarRefeicoes()
        {
            // 1. Arrange
            _mockRepo.Setup(repo => repo.BuscarDiariosPorUsuario(3)).ReturnsAsync(new List<DiarioAlimentarModel>());

            // 2. Act
            var resultado = await _blDiarioAlimentar.BuscarDiariosProprios(3);

            // 3. Assert
            Assert.That(resultado, Is.Empty);
            _mockRepo.Verify(repo => repo.BuscarRefeicoesPorUsuario(It.IsAny<int>()), Times.Never);
        }

        [Test]
        public async Task BuscarDiariosProprios_RepositorioRetornaNull_DeveRetornarListaVazia()
        {
            // 1. Arrange
            _mockRepo.Setup(repo => repo.BuscarDiariosPorUsuario(3)).ReturnsAsync((IEnumerable<DiarioAlimentarModel>)null!);

            // 2. Act
            var resultado = await _blDiarioAlimentar.BuscarDiariosProprios(3);

            // 3. Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.That(resultado, Is.Empty);
        }

        [Test]
        public async Task BuscarDiariosProprios_DeveAgruparRefeicoesEmSeusDiarios()
        {
            // 1. Arrange
            var diarios = new List<DiarioAlimentarModel>
            {
                new DiarioAlimentarModel { IdDiario = 1, IdUsuario = 3, DataDiario = DateTime.Today.AddDays(-1) },
                new DiarioAlimentarModel { IdDiario = 2, IdUsuario = 3, DataDiario = DateTime.Today },
                new DiarioAlimentarModel { IdDiario = 3, IdUsuario = 3, DataDiario = DateTime.Today.AddDays(-2) }
            };
            var refeicoes = new List<RefeicaoDiarioModel>
            {
                new RefeicaoDiarioModel { IdRefeicao = 10, IdDiario = 1 },
                new RefeicaoDiarioModel { IdRefeicao = 11, IdDiario = 1 },
                new RefeicaoDiarioModel { IdRefeicao = 12, IdDiario = 2 }
            };
            _mockRepo.Setup(repo => repo.BuscarDiariosPorUsuario(3)).ReturnsAsync(diarios);
            _mockRepo.Setup(repo => repo.BuscarRefeicoesPorUsuario(3)).ReturnsAsync(refeicoes);

            // 2. Act
            var resultado = (await _blDiarioAlimentar.BuscarDiariosProprios(3)).ToList();

            // 3. Assert
            Assert.That(resultado.Single(d => d.IdDiario == 1).Refeicoes.Select(r => r.IdRefeicao), Is.EquivalentTo(new[] { 10, 11 }));
            Assert.That(resultado.Single(d => d.IdDiario == 2).Refeicoes.Select(r => r.IdRefeicao), Is.EquivalentTo(new[] { 12 }));
            Assert.That(resultado.Single(d => d.IdDiario == 3).Refeicoes, Is.Empty, "Diário sem refeições deve vir com lista vazia, não nula.");
        }

        [Test]
        public async Task BuscarDiariosDePaciente_DeveBuscarPeloIdDoPaciente()
        {
            // 1. Arrange
            int idPaciente = 7;
            _mockRepo.Setup(repo => repo.BuscarDiariosPorUsuario(idPaciente))
                     .ReturnsAsync(new List<DiarioAlimentarModel> { new DiarioAlimentarModel { IdDiario = 1, IdUsuario = idPaciente } });
            _mockRepo.Setup(repo => repo.BuscarRefeicoesPorUsuario(idPaciente))
                     .ReturnsAsync(new List<RefeicaoDiarioModel> { new RefeicaoDiarioModel { IdRefeicao = 5, IdDiario = 1 } });

            // 2. Act
            var resultado = await _blDiarioAlimentar.BuscarDiariosDePaciente(idPaciente);

            // 3. Assert
            Assert.That(resultado.Single().Refeicoes.Single().IdRefeicao, Is.EqualTo(5));
            _mockRepo.Verify(repo => repo.BuscarDiariosPorUsuario(idPaciente), Times.Once);
            _mockRepo.Verify(repo => repo.BuscarRefeicoesPorUsuario(idPaciente), Times.Once);
        }

        #endregion


        #region Testes do AtualizarDiario

        [Test]
        public void AtualizarDiario_JaExisteOutroDiarioNaData_DeveLancarArgumentException()
        {
            // 1. Arrange
            var model = CriarModelValido();
            _mockRepo.Setup(repo => repo.ExisteDiarioNaData(3, model.DataDiario, 20)).ReturnsAsync(true);

            // 2 & 3. Act e Assert
            var erro = Assert.ThrowsAsync<ArgumentException>(async () => await _blDiarioAlimentar.AtualizarDiario(20, model, 3));
            Assert.That(erro.Message, Is.EqualTo("Já existe outro diário alimentar para esta data."));
            _mockRepo.Verify(repo => repo.EditarDiario(It.IsAny<DiarioAlimentarModel>()), Times.Never);
        }

        [Test]
        public void AtualizarDiario_DiarioNaoEncontradoOuDeOutroUsuario_DeveLancarKeyNotFoundException()
        {
            // 1. Arrange
            var model = CriarModelValido();
            _mockRepo.Setup(repo => repo.ExisteDiarioNaData(3, model.DataDiario, 20)).ReturnsAsync(false);
            _mockRepo.Setup(repo => repo.BuscarDiarioPorId(20, 3)).ReturnsAsync((DiarioAlimentarModel?)null);

            // 2 & 3. Act e Assert
            var erro = Assert.ThrowsAsync<KeyNotFoundException>(async () => await _blDiarioAlimentar.AtualizarDiario(20, model, 3));
            Assert.That(erro.Message, Is.EqualTo("Diário alimentar não encontrado."));
            _mockRepo.Verify(repo => repo.EditarDiario(It.IsAny<DiarioAlimentarModel>()), Times.Never);
            _mockRepo.Verify(repo => repo.ExcluirRefeicoesDoDiario(It.IsAny<int>()), Times.Never);
            _mockRepo.Verify(repo => repo.CriarRefeicoes(It.IsAny<IEnumerable<RefeicaoDiarioModel>>()), Times.Never);
        }

        [Test]
        public async Task AtualizarDiario_DadosValidos_DeveEditarExcluirRefeicoesAntigasEInserirNovas()
        {
            // 1. Arrange
            var model = CriarModelValido();
            DiarioAlimentarModel? diarioEnviado = null;
            List<RefeicaoDiarioModel>? refeicoesEnviadas = null;

            _mockRepo.Setup(repo => repo.ExisteDiarioNaData(3, model.DataDiario, 20)).ReturnsAsync(false);
            _mockRepo.Setup(repo => repo.BuscarDiarioPorId(20, 3)).ReturnsAsync(new DiarioAlimentarModel { IdDiario = 20, IdUsuario = 3 });
            _mockRepo.Setup(repo => repo.EditarDiario(It.IsAny<DiarioAlimentarModel>()))
                     .Callback<DiarioAlimentarModel>(d => diarioEnviado = d)
                     .Returns(Task.CompletedTask);
            _mockRepo.Setup(repo => repo.CriarRefeicoes(It.IsAny<IEnumerable<RefeicaoDiarioModel>>()))
                     .Callback<IEnumerable<RefeicaoDiarioModel>>(r => refeicoesEnviadas = r.ToList())
                     .Returns(Task.CompletedTask);

            // 2. Act
            await _blDiarioAlimentar.AtualizarDiario(20, model, 3);

            // 3. Assert
            Assert.That(diarioEnviado!.IdDiario, Is.EqualTo(20));
            Assert.That(diarioEnviado.IdUsuario, Is.EqualTo(3));
            Assert.That(refeicoesEnviadas!.Count, Is.EqualTo(2));
            Assert.That(refeicoesEnviadas.All(r => r.IdDiario == 20), Is.True);
            _mockRepo.Verify(repo => repo.EditarDiario(It.IsAny<DiarioAlimentarModel>()), Times.Once);
            _mockRepo.Verify(repo => repo.ExcluirRefeicoesDoDiario(20), Times.Once);
            _mockRepo.Verify(repo => repo.CriarRefeicoes(It.IsAny<IEnumerable<RefeicaoDiarioModel>>()), Times.Once);
        }

        [Test]
        public async Task AtualizarDiario_DeveExcluirRefeicoesAntesDeInserirAsNovas()
        {
            // 1. Arrange
            var model = CriarModelValido();
            var ordemChamadas = new List<string>();

            _mockRepo.Setup(repo => repo.ExisteDiarioNaData(3, model.DataDiario, 20)).ReturnsAsync(false);
            _mockRepo.Setup(repo => repo.BuscarDiarioPorId(20, 3)).ReturnsAsync(new DiarioAlimentarModel { IdDiario = 20, IdUsuario = 3 });
            _mockRepo.Setup(repo => repo.EditarDiario(It.IsAny<DiarioAlimentarModel>()))
                     .Callback(() => ordemChamadas.Add("Editar")).Returns(Task.CompletedTask);
            _mockRepo.Setup(repo => repo.ExcluirRefeicoesDoDiario(20))
                     .Callback(() => ordemChamadas.Add("Excluir")).Returns(Task.CompletedTask);
            _mockRepo.Setup(repo => repo.CriarRefeicoes(It.IsAny<IEnumerable<RefeicaoDiarioModel>>()))
                     .Callback(() => ordemChamadas.Add("Inserir")).Returns(Task.CompletedTask);

            // 2. Act
            await _blDiarioAlimentar.AtualizarDiario(20, model, 3);

            // 3. Assert
            Assert.That(ordemChamadas, Is.EqualTo(new[] { "Editar", "Excluir", "Inserir" }));
        }

        #endregion


        #region Testes do ExcluirDiario

        [Test]
        public async Task ExcluirDiario_DeveChamarRepositorio()
        {
            // 1. Arrange
            _mockRepo.Setup(repo => repo.ExcluirDiario(20, 3)).Returns(Task.CompletedTask);

            // 2. Act
            await _blDiarioAlimentar.ExcluirDiario(20, 3);

            // 3. Assert
            _mockRepo.Verify(repo => repo.ExcluirDiario(20, 3), Times.Once);
        }

        #endregion
    }

    /// <summary>
    /// As validações de formato do diário ficam na model (o [ApiController] as executa antes da BL),
    /// por isso são testadas aqui diretamente.
    /// </summary>
    [TestFixture]
    public class CriarDiarioAlimentarModelTests
    {
        private static CriarRefeicaoDiarioModel CriarRefeicaoValida() => new CriarRefeicaoDiarioModel
        {
            Horario = new TimeSpan(12, 0, 0),
            OQueComi = "Arroz e feijão",
            FomeInicio = 7,
            SaciedadeFim = 8,
            Emocoes = { EnumsSistema.EmocaoEnum.Alegria },
            TiposFome = { EnumsSistema.TipoFomeEnum.Estomago },
            SentimentoApos = "Bem"
        };

        private static List<ValidationResult> Validar(object model)
        {
            var resultados = new List<ValidationResult>();
            Validator.TryValidateObject(model, new ValidationContext(model), resultados, validateAllProperties: true);
            return resultados;
        }

        private static List<string?> Mensagens(object model) => Validar(model).Select(r => r.ErrorMessage).ToList();

        #region Diário

        [Test]
        public void Diario_DadosValidos_NaoDeveRetornarErros()
        {
            // 1. Arrange
            var model = new CriarDiarioAlimentarModel { DataDiario = DateTime.Today, Refeicoes = { CriarRefeicaoValida() } };

            // 2. Act
            var erros = Validar(model);

            // 3. Assert
            Assert.That(erros, Is.Empty);
        }

        [Test]
        public void Diario_SemRefeicoes_DeveRetornarErro()
        {
            var model = new CriarDiarioAlimentarModel { DataDiario = DateTime.Today };

            Assert.That(Mensagens(model), Does.Contain("Adicione pelo menos uma refeição."));
        }

        [Test]
        public void Diario_RefeicoesNull_DeveRetornarErro()
        {
            var model = new CriarDiarioAlimentarModel { DataDiario = DateTime.Today, Refeicoes = null! };

            Assert.That(Mensagens(model), Does.Contain("Adicione pelo menos uma refeição."));
        }

        [Test]
        public void Diario_DataVazia_DeveRetornarErro()
        {
            var model = new CriarDiarioAlimentarModel { DataDiario = default, Refeicoes = { CriarRefeicaoValida() } };

            Assert.That(Mensagens(model), Does.Contain("A data do diário é obrigatória."));
        }

        [Test]
        public void Diario_DataFutura_DeveRetornarErro()
        {
            var model = new CriarDiarioAlimentarModel { DataDiario = DateTime.Today.AddDays(1), Refeicoes = { CriarRefeicaoValida() } };

            Assert.That(Mensagens(model), Does.Contain("Não é possível registrar um diário em data futura."));
        }

        #endregion

        #region Refeição

        [Test]
        public void Refeicao_DadosValidos_NaoDeveRetornarErros()
        {
            Assert.That(Validar(CriarRefeicaoValida()), Is.Empty);
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase(null)]
        public void Refeicao_OQueComiVazio_DeveRetornarErro(string? valor)
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.OQueComi = valor!;

            Assert.That(Mensagens(refeicao), Does.Contain("Descreva o que você comeu."));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void Refeicao_SentimentoAposVazio_DeveRetornarErro(string valor)
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.SentimentoApos = valor;

            Assert.That(Mensagens(refeicao), Does.Contain("Descreva como se sentiu após a refeição."));
        }

        [TestCase(0)]
        [TestCase(11)]
        public void Refeicao_FomeForaDaEscala_DeveRetornarErro(int valor)
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.FomeInicio = valor;

            Assert.That(Mensagens(refeicao), Does.Contain("A fome deve estar entre 1 e 10."));
        }

        [TestCase(0)]
        [TestCase(11)]
        public void Refeicao_SaciedadeForaDaEscala_DeveRetornarErro(int valor)
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.SaciedadeFim = valor;

            Assert.That(Mensagens(refeicao), Does.Contain("A saciedade deve estar entre 1 e 10."));
        }

        [TestCase(0)]
        [TestCase(999)]
        public void Refeicao_EmocaoInexistente_DeveRetornarErro(int valor)
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.Emocoes.Add((EnumsSistema.EmocaoEnum)valor);

            Assert.That(Mensagens(refeicao), Does.Contain("Selecione como estava se sentindo."));
        }

        [TestCase(0)]
        [TestCase(999)]
        public void Refeicao_TipoFomeInexistente_DeveRetornarErro(int valor)
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.TiposFome.Add((EnumsSistema.TipoFomeEnum)valor);

            Assert.That(Mensagens(refeicao), Does.Contain("Selecione o tipo de fome."));
        }

        [Test]
        public void Refeicao_SemEmocoes_DeveRetornarErro()
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.Emocoes.Clear();

            Assert.That(Mensagens(refeicao), Does.Contain("Selecione como estava se sentindo."));
        }

        [Test]
        public void Refeicao_SemTiposFome_DeveRetornarErro()
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.TiposFome.Clear();

            Assert.That(Mensagens(refeicao), Does.Contain("Selecione o tipo de fome."));
        }

        [Test]
        public void Refeicao_EmocoesETiposFomeNulos_DeveRetornarErro()
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.Emocoes = null!;
            refeicao.TiposFome = null!;

            var mensagens = Mensagens(refeicao);

            Assert.That(mensagens, Does.Contain("Selecione como estava se sentindo."));
            Assert.That(mensagens, Does.Contain("Selecione o tipo de fome."));
        }

        [Test]
        public void Refeicao_VariasEmocoesETiposFome_NaoDeveRetornarErro()
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.Emocoes = new List<EnumsSistema.EmocaoEnum> { EnumsSistema.EmocaoEnum.Ansiedade, EnumsSistema.EmocaoEnum.Culpa, EnumsSistema.EmocaoEnum.Tristeza };
            refeicao.TiposFome = new List<EnumsSistema.TipoFomeEnum> { EnumsSistema.TipoFomeEnum.Coracao, EnumsSistema.TipoFomeEnum.Olhos };

            Assert.That(Validar(refeicao), Is.Empty);
        }

        [Test]
        public void Refeicao_HorarioMaiorQue24Horas_DeveRetornarErro()
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.Horario = new TimeSpan(1, 2, 0, 0);

            Assert.That(Mensagens(refeicao), Does.Contain("Horário inválido."));
        }

        [Test]
        public void Refeicao_SemHorario_DeveRetornarErro()
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.Horario = null;

            Assert.That(Mensagens(refeicao), Does.Contain("Informe o horário da refeição."));
        }

        [Test]
        public void Refeicao_SemFomeInicio_DeveRetornarErro()
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.FomeInicio = null;

            Assert.That(Mensagens(refeicao), Does.Contain("Selecione a fome ao começar."));
        }

        [Test]
        public void Refeicao_SemSaciedadeFim_DeveRetornarErro()
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.SaciedadeFim = null;

            Assert.That(Mensagens(refeicao), Does.Contain("Selecione a saciedade ao terminar."));
        }

        [Test]
        public void Refeicao_NovaSemNenhumPreenchimento_DeveRetornarErroEmTodosOsCampos()
        {
            // 1. Arrange
            var refeicao = new CriarRefeicaoDiarioModel();

            // 2. Act
            var camposComErro = Validar(refeicao).SelectMany(r => r.MemberNames).ToList();

            // 3. Assert
            Assert.That(camposComErro, Is.EquivalentTo(new[]
            {
                nameof(CriarRefeicaoDiarioModel.Horario),
                nameof(CriarRefeicaoDiarioModel.OQueComi),
                nameof(CriarRefeicaoDiarioModel.FomeInicio),
                nameof(CriarRefeicaoDiarioModel.SaciedadeFim),
                nameof(CriarRefeicaoDiarioModel.Emocoes),
                nameof(CriarRefeicaoDiarioModel.TiposFome),
                nameof(CriarRefeicaoDiarioModel.SentimentoApos)
            }));
        }

        [TestCase(1)]
        [TestCase(10)]
        public void Refeicao_FomeESaciedadeNosLimitesDaEscala_NaoDeveRetornarErro(int valor)
        {
            var refeicao = CriarRefeicaoValida();
            refeicao.FomeInicio = valor;
            refeicao.SaciedadeFim = valor;

            Assert.That(Validar(refeicao), Is.Empty);
        }

        #endregion
    }
}
