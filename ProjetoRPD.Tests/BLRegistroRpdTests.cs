using NUnit.Framework;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProjetoRPD.Api.Interface;
using ProjetoRPD.Api.Negocio;
using ProjetoRPD.Shared.Model;
using ProjetoRPD.Shared.Model.RegistroRPD;
using ProjetoRPD.Shared.Model.Enums;

namespace Conscientia.Tests
{
    [TestFixture]
    public class BLRegistroRpdTests
    {
        private Mock<IRegistroRpdRepositorio> _mockRepo;
        private BLRegistroRpd _blRegistroRpd;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IRegistroRpdRepositorio>();
            _blRegistroRpd = new BLRegistroRpd(_mockRepo.Object);
        }

        private static CriarRegistroRpdModel CriarModelValido()
        {
            return new CriarRegistroRpdModel
            {
                Situacao = "Reunião no trabalho",
                Emocao = EnumsSistema.EmocaoEnum.Ansiedade,
                IntensidadeEmocao = 80,
                PensamentoAutomatico = "Vou falar besteira",
                Comportamento = "Fiquei calado",
                EvidenciasApoiam = "Já travei antes",
                EvidenciasContradizem = "Já apresentei bem várias vezes",
                PensamentoAlternativo = "Posso me preparar e ir bem",
                IntensidadeReavaliacao = 40,
                PrecisaAjudaConsulta = true
            };
        }

        #region Testes do CriarRegistro

        [Test]
        public async Task CriarRegistro_DadosValidos_DeveSalvarERetornarComIdGerado()
        {
            // 1. Arrange
            var model = CriarModelValido();
            _mockRepo.Setup(repo => repo.CriarRegistroRpd(It.IsAny<RegistroRpdModel>())).ReturnsAsync(15);

            // 2. Act
            var resultado = await _blRegistroRpd.CriarRegistro(model, 3);

            // 3. Assert
            Assert.That(resultado.IdRegistro, Is.EqualTo(15));
            Assert.That(resultado.IdUsuario, Is.EqualTo(3));
            _mockRepo.Verify(repo => repo.CriarRegistroRpd(It.IsAny<RegistroRpdModel>()), Times.Once);
        }

        [Test]
        public async Task CriarRegistro_DeveCopiarTodosOsCamposDaModel()
        {
            // 1. Arrange
            var model = CriarModelValido();
            RegistroRpdModel? registroEnviado = null;

            _mockRepo.Setup(repo => repo.CriarRegistroRpd(It.IsAny<RegistroRpdModel>()))
                     .Callback<RegistroRpdModel>(r => registroEnviado = r)
                     .ReturnsAsync(1);

            // 2. Act
            await _blRegistroRpd.CriarRegistro(model, 3);

            // 3. Assert
            Assert.That(registroEnviado, Is.Not.Null);
            Assert.That(registroEnviado!.Situacao, Is.EqualTo(model.Situacao));
            Assert.That(registroEnviado.Emocao, Is.EqualTo(model.Emocao));
            Assert.That(registroEnviado.IntensidadeEmocao, Is.EqualTo(model.IntensidadeEmocao));
            Assert.That(registroEnviado.PensamentoAutomatico, Is.EqualTo(model.PensamentoAutomatico));
            Assert.That(registroEnviado.Comportamento, Is.EqualTo(model.Comportamento));
            Assert.That(registroEnviado.EvidenciasApoiam, Is.EqualTo(model.EvidenciasApoiam));
            Assert.That(registroEnviado.EvidenciasContradizem, Is.EqualTo(model.EvidenciasContradizem));
            Assert.That(registroEnviado.PensamentoAlternativo, Is.EqualTo(model.PensamentoAlternativo));
            Assert.That(registroEnviado.IntensidadeReavaliacao, Is.EqualTo(model.IntensidadeReavaliacao));
            Assert.That(registroEnviado.PrecisaAjudaConsulta, Is.EqualTo(model.PrecisaAjudaConsulta));
        }

        [Test]
        public async Task CriarRegistro_DeveDefinirDataRegistroComoAgora()
        {
            // 1. Arrange
            var model = CriarModelValido();
            var antes = DateTime.Now;
            _mockRepo.Setup(repo => repo.CriarRegistroRpd(It.IsAny<RegistroRpdModel>())).ReturnsAsync(1);

            // 2. Act
            var resultado = await _blRegistroRpd.CriarRegistro(model, 3);

            // 3. Assert
            Assert.That(resultado.DataRegistro, Is.InRange(antes, DateTime.Now));
        }

        #endregion


        #region Testes do BuscarRegistrosProprios / BuscarRegistrosDePaciente

        [Test]
        public async Task BuscarRegistrosProprios_ExistemRegistros_DeveRetornarListaDoRepositorio()
        {
            // 1. Arrange
            var registros = new List<RegistroRpdModel>
            {
                new RegistroRpdModel { IdRegistro = 1, IdUsuario = 3 },
                new RegistroRpdModel { IdRegistro = 2, IdUsuario = 3 }
            };
            _mockRepo.Setup(repo => repo.BuscarRegistrosRpdPorUsuario(3)).ReturnsAsync(registros);

            // 2. Act
            var resultado = await _blRegistroRpd.BuscarRegistrosProprios(3);

            // 3. Assert
            Assert.That(resultado.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task BuscarRegistrosProprios_RepositorioRetornaNull_DeveRetornarListaVazia()
        {
            // 1. Arrange
            _mockRepo.Setup(repo => repo.BuscarRegistrosRpdPorUsuario(3)).ReturnsAsync((IEnumerable<RegistroRpdModel>)null!);

            // 2. Act
            var resultado = await _blRegistroRpd.BuscarRegistrosProprios(3);

            // 3. Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.That(resultado, Is.Empty);
        }

        [Test]
        public async Task BuscarRegistrosDePaciente_DeveBuscarPeloIdDoPaciente()
        {
            // 1. Arrange
            int idPaciente = 7;
            _mockRepo.Setup(repo => repo.BuscarRegistrosRpdPorUsuario(idPaciente))
                     .ReturnsAsync(new List<RegistroRpdModel> { new RegistroRpdModel { IdRegistro = 1, IdUsuario = idPaciente } });

            // 2. Act
            var resultado = await _blRegistroRpd.BuscarRegistrosDePaciente(idPaciente);

            // 3. Assert
            Assert.That(resultado.Single().IdUsuario, Is.EqualTo(idPaciente));
            _mockRepo.Verify(repo => repo.BuscarRegistrosRpdPorUsuario(idPaciente), Times.Once);
        }

        [Test]
        public async Task BuscarRegistrosDePaciente_RepositorioRetornaNull_DeveRetornarListaVazia()
        {
            // 1. Arrange
            _mockRepo.Setup(repo => repo.BuscarRegistrosRpdPorUsuario(7)).ReturnsAsync((IEnumerable<RegistroRpdModel>)null!);

            // 2. Act
            var resultado = await _blRegistroRpd.BuscarRegistrosDePaciente(7);

            // 3. Assert
            Assert.That(resultado, Is.Empty);
        }

        #endregion


        #region Testes do AtualizarRegistro

        [Test]
        public async Task AtualizarRegistro_DeveEnviarIdRegistroEIdUsuarioParaORepositorio()
        {
            // 1. Arrange
            var model = CriarModelValido();
            RegistroRpdModel? registroEnviado = null;

            _mockRepo.Setup(repo => repo.EditarRegistroRpd(It.IsAny<RegistroRpdModel>()))
                     .Callback<RegistroRpdModel>(r => registroEnviado = r)
                     .Returns(Task.CompletedTask);

            // 2. Act
            await _blRegistroRpd.AtualizarRegistro(20, model, 3);

            // 3. Assert
            Assert.That(registroEnviado, Is.Not.Null);
            Assert.That(registroEnviado!.IdRegistro, Is.EqualTo(20));
            Assert.That(registroEnviado.IdUsuario, Is.EqualTo(3), "O IdUsuario garante que o paciente só edita os próprios registros.");
            Assert.That(registroEnviado.Situacao, Is.EqualTo(model.Situacao));
            _mockRepo.Verify(repo => repo.EditarRegistroRpd(It.IsAny<RegistroRpdModel>()), Times.Once);
        }

        [Test]
        public void AtualizarRegistro_RepositorioLancaErro_DevePropagarExcecao()
        {
            // 1. Arrange
            var model = CriarModelValido();
            _mockRepo.Setup(repo => repo.EditarRegistroRpd(It.IsAny<RegistroRpdModel>()))
                     .ThrowsAsync(new InvalidOperationException("Falha no banco."));

            // 2 & 3. Act e Assert
            var erro = Assert.ThrowsAsync<InvalidOperationException>(async () => await _blRegistroRpd.AtualizarRegistro(20, model, 3));
            Assert.That(erro.Message, Is.EqualTo("Falha no banco."));
        }

        #endregion


        #region Testes do ExcluirRegistro

        [Test]
        public async Task ExcluirRegistro_DeveChamarRepositorio()
        {
            // 1. Arrange
            _mockRepo.Setup(repo => repo.ExcluirRegistroRpd(20, 3)).Returns(Task.CompletedTask);

            // 2. Act
            await _blRegistroRpd.ExcluirRegistro(20, 3);

            // 3. Assert
            _mockRepo.Verify(repo => repo.ExcluirRegistroRpd(20, 3), Times.Once);
        }

        #endregion
    }
}
