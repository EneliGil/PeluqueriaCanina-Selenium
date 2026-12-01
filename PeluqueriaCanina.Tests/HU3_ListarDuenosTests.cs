using NUnit.Framework;
using OpenQA.Selenium;

namespace PeluqueriaCanina.Tests
{
    [TestFixture]
    public class HU3_ListarDuenosTests : BaseTest
    {
        [SetUp]
        public void Login() => IniciarSesionAdmin();

        [Test]
        public void HU3_Listar_CaminoFeliz()
        {
            // "Cliente Con Mascota" viene del script SQL
            Assert.That(Driver.FindElements(FilaDe("Cliente Con Mascota")).Count, Is.EqualTo(1));
        }

        [Test]
        public void HU3_Listar_Negativa_BusquedaSinResultados()
        {
            LlenarCampo("q", "ZZZ_no_existe_999");
            Driver.FindElement(By.Id("buscar")).Click();

            Assert.That(TextoDe(By.Id("sin-resultados")), Is.EqualTo("No se encontraron dueños."));
        }

        [Test]
        public void HU3_Listar_Limites_BusquedaDe200Caracteres()
        {
            LlenarCampo("q", new string('x', 200));
            Driver.FindElement(By.Id("buscar")).Click();

            Assert.That(TextoDe(By.Id("titulo-duenos")), Is.EqualTo("Dueños"));
            Assert.That(Driver.FindElements(By.Id("sin-resultados")).Count, Is.EqualTo(1));
        }
    }
}
