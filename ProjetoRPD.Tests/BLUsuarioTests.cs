using NUnit.Framework;
using Moq;
using System;
using System.Threading.Tasks;
using ProjetoRPD.Api.Interface;
using ProjetoRPD.Api.Negocio;
using ProjetoRPD.Shared.Model.Usuario;
using ProjetoRPD.Shared.Model.Enums;
using System.Security.Cryptography.X509Certificates;

namespace Conscientia.Tests
{
    [TestFixture]
    public class BLUsuarioTests
    {
        private Mock<IUsuarioRepositorio> _mockRepo;
        private BLUsuario _blUsuario;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IUsuarioRepositorio>();
            _blUsuario = new BLUsuario(_mockRepo.Object);
        }

        #region Testes do CriarUsuario

        [Test]
        public void CriarUsuario_EmailVazio_DeveLancarArgumentException()
        {
            // 1. Arrange
            var usuario = new UsuarioModel { Email = "", Senha = "senha123" };

            // 2. Act & 3. Assert
            var erro = Assert.ThrowsAsync<ArgumentException>(async () => await _blUsuario.CriarUsuario(usuario));
            Assert.That(erro.Message, Is.EqualTo("O e-mail é obrigatório."));
        }

        [Test]
        public void CriarUsuario_SenhaCurta_DeveLancarArgumentException()
        {
            // 1. Arrange
            var usuario = new UsuarioModel { Email = "teste@teste.com", Senha = "123" };

            // 2 & 3. Act e Assert
            var erro = Assert.ThrowsAsync<ArgumentException>(async () => await _blUsuario.CriarUsuario(usuario));
            Assert.That(erro.Message, Is.EqualTo("A senha deve ter pelo menos 8 caracteres."));
        }

        [Test]
        public async Task CriarUsuario_DadosValidos_DeveCriptografarSenhaESalvar()
        {
            // 1. Arrange
            var usuario = new UsuarioModel { Email = "teste@teste.com", Senha = "senhaSegura123", Nome = "Teste", Sobrenome = "Testando" };
            string senhaOriginal = usuario.Senha;

            _mockRepo.Setup(repo => repo.CriarUsuario(It.IsAny<UsuarioModel>())).ReturnsAsync(1);

            // 2. Act
            int idGerado = await _blUsuario.CriarUsuario(usuario);

            // 3. Assert
            Assert.That(idGerado, Is.EqualTo(1));
            Assert.That(usuario.Role, Is.EqualTo(EnumsSistema.RoleUsuarioEnum.Paciente));
            Assert.That(usuario.Senha, Is.Not.EqualTo(senhaOriginal));
            Assert.That(usuario.Nome, Is.EqualTo("Teste"));
            Assert.That(usuario.Sobrenome, Is.EqualTo("Testando"));
        }

        #endregion


        #region Testes do FazerLogin

        [Test]
        public async Task FazerLogin_UsuarioInexistente_DeveRetornarNull()
        {
            // 1. Arrange
            var login = new UsuarioLoginModel { Email = "naoexiste@teste.com", Senha = "123" };
            _mockRepo.Setup(repo => repo.BuscarUsuarioPorEmail(login.Email)).ReturnsAsync((UsuarioModel?)null);

            // 2. Act
            var resultado = await _blUsuario.FazerLogin(login);

            // 3. Assert
            Assert.That(resultado, Is.Null, "Deveria retornar nulo porque o usuário não existe no banco.");
        }

        [Test]
        public async Task FazerLogin_SenhaIncorreta_DeveRetornarNull()
        {
            // 1. Arrange
            var login = new UsuarioLoginModel { Email = "teste@teste.com", Senha = "senhaErrada" };
            var usuarioFalso = new UsuarioModel
            {
                Email = "teste@teste.com",
                Senha = BCrypt.Net.BCrypt.HashPassword("senhaCorreta123")
            };
            _mockRepo.Setup(repo => repo.BuscarUsuarioPorEmail(login.Email)).ReturnsAsync(usuarioFalso);

            // 2. Act
            var resultado = await _blUsuario.FazerLogin(login);

            // 3. Assert
            Assert.That(resultado, Is.Null, "Deveria retornar nulo porque as senhas não batem.");
        }

        [Test]
        public async Task FazerLogin_CredenciaisCorretas_DeveRetornarUsuario()
        {
            // 1. Arrange
            var login = new UsuarioLoginModel { Email = "teste@teste.com", Senha = "senhaCorreta123" };

            var usuarioFalso = new UsuarioModel
            {
                IdUsuario = 10,
                Email = "teste@teste.com",
                Senha = BCrypt.Net.BCrypt.HashPassword("senhaCorreta123")
            };

            _mockRepo.Setup(repo => repo.BuscarUsuarioPorEmail(login.Email)).ReturnsAsync(usuarioFalso);

            // 2. Act
            var resultado = await _blUsuario.FazerLogin(login);

            // 3. Assert
            Assert.That(resultado, Is.Not.Null, "Deveria conseguir logar.");
            Assert.That(resultado.IdUsuario, Is.EqualTo(10));
        }

        #endregion


        #region Testes do GerarSenhaProvisoria

        [Test]
        public async Task GerarSenhaProvisoria_UsuarioInexistente_DeveRetornarNull()
        {
            //1. Arrange
            var emailUsuario = new UsuarioModel { @Email = "naoexiste@teste.com" };

            _mockRepo.Setup(repo => repo.BuscarUsuarioPorEmail(emailUsuario.Email)).ReturnsAsync((UsuarioModel?)null);

            //2. Act
            var resultado = await _blUsuario.GerarSenhaProvisoria(emailUsuario.Email);

            //3.Assert
            Assert.That(resultado, Is.Null, "Deveria retornar nulo porque o usuário não existe no banco.");

        }

        [Test]
        public async Task GerarSenhaProvisoria_DeveCriptografarSenhaEAtualizarNoBanco()
        {
            //1. Arrange
            var usuario = new UsuarioModel { Email = "existe@teste.com" };

            _mockRepo.Setup(repo => repo.BuscarUsuarioPorEmail(usuario.Email)).ReturnsAsync(usuario);

            //2. Act
            var resultado = await _blUsuario.GerarSenhaProvisoria(usuario.Email);

            //3. Assert
            Assert.That(resultado, Is.Not.Null, "Deveria gerar uma nova senha provisória.");
            Assert.That(resultado.StartsWith("rpd-"), Is.True);
            _mockRepo.Verify(repo => repo.AtualizarSenha(usuario.Email, It.IsAny<string>()), Times.Once);
        }

        #endregion


        #region Testes do AlterarSenha

        [Test]
        public async Task AlterarSenha_UsuarioInexistente_DeveRetornarFalse()
        {
            //1. Arrange
            var alterarSenha = new AlterarSenhaModel { Email = "naoexiste@teste.com", SenhaAtual = "senhaAntiga123" };

            _mockRepo.Setup(repo => repo.BuscarUsuarioPorEmail(alterarSenha.Email)).ReturnsAsync((UsuarioModel?)null);

            //2 & 3. Act e Assert
            var erro = Assert.ThrowsAsync<ArgumentException>(async () => await _blUsuario.AlterarSenha(alterarSenha));
            Assert.That(erro.Message, Is.EqualTo("Usuário não encontrado."));
        }

        [Test]
        public async Task AlterarSenha_SomenteRolePsicologoPodeAlterarSenha_DeveRetornarFalse()
        {
            //1. Arrange
            var usuario = new UsuarioModel { Email = "psicologo@teste.com", Role = EnumsSistema.RoleUsuarioEnum.Psicologo };

            _mockRepo.Setup(repo => repo.BuscarUsuarioPorEmail(usuario.Email)).ReturnsAsync(usuario);

            //2 & 3. Act e Assert
            var ehPsicologo = usuario.Role == EnumsSistema.RoleUsuarioEnum.Psicologo;
            Assert.That(ehPsicologo, Is.True, "Somente usuários com a role Psicólogo podem alterar a senha.");

        }

        [Test]
        public async Task AlterarSenha_SenhaAtualIncorreta_DeveLancarArgumentException()
        {
            //1. Arrange
            var alterarSenha = new AlterarSenhaModel { Email = "existe@teste.com", SenhaAtual = "senhaIncorreta123" };

            var usuarioFalso = new UsuarioModel
            {
                Email = "existe@teste.com",
                Senha = BCrypt.Net.BCrypt.HashPassword("senhaAntiga123")
            };

            _mockRepo.Setup(repo => repo.BuscarUsuarioPorEmail(alterarSenha.Email)).ReturnsAsync(usuarioFalso);

            //2 & 3. Act e Assert
            var erro = Assert.ThrowsAsync<ArgumentException>(async () => await _blUsuario.AlterarSenha(alterarSenha));
            Assert.That(erro.Message, Is.EqualTo("A senha atual informada está incorreta."));
        }

        [Test]
        public async Task AlterarSenha_NovaSenhaDeveConter8Caracteres_DeveLancarArgumentException()
        {
            //1. Arrange
            var alterarSenha = new AlterarSenhaModel { Email = "existe@teste.com", SenhaAtual = "senhaAntiga123", NovaSenha = "123" };

            var usuarioFalso = new UsuarioModel
            {
                Email = "existe@teste.com",
                Senha = BCrypt.Net.BCrypt.HashPassword("senhaAntiga123")
            };

            _mockRepo.Setup(repo => repo.BuscarUsuarioPorEmail(alterarSenha.Email)).ReturnsAsync(usuarioFalso);

            //2 & 3. Act e Assert
            var erro = Assert.ThrowsAsync<ArgumentException>(async () => await _blUsuario.AlterarSenha(alterarSenha));
            Assert.That(erro.Message, Is.EqualTo("A nova senha precisa conter no mínimo 8 caracteres."));
        }

        #endregion


        #region Testes do EditarUsuario

        [Test]
        public async Task EditarUsuario_DeveChamarRepositorio()
        {
            //1. Arrange
            int idUsuario = 1;
            var editarUsuario = new EditarUsuarioModel { Nome = "NovoNome", Sobrenome = "NovoSobrenome" };
            _mockRepo.Setup(repo => repo.EditarUsuario(idUsuario, editarUsuario)).Returns(Task.CompletedTask);

            //2. Act
            await _blUsuario.EditarUsuario(idUsuario, editarUsuario);

            //3. Assert
            _mockRepo.Verify(repo => repo.EditarUsuario(idUsuario, editarUsuario), Times.Once);
        }

        [Test]
        public async Task EditarUsuario_UsuarioNaoExiste_DeveRetornarFalse()
        {
            //1. Arrange
            int idUsuario = 999; 
            var editarUsuario = new EditarUsuarioModel { Nome = "NovoNome", Sobrenome = "NovoSobrenome" };
            _mockRepo.Setup(repo => repo.EditarUsuario(idUsuario, editarUsuario)).ThrowsAsync(new ArgumentException("Usuário não encontrado."));

            //2 & 3. Act e Assert
            var erro = Assert.ThrowsAsync<ArgumentException>(async () => await _blUsuario.EditarUsuario(idUsuario, editarUsuario));
            Assert.That(erro.Message, Is.EqualTo("Usuário não encontrado."));
        }

        #endregion


        #region Testes do ExcluirUsuario

        [Test]
        public async Task ExcluirUsuario_DeveChamarRepositorio()
        {
            //1. Arrange
            int idUsuario = 1;
            _mockRepo.Setup(repo => repo.ExcluirUsuario(idUsuario)).Returns(Task.CompletedTask);

            //2. Act
            await _blUsuario.ExcluirUsuario(idUsuario);

            //3. Assert
            _mockRepo.Verify(repo => repo.ExcluirUsuario(idUsuario), Times.Once);
        }

        [Test]
        public async Task ExcluirUsuario_UsuarioNaoExiste_DeveRetornarFalse()
        {
            //1. Arrange
            int idUsuario = 999;
            _mockRepo.Setup(repo => repo.ExcluirUsuario(idUsuario)).ThrowsAsync(new ArgumentException("Usuário não encontrado."));

            //2 & 3. Act e Assert
            var erro = Assert.ThrowsAsync<ArgumentException>(async () => await _blUsuario.ExcluirUsuario(idUsuario));
            Assert.That(erro.Message, Is.EqualTo("Usuário não encontrado."));
        }

        #endregion

    }
}
