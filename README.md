# Peluquería Canina – Tarea 4: Pruebas Automatizadas con Selenium

**Autora:** Eneli Gil De La Cruz

Aplicación web de gestión para una peluquería canina (C#, ASP.NET Core MVC y SQL Server) con pruebas automatizadas hechas con **Selenium WebDriver en C#** y **NUnit**.

## Entregables

| Entregable | Enlace |
|---|---|
| Repositorio de código | https://github.com/EneliGil/PeluqueriaCanina-Selenium |
| Historias de usuario (Jira) | [PCP-1](https://eneligildelacruz.atlassian.net/browse/PCP-1) · [PCP-2](https://eneligildelacruz.atlassian.net/browse/PCP-2) · [PCP-3](https://eneligildelacruz.atlassian.net/browse/PCP-3) · [PCP-4](https://eneligildelacruz.atlassian.net/browse/PCP-4) · [PCP-5](https://eneligildelacruz.atlassian.net/browse/PCP-5) |
| Video demostrativo | PEGAR_AQUI_EL_ENLACE_DEL_VIDEO |
| Reporte HTML | `PeluqueriaCanina.Tests/Reports/reporte.html` |
| Capturas de pantalla | `PeluqueriaCanina.Tests/Reports/Capturas/` |

## Estructura del proyecto

```
PeluqueriaCanina.BLL/      Modelos de negocio (Dueño, Mascota, Servicio, Cita)
PeluqueriaCanina.DAL/      Acceso a datos con SQL Server (repositorios CRUD y login)
PeluqueriaCanina.PL/       Aplicación de consola original
PeluqueriaCanina.Web/      Aplicación web ASP.NET Core MVC (login y CRUD de Dueños)
PeluqueriaCanina.Tests/    Pruebas automatizadas con Selenium + reporte HTML
SQL/                       Script de la base de datos
```

## Historias de usuario y casos de prueba

Son 5 historias y 15 pruebas (3 por historia: camino feliz, prueba negativa y prueba de límites).

| Historia | Camino feliz | Negativa | Límites |
|---|---|---|---|
| HU1 – Inicio de sesión | Login válido | Contraseña incorrecta | Usuario de 51 caracteres |
| HU2 – Registrar dueño | Crear dueño válido | Nombre vacío | Nombre de 101 caracteres |
| HU3 – Consultar y buscar dueños | Ver listado | Búsqueda sin resultados | Búsqueda de 200 caracteres |
| HU4 – Actualizar dueño | Cambiar teléfono | Teléfono vacío | Teléfono de 16 caracteres |
| HU5 – Eliminar dueño | Eliminar dueño sin mascotas | Dueño con mascotas | ID inexistente (2147483647) |

## Cómo ejecutarlo

**Requisitos:** .NET 8 SDK, SQL Server, Google Chrome y Visual Studio 2022 (opcional).

1. **Base de datos.** Ejecutar `SQL/01_Script_BD.sql` en SQL Server Management Studio. Crea las tablas, el usuario de pruebas y los datos que usan las pruebas.
2. **Cadena de conexión.** En `PeluqueriaCanina.DAL/ConexionDAL.cs`, cambiar `Data Source=LAPTOP-BLHDVFUM` por el nombre del servidor SQL de tu equipo.
3. **Iniciar la aplicación web:**
   ```
   cd PeluqueriaCanina.Web
   dotnet run
   ```
   Abre en `http://localhost:5080`.
4. **Ejecutar las pruebas** (con la aplicación corriendo, en otra terminal):
   ```
   cd PeluqueriaCanina.Tests
   dotnet test
   ```
   También se pueden ejecutar desde el Explorador de pruebas de Visual Studio.

**Usuario de pruebas:** `admin` / `Admin123!`

## Reporte y capturas

Al terminar la ejecución se genera automáticamente:

- `PeluqueriaCanina.Tests/Reports/reporte.html`: resultado de cada prueba, con su captura de pantalla incluida.
- `PeluqueriaCanina.Tests/Reports/Capturas/`: una imagen `.png` por cada escenario.

## Tecnologías

C# · .NET 8 · ASP.NET Core MVC · SQL Server · Selenium WebDriver · NUnit · ExtentReports · Jira
