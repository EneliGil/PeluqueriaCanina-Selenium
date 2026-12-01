using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;

namespace PeluqueriaCanina.Tests
{
    // Genera el reporte HTML: Reports/reporte.html y las capturas en Reports/Capturas
    public static class ReportHelper
    {
        public static string ProjectDir { get; } = BuscarCarpetaProyecto();
        public static string ReportsDir => Path.Combine(ProjectDir, "Reports");
        public static string CapturasDir => Path.Combine(ReportsDir, "Capturas");

        private static ExtentReports? _extent;

        public static ExtentReports Extent
        {
            get
            {
                if (_extent == null)
                {
                    Directory.CreateDirectory(CapturasDir);
                    var spark = new ExtentSparkReporter(Path.Combine(ReportsDir, "reporte.html"));
                    spark.Config.DocumentTitle = "Reporte de pruebas - Peluquería Canina";
                    spark.Config.ReportName = "Pruebas automatizadas con Selenium (C#)";
                    _extent = new ExtentReports();
                    _extent.AttachReporter(spark);
                }
                return _extent;
            }
        }

        public static void Flush() => _extent?.Flush();

        private static string BuscarCarpetaProyecto()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !dir.GetFiles("*.csproj").Any()) dir = dir.Parent;
            return dir?.FullName ?? AppContext.BaseDirectory;
        }
    }

    [SetUpFixture]
    public class GlobalSetup
    {
        [OneTimeTearDown]
        public void CerrarReporte() => ReportHelper.Flush();
    }
}
