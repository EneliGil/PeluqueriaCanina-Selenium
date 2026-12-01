using NUnit.Framework;
using OpenQA.Selenium;

namespace PeluqueriaCanina.Tests
{
    [TestFixture]
    public class HU1_LoginTests : BaseTest
    {
        [Test]
        public void HU1_Login_CaminoFeliz()
        {
            IniciarSesionAdmin();

            Assert.That(TextoDe(By.Id("titulo-duenos")), Is.EqualTo("Dueños"));
            Assert.That(TextoDe(By.Id("usuario-actual")), Is.EqualTo("admin"));
        }

        [Test]
        public void HU1_Login_Negativa_PasswordIncorrecta()
        {
            IniciarSesion(UsuarioAdmin, "ClaveIncorrecta999");

            Assert.That(TextoDe(By.Id("error-login")), Is.EqualTo("Credenciales inválidas."));
            Assert.That(Driver.Url, Does.Contain("/Account/Login"));
        }

        [Test]
        public void HU1_Login_Limites_UsuarioMuyLargo()
        {
            IniciarSesion(new string('a', 51), PasswordAdmin);

            Assert.That(TextoDe(By.Id("error-login")), Does.Contain("exceden la longitud permitida"));
        }
    }
}
