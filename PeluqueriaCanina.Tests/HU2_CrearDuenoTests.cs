using NUnit.Framework;
using OpenQA.Selenium;

namespace PeluqueriaCanina.Tests
{
    [TestFixture]
    public class HU2_CrearDuenoTests : BaseTest
    {
        [SetUp]
        public void Login() => IniciarSesionAdmin();

        [Test]
        public void HU2_Crear_CaminoFeliz()
        {
            string nombre = NombreUnico();
            CrearDueno(nombre, "8091234567", "auto@correo.com");

            Assert.That(TextoDe(By.Id("mensaje")), Is.EqualTo("Dueño creado correctamente."));
            Assert.That(Driver.FindElements(FilaDe(nombre)).Count, Is.EqualTo(1));
        }

        [Test]
        public void HU2_Crear_Negativa_NombreVacio()
        {
            CrearDueno("", "8091234567");

            Assert.That(ErrorDeCampo("NombreCompleto"), Is.EqualTo("El nombre es obligatorio."));
            Assert.That(Driver.Url, Does.Contain("/Duenos/Create"));
        }

        [Test]
        public void HU2_Crear_Limites_NombreDe101Caracteres()
        {
            CrearDueno(new string('N', 101), "8091234567");

            Assert.That(ErrorDeCampo("NombreCompleto"), Is.EqualTo("El nombre no puede exceder 100 caracteres."));
        }
    }
}
