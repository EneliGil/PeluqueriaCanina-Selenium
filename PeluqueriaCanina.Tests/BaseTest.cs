using AventStack.ExtentReports;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PeluqueriaCanina.Tests
{
    public abstract class BaseTest
    {
        protected const string BaseUrl = "http://localhost:5080";
        protected const string UsuarioAdmin = "admin";
        protected const string PasswordAdmin = "Admin123!";

        protected IWebDriver Driver = null!;
        private ExtentTest _test = null!;

        [SetUp]
        public void AbrirNavegador()
        {
            var opciones = new ChromeOptions();
            opciones.AddArgument("--start-maximized");
            Driver = new ChromeDriver(opciones);
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
            _test = ReportHelper.Extent.CreateTest(TestContext.CurrentContext.Test.Name);
        }

        [TearDown]
        public void CerrarNavegador()
        {
            var nombre = TestContext.CurrentContext.Test.Name;
            var captura = ((ITakesScreenshot)Driver).GetScreenshot();

            Directory.CreateDirectory(ReportHelper.CapturasDir);
            captura.SaveAsFile(Path.Combine(ReportHelper.CapturasDir, nombre + ".png"));

            var media = MediaEntityBuilder.CreateScreenCaptureFromBase64String(captura.AsBase64EncodedString, nombre).Build();

            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
                _test.Fail(TestContext.CurrentContext.Result.Message ?? "La prueba falló", media);
            else
                _test.Pass("Escenario ejecutado correctamente", media);

            Driver.Quit();
            Driver.Dispose();
        }

        // ---------- Acciones reutilizables ----------

        protected void IrA(string ruta) => Driver.Navigate().GoToUrl(BaseUrl + ruta);

        protected void IniciarSesion(string usuario, string password)
        {
            IrA("/Account/Login");
            Driver.FindElement(By.Id("usuario")).SendKeys(usuario);
            Driver.FindElement(By.Id("password")).SendKeys(password);
            Driver.FindElement(By.Id("btn-login")).Click();

            // Esperar a que el login termine (entra al sistema o muestra el error)
            Esperar(() => !Driver.Url.Contains("/Account/Login")
                          || Driver.PageSource.Contains("id=\"error-login\""));
        }
        protected void IniciarSesionAdmin() => IniciarSesion(UsuarioAdmin, PasswordAdmin);
        protected void CrearDueno(string nombre, string telefono, string email = "")
        {
            IrA("/Duenos/Create");
            LlenarCampo("NombreCompleto", nombre);
            LlenarCampo("Telefono", telefono);
            LlenarCampo("Email", email);
            Driver.FindElement(By.Id("guardar")).Click();

            // Esperar a que guarde (vuelve a la lista) o muestre errores de validación
            Esperar(() => !Driver.Url.Contains("/Duenos/Create")
                          || Driver.PageSource.Contains("field-validation-error"));
        }

        protected void LlenarCampo(string id, string valor)
        {
            var campo = Driver.FindElement(By.Id(id));
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].removeAttribute('maxlength');", campo);
            campo.Clear();
            campo.SendKeys(valor);
        }

        protected By FilaDe(string nombre) =>
            By.XPath($"//table[@id='tabla-duenos']//tr[td[normalize-space(.)='{nombre}']]");

        protected string NombreUnico() => "Auto_" + Guid.NewGuid().ToString("N")[..8];

        protected string TextoDe(By by) => Driver.FindElement(by).Text;

        protected string ErrorDeCampo(string campo) =>
            TextoDe(By.CssSelector($"span[data-valmsg-for='{campo}']"));

        
        protected void Esperar(Func<bool> condicion, int segundos = 10)
        {
            var fin = DateTime.Now.AddSeconds(segundos);
            while (DateTime.Now < fin)
            {
                try { if (condicion()) return; } catch (WebDriverException) { }
                Thread.Sleep(200);
            }
        }
    }
}
