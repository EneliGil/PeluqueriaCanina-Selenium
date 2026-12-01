using NUnit.Framework;
using OpenQA.Selenium;

namespace PeluqueriaCanina.Tests
{
    [TestFixture]
    public class HU5_EliminarDuenoTests : BaseTest
    {
        [SetUp]
        public void Login() => IniciarSesionAdmin();

        [Test]
        public void HU5_Eliminar_CaminoFeliz()
        {
            string nombre = NombreUnico();
            CrearDueno(nombre, "8093334444");

            Driver.FindElement(FilaDe(nombre)).FindElement(By.CssSelector("a.btn-eliminar")).Click();
            Driver.FindElement(By.Id("confirmar-eliminar")).Click();

            Assert.That(TextoDe(By.Id("mensaje")), Is.EqualTo("Dueño eliminado correctamente."));
            Assert.That(Driver.FindElements(FilaDe(nombre)).Count, Is.EqualTo(0));
        }

        [Test]
        public void HU5_Eliminar_Negativa_DuenoConMascotas()
        {
            Driver.FindElement(FilaDe("Cliente Con Mascota")).FindElement(By.CssSelector("a.btn-eliminar")).Click();
            Driver.FindElement(By.Id("confirmar-eliminar")).Click();

            Assert.That(TextoDe(By.Id("error")), Does.Contain("mascotas asociadas"));
            Assert.That(Driver.FindElements(FilaDe("Cliente Con Mascota")).Count, Is.EqualTo(1));
        }

        [Test]
        public void HU5_Eliminar_Limites_IdInexistenteMaximo()
        {
            IrA("/Duenos/Delete/2147483647");

            Assert.That(TextoDe(By.Id("no-encontrado")), Is.EqualTo("Registro no encontrado"));
        }
    }
}
