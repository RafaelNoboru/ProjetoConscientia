using NUnit.Framework;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using ProjetoRPD.Api.Interface;
using ProjetoRPD.Api.Negocio;
using ProjetoRPD.Shared.Model.Usuario;

namespace Conscientia.Tests
{
    [TestFixture]
    public class BLRedefinicaoSenhaTests
    {
        private Mock<IUsuarioRepositorio> _mockUsuarioRepo;
        private Mock<IRedefinicaoSenhaRepositorio> _mockRedefinicaoRepo;
        private Mock<IServicoEmail> _mockEmail;
        private BLRedefinicaoSenha _bl;

        [SetUp]
        public void Setup()
        {
            _mockUsuarioRepo = new Mock<IUsuarioRepositorio>();
            _mockRedefinicaoRepo = new Mock<IRedefinicaoSenhaRepositorio>();
            _mockEmail = new Mock<IServicoEmail>();

            var configuracao = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["App:UrlFrontend"] = "https://app.teste/" })
                .Build();

            _bl = new BLRedefinicaoSenha(_mockUsuarioRepo.Object, _mockRedefinicaoRepo.Object, _mockEmail.Object, configuracao);
        }

        #region Testes do SolicitarRedefinicao

        [Test]
        public async Task SolicitarRedefinicao_EmailInexistente_NaoDeveEnviarEmailNemCriarToken()
        {
            // 1. Arrange
            _mockUsuarioRepo.Setup(r => r.BuscarUsuarioPorEmail("naoexiste@teste.com")).ReturnsAsync((UsuarioModel?)null);

            // 2. Act
            await _bl.SolicitarRedefinicao("naoexiste@teste.com");

            // 3. Assert
            _mockRedefinicaoRepo.Verify(r => r.Criar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>()), Times.Never);
            _mockEmail.Verify(e => e.Enviar(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task SolicitarRedefinicao_EmailVazio_NaoDeveConsultarBanco()
        {
            // 2. Act
            await _bl.SolicitarRedefinicao("   ");

            // 3. Assert
            _mockUsuarioRepo.Verify(r => r.BuscarUsuarioPorEmail(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task SolicitarRedefinicao_UsuarioExistente_DeveSalvarHashDoTokenEEnviarLink()
        {
            // 1. Arrange
            var usuario = new UsuarioModel { IdUsuario = 7, Nome = "Ana", Email = "ana@teste.com" };
            _mockUsuarioRepo.Setup(r => r.BuscarUsuarioPorEmail("ana@teste.com")).ReturnsAsync(usuario);

            string? hashSalvo = null;
            DateTime expiracao = default;
            _mockRedefinicaoRepo.Setup(r => r.Criar(7, It.IsAny<string>(), It.IsAny<DateTime>()))
                .Callback<int, string, DateTime>((_, hash, exp) => { hashSalvo = hash; expiracao = exp; })
                .Returns(Task.CompletedTask);

            string? textoEmail = null;
            _mockEmail.Setup(e => e.Enviar("ana@teste.com", "Ana", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string, string, string, string>((_, _, _, _, texto) => textoEmail = texto)
                .Returns(Task.CompletedTask);

            // 2. Act
            await _bl.SolicitarRedefinicao(" ana@teste.com ");

            // 3. Assert
            _mockRedefinicaoRepo.Verify(r => r.InvalidarPendentes(7), Times.Once);
            Assert.That(textoEmail, Does.Contain("https://app.teste/redefinir-senha?token="));

            var token = textoEmail!.Split("token=")[1].Split('\n')[0].Trim();
            Assert.That(hashSalvo, Is.EqualTo(BLRedefinicaoSenha.CalcularHash(token)), "O banco deve guardar só o hash do token, nunca o token.");
            Assert.That(hashSalvo, Is.Not.EqualTo(token));
            Assert.That(expiracao, Is.EqualTo(DateTime.UtcNow.Add(BLRedefinicaoSenha.Validade)).Within(TimeSpan.FromMinutes(1)));
        }

        [Test]
        public void GerarToken_DeveGerarTokensDiferentesEUrlSafe()
        {
            var a = BLRedefinicaoSenha.GerarToken();
            var b = BLRedefinicaoSenha.GerarToken();

            Assert.That(a, Is.Not.EqualTo(b));
            Assert.That(a, Does.Not.Contain("+").And.Not.Contain("/").And.Not.Contain("="));
            Assert.That(a.Length, Is.GreaterThanOrEqualTo(40));
        }

        #endregion


        #region Testes do RedefinirSenha

        private RedefinicaoSenhaModel CriarRedefinicao(string token, DateTime expiracao, DateTime? uso = null)
        {
            var r = new RedefinicaoSenhaModel { IdRedefinicao = 3, IdUsuario = 7, TokenHash = BLRedefinicaoSenha.CalcularHash(token), DataExpiracao = expiracao, DataUso = uso };
            _mockRedefinicaoRepo.Setup(x => x.BuscarPorTokenHash(r.TokenHash)).ReturnsAsync(r);
            return r;
        }

        [Test]
        public async Task RedefinirSenha_TokenValido_DeveAtualizarSenhaCriptografada()
        {
            // 1. Arrange
            CriarRedefinicao("tok", DateTime.UtcNow.AddMinutes(30));
            _mockRedefinicaoRepo.Setup(x => x.MarcarComoUsado(3)).ReturnsAsync(true);
            string? senhaSalva = null;
            _mockRedefinicaoRepo.Setup(x => x.AtualizarSenha(7, It.IsAny<string>()))
                .Callback<int, string>((_, s) => senhaSalva = s)
                .Returns(Task.CompletedTask);

            // 2. Act
            await _bl.RedefinirSenha(new RedefinirSenhaModel { Token = "tok", NovaSenha = "novaSenha123", ConfirmarSenha = "novaSenha123" });

            // 3. Assert
            Assert.That(senhaSalva, Is.Not.Null.And.Not.EqualTo("novaSenha123"));
            Assert.That(BCrypt.Net.BCrypt.Verify("novaSenha123", senhaSalva), Is.True);
            _mockRedefinicaoRepo.Verify(x => x.InvalidarPendentes(7), Times.Once);
        }

        [Test]
        public void RedefinirSenha_TokenExpirado_DeveLancarArgumentException()
        {
            // 1. Arrange
            CriarRedefinicao("tok", DateTime.UtcNow.AddMinutes(-1));

            // 2 & 3. Act e Assert
            var erro = Assert.ThrowsAsync<ArgumentException>(async () =>
                await _bl.RedefinirSenha(new RedefinirSenhaModel { Token = "tok", NovaSenha = "novaSenha123", ConfirmarSenha = "novaSenha123" }));
            Assert.That(erro.Message, Is.EqualTo(BLRedefinicaoSenha.MensagemLinkInvalido));
            _mockRedefinicaoRepo.Verify(x => x.AtualizarSenha(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void RedefinirSenha_TokenJaUsado_DeveLancarArgumentException()
        {
            // 1. Arrange
            CriarRedefinicao("tok", DateTime.UtcNow.AddMinutes(30), DateTime.UtcNow.AddMinutes(-5));

            // 2 & 3. Act e Assert
            Assert.ThrowsAsync<ArgumentException>(async () =>
                await _bl.RedefinirSenha(new RedefinirSenhaModel { Token = "tok", NovaSenha = "novaSenha123", ConfirmarSenha = "novaSenha123" }));
            _mockRedefinicaoRepo.Verify(x => x.AtualizarSenha(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void RedefinirSenha_UsoSimultaneo_SoOPrimeiroDeveFuncionar()
        {
            // 1. Arrange: o token é válido, mas outra requisição marcou como usado antes
            CriarRedefinicao("tok", DateTime.UtcNow.AddMinutes(30));
            _mockRedefinicaoRepo.Setup(x => x.MarcarComoUsado(3)).ReturnsAsync(false);

            // 2 & 3. Act e Assert
            Assert.ThrowsAsync<ArgumentException>(async () =>
                await _bl.RedefinirSenha(new RedefinirSenhaModel { Token = "tok", NovaSenha = "novaSenha123", ConfirmarSenha = "novaSenha123" }));
            _mockRedefinicaoRepo.Verify(x => x.AtualizarSenha(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void RedefinirSenha_TokenInexistente_DeveLancarArgumentException()
        {
            // 2 & 3. Act e Assert
            var erro = Assert.ThrowsAsync<ArgumentException>(async () =>
                await _bl.RedefinirSenha(new RedefinirSenhaModel { Token = "inventado", NovaSenha = "novaSenha123", ConfirmarSenha = "novaSenha123" }));
            Assert.That(erro.Message, Is.EqualTo(BLRedefinicaoSenha.MensagemLinkInvalido));
        }

        [Test]
        public void RedefinirSenha_SenhaCurta_DeveLancarArgumentException()
        {
            var erro = Assert.ThrowsAsync<ArgumentException>(async () =>
                await _bl.RedefinirSenha(new RedefinirSenhaModel { Token = "tok", NovaSenha = "123", ConfirmarSenha = "123" }));
            Assert.That(erro.Message, Is.EqualTo("A nova senha precisa conter no mínimo 8 caracteres."));
        }

        [Test]
        public void RedefinirSenha_SenhasDiferentes_DeveLancarArgumentException()
        {
            var erro = Assert.ThrowsAsync<ArgumentException>(async () =>
                await _bl.RedefinirSenha(new RedefinirSenhaModel { Token = "tok", NovaSenha = "novaSenha123", ConfirmarSenha = "outraSenha123" }));
            Assert.That(erro.Message, Is.EqualTo("As senhas não conferem."));
        }

        #endregion
    }
}
