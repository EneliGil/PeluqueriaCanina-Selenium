using NUnit.Framework;
using OpenQA.Selenium;

namespace PeluqueriaCanina.Tests
{
    [TestFixture]
    public class HU4_ActualizarDuenoTests : BaseTest
    {
        private string _nombre = "";

        [SetUp]
        public void PrepararDueno()
        {
            IniciarSesionAdmin();
            _nombre = NombreUnico();
            CrearDueno(_nombre, "8090000000");
        }

        private void AbrirEdicion()
        {
            Driver.FindElement(FilaDe(_nombre)).FindElement(By.CssSelector("a.btn-editar")).Click();
        }

        [Test]
        public void HU4_Actualizar_CaminoFeliz()
        {
            AbrirEdicion();
            LlenarCampo("Telefono", "8091112222");
            Driver.FindElement(By.Id("guardar")).Click();

            Assert.That(TextoDe(By.Id("mensaje")), Is.EqualTo("Dueño actualizado correctamente."));
            Assert.That(Driver.FindElement(FilaDe(_nombre)).Text, Does.Contain("8091112222"));
        }

        [Test]
        public void HU4_Actualizar_Negativa_TelefonoVacio()
        {
            AbrirEdicion();
            LlenarCampo("Telefono", "");
            Driver.FindElement(By.Id("guardar")).Click();

            Assert.That(ErrorDeCampo("Telefono"), Is.EqualTo("El teléfono es obligatorio."));
        }

        [Test]
        public void HU4_Actualizar_Limites_TelefonoDe16Caracteres()
        {
            AbrirEdicion();
            LlenarCampo("Telefono", new string('9', 16));
            Driver.FindElement(By.Id("guardar")).Click();

            Assert.That(ErrorDeCampo("Telefono"), Is.EqualTo("El teléfono no puede exceder 15 caracteres."));
        }
    }
}
