using System;
using System.Collections.Generic;
using System.Linq;
using PeluqueriaCanina.BLL.Modelos;
using PeluqueriaCanina.DAL;

namespace PeluqueriaCanina.PL
{
    class Program
    {
        // Instancia de repositorios (Capa de Negocio y Datos)
        private static readonly DuenoRepository duenoRepo = new DuenoRepository();
        private static readonly MascotaRepository mascotaRepo = new MascotaRepository();
        private static readonly ServicioRepository servicioRepo = new ServicioRepository();
        private static readonly CitaRepository citaRepo = new CitaRepository();
        private static readonly FacturaRepository facturaRepo = new FacturaRepository();

        static void EscribirConColor(string texto, ConsoleColor color = ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(texto);
            Console.ResetColor();
        }

        static void EscribirError(string mensaje)
        {
            EscribirConColor($"[ERROR] {mensaje}", ConsoleColor.Red);
        }

        static void EscribirExito(string mensaje)
        {
            EscribirConColor($"[ÉXITO] {mensaje}", ConsoleColor.Green);
        }


        static void Main(string[] args)
        {
            Console.Title = "Gestor de Peluquería Canina - GroomApp";

            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=================================================");
                // Color para el título principal
                EscribirConColor("        GESTOR DE PELUQUERÍA CANINA GROOMAPP     ", ConsoleColor.Cyan);
                Console.WriteLine("=================================================");

                // Colores para las opciones del menú
                EscribirConColor("1. Gestión de Dueños", ConsoleColor.Yellow);
                EscribirConColor("2. Gestión de Mascotas", ConsoleColor.Yellow);
                EscribirConColor("3. Gestión de Servicios", ConsoleColor.Yellow);
                EscribirConColor("4. Gestión de Citas", ConsoleColor.Yellow);
                EscribirConColor("5. Gestión de Facturación", ConsoleColor.Yellow);
                EscribirConColor("0. Salir", ConsoleColor.DarkRed);

                Console.WriteLine("-------------------------------------------------");
                Console.Write("Seleccione una opción: ");

                string? opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        GestionarDuenos();
                        break;
                    case "2":
                        GestionarMascotas();
                        break;
                    case "3":
                        GestionarServicios();
                        break;
                    case "4":
                        GestionarCitas();
                        break;
                    case "5":
                        MenuFacturacion();
                        break;
                    case "0":
                        salir = true;
                        break;
                    default:
                        EscribirError("Opción no válida. Presione Enter para continuar.");
                        Console.ReadLine();
                        break;
                }
            }
            EscribirConColor("Aplicación finalizada. ¡Adiós!", ConsoleColor.Magenta);
        }

        // =======================================================================
        // METODOS DE GESTION POR ENTIDAD
        // =======================================================================

        static void GestionarDuenos()
        {
            Console.Clear();
            EscribirConColor("--- GESTIÓN DE DUEÑOS ---", ConsoleColor.Green);
            Console.WriteLine("1. Agregar Dueño");
            Console.WriteLine("2. Listar Dueños ");
            Console.WriteLine("3. Actualizar Dueño ");
            Console.WriteLine("4. Eliminar Dueño ");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Opción: ");

            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": AgregarDueno(); break;
                case "2": ListarDuenos(true); break;
                case "3": ActualizarDueno(); break;
                case "4": EliminarDueno(); break;
            }

            if (opcion != "0")
            {
                Console.WriteLine("\nPresione Enter para continuar...");
                Console.ReadLine();
            }
        }

        // ===================================
        // DUEÑOS - CRUD
        // ===================================

        static void AgregarDueno()
        {
            EscribirConColor("\n--- AGREGAR NUEVO DUEÑO ---", ConsoleColor.Yellow);
            Console.Write("Nombre Completo: ");
            string? nombre = Console.ReadLine();
            Console.Write("Teléfono: ");
            string? telefono = Console.ReadLine();
            Console.Write("Email (opcional): ");
            string? email = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(telefono))
            {
                EscribirError("Nombre y Teléfono son obligatorios.");
                return;
            }

            Dueno nuevo = new Dueno(0, nombre, telefono, email ?? string.Empty);

            if (duenoRepo.Agregar(nuevo))
            {
                EscribirExito($"Dueño '{nombre}' agregado exitosamente.");
            }
            else
            {
                EscribirError("No se pudo agregar el dueño.");
            }
        }

        static void ListarDuenos(bool pausar)
        {
            EscribirConColor("\n--- LISTA DE DUEÑOS ---", ConsoleColor.DarkYellow);
            List<Dueno> duenos = duenoRepo.ObtenerTodos();

            if (!duenos.Any())
            {
                Console.WriteLine("No hay dueños registrados.");
                return;
            }

            foreach (var d in duenos)
            {
                Console.WriteLine($"ID {d.Id}: {d.ObtenerDetalles(true)}");
            }
        }

        static void ActualizarDueno()
        {
            ListarDuenos(false);
            Console.Write("\nIngrese el ID del dueño a actualizar: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            Dueno? duenoExistente = duenoRepo.ObtenerPorId(id);
            if (duenoExistente == null)
            {
                EscribirError("Dueño no encontrado.");
                return;
            }

            Console.WriteLine($"\nActualizando a: {duenoExistente.NombreCompleto}");
            Console.Write($"Nuevo Teléfono ({duenoExistente.Telefono}): ");
            string? nuevoTelefono = Console.ReadLine();
            Console.Write($"Nuevo Email ({duenoExistente.Email ?? "N/A"}): ");
            string? nuevoEmail = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(nuevoTelefono)) duenoExistente.Telefono = nuevoTelefono;
            if (!string.IsNullOrWhiteSpace(nuevoEmail)) duenoExistente.Email = nuevoEmail;

            if (duenoRepo.Actualizar(duenoExistente))
            {
                EscribirExito("Dueño actualizado exitosamente.");
            }
            else
            {
                EscribirError("al actualizar dueño.");
            }
        }

        static void EliminarDueno()
        {
            ListarDuenos(false);
            Console.Write("\nIngrese el ID del dueño a ELIMINAR: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            if (duenoRepo.Eliminar(id))
            {
                EscribirExito($"Dueño con ID {id} eliminado (si no tiene mascotas asociadas).");
            }
            else
            {
                EscribirError("al eliminar dueño. (Verifique si tiene mascotas asociadas).");
            }
        }

        // ===================================
        // MASCOTAS - CRUD (Similar a Dueños)
        // ===================================

        static void GestionarMascotas()
        {
            Console.Clear();
            EscribirConColor("--- GESTIÓN DE MASCOTAS ---", ConsoleColor.Green);
            Console.WriteLine("1. Agregar Mascota");
            Console.WriteLine("2. Listar Mascotas ");
            Console.WriteLine("3. Actualizar Mascota "); 
            Console.WriteLine("4. Eliminar Mascota");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Opción: ");

            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": AgregarMascota(); break;
                case "2": ListarMascotas(); break;
                case "3": ActualizarMascota(); break;
                case "4": EliminarMascota(); break;
            }

            if (opcion != "0")
            {
                Console.WriteLine("\nPresione Enter para continuar...");
                Console.ReadLine();
            }
        }

        static void AgregarMascota()
        {
            EscribirConColor("\n--- AGREGAR NUEVA MASCOTA ---", ConsoleColor.Yellow);
            ListarDuenos(false);
            Console.Write("ID del Dueño: ");
            if (!int.TryParse(Console.ReadLine(), out int duenoId)) return;

            if (duenoRepo.ObtenerPorId(duenoId) == null)
            {
                EscribirError("Dueño no encontrado. Debe existir un Dueño antes de crear la Mascota.");
                return;
            }

            Console.Write("Nombre de la Mascota: ");
            string? nombre = Console.ReadLine();
            Console.Write("Raza: ");
            string? raza = Console.ReadLine();
            Console.Write("Peso (kg): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal peso)) return;
            Console.Write("Fecha Nacimiento (YYYY-MM-DD): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime fechaNacimiento)) return;

            Mascota nueva = new Mascota(0, nombre ?? "Sin Nombre", raza ?? "Desconocida", peso, fechaNacimiento, duenoId);

            if (mascotaRepo.Agregar(nueva))
            {
                EscribirExito($"Mascota '{nueva.Nombre}' agregada.");
            }
            else
            {
                EscribirError("No se pudo agregar la mascota.");
            }
        }

        static void ListarMascotas()
        {
            EscribirConColor("\n--- LISTA DE MASCOTAS ---", ConsoleColor.DarkYellow);
            List<Mascota> mascotas = mascotaRepo.ObtenerTodos();

            if (!mascotas.Any())
            {
                Console.WriteLine("No hay mascotas registradas.");
                return;
            }

            foreach (var m in mascotas)
            {
                Console.WriteLine($"{m.ObtenerDetalles()}");
                if (m.Dueno != null)
                {
                    EscribirConColor($"    -> Dueño: {m.Dueno.NombreCompleto} | T: {m.Dueno.Telefono}", ConsoleColor.Blue);
                }
            }
        }

        static void EliminarMascota()
        {
            Console.Clear();
            EscribirConColor("--- ELIMINAR MASCOTA ---", ConsoleColor.Red);

            ListarMascotas();

            Console.Write("\nIngrese el ID de la mascota a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int idMascota) || idMascota <= 0)
            {
                Console.WriteLine("[ERROR] ID inválido.");
                Console.ReadKey();
                return;
            }

            // Llama al método de la capa DAL (MascotaRepository)
            if (mascotaRepo.Eliminar(idMascota))
            {
                EscribirConColor($"[ÉXITO] Mascota con ID {idMascota} eliminada correctamente.", ConsoleColor.Cyan);
            }
            else
            {
                Console.WriteLine("[ERROR] No se pudo eliminar la mascota.");
                // Mensaje de ayuda crucial
                EscribirConColor("POSIBLE CAUSA: Esta mascota puede tener citas asociadas. Debe eliminar las citas primero o eliminar una mascota sin historial.", ConsoleColor.Yellow);
            }
            Console.ReadKey();
        }


        static void ActualizarMascota()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR MASCOTA ---");

            // Muestra la lista para que el usuario pueda elegir el ID a actualizar
            // Asume que tienes un método ListarMascotas(bool esperarTecla)
            ListarMascotas();

            Console.Write("\nIngrese el ID de la mascota a actualizar (0 para cancelar): ");
            if (!int.TryParse(Console.ReadLine(), out int idMascota) || idMascota == 0)
            {
                Console.WriteLine("Actualización cancelada.");
                return;
            }

            // 1. Obtener la mascota existente
            Mascota? mascotaExistente = mascotaRepo.ObtenerPorId(idMascota);
            if (mascotaExistente == null)
            {
                Console.WriteLine("[ERROR] Mascota no encontrada.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\n--- EDITANDO: {mascotaExistente.ObtenerDetalles()} ---");
            Console.WriteLine("(Deje el campo vacío y presione Enter para mantener el valor actual)");

            // 2. Pedir nuevos datos (si el campo se deja vacío, se mantiene el valor original)

            // Nombre
            Console.Write($"Nuevo Nombre [{mascotaExistente.Nombre}]: ");
            string? nuevoNombre = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nuevoNombre)) mascotaExistente.Nombre = nuevoNombre;

            // Raza
            Console.Write($"Nueva Raza [{mascotaExistente.Raza}]: ");
            string? nuevaRaza = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nuevaRaza)) mascotaExistente.Raza = nuevaRaza;

            // Peso
            Console.Write($"Nuevo Peso ({mascotaExistente.Peso}) [decimal o vacío]: ");
            string? inputPeso = Console.ReadLine();
            // Intenta parsear solo si el input no está vacío
            if (!string.IsNullOrWhiteSpace(inputPeso) && decimal.TryParse(inputPeso, out decimal nuevoPeso))
            {
                mascotaExistente.Peso = nuevoPeso;
            }

            // Fecha de Nacimiento
            Console.Write($"Nueva Fecha de Nacimiento ({mascotaExistente.FechaNacimiento:d}) [dd/MM/yyyy o vacío]: ");
            string? inputFecha = Console.ReadLine();
            // Intenta parsear solo si el input no está vacío
            if (!string.IsNullOrWhiteSpace(inputFecha) && DateTime.TryParse(inputFecha, out DateTime nuevaFecha))
            {
                mascotaExistente.FechaNacimiento = nuevaFecha;
            }

            // Dueño ID (Permite cambiar el dueño de la mascota)
            Console.WriteLine("\n--- DUEÑOS DISPONIBLES ---");
            // Muestra la lista de dueños disponibles
            List<Dueno> duenos = duenoRepo.ObtenerTodos();
            foreach (var d in duenos)
            {
                Console.WriteLine($"[ID: {d.Id}] {d.NombreCompleto} - Teléfono: {d.Telefono}");
            }

            Console.Write($"Nuevo Dueño ID ({mascotaExistente.DuenoID}) [ID o vacío]: ");
            string? inputDuenoID = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(inputDuenoID) && int.TryParse(inputDuenoID, out int nuevoDuenoID))
            {
                // 3. Validación de que el Dueño ID existe antes de asignar
                Dueno? duenoExiste = duenoRepo.ObtenerPorId(nuevoDuenoID);
                if (duenoExiste != null)
                {
                    mascotaExistente.DuenoID = nuevoDuenoID;
                    Console.WriteLine($"-> Dueño actualizado a: {duenoExiste.NombreCompleto}");
                }
                else
                {
                    Console.WriteLine("[ADVERTENCIA] El Dueño ID ingresado no existe. Se mantiene el dueño actual.");
                }
            }


            // 4. Llamar al repositorio para actualizar
            if (mascotaRepo.Actualizar(mascotaExistente))
            {
                Console.WriteLine($"\n[ÉXITO] Mascota con ID {mascotaExistente.Id} actualizada correctamente.");
                Console.WriteLine($"- Nuevo detalle: {mascotaExistente.ObtenerDetalles()}");
            }
            else
            {
                Console.WriteLine("\n[ERROR] No se pudo actualizar la mascota. Verifique el ID del dueño o los datos numéricos.");
            }

            Console.ReadKey();
        }


        // ===================================
        // SERVICIOS - CRUD
        // ===================================

        static void GestionarServicios()
        {
            Console.Clear();
            EscribirConColor("--- GESTIÓN DE SERVICIOS ---", ConsoleColor.Green);
            Console.WriteLine("1. Agregar Servicio");
            Console.WriteLine("2. Listar Servicios");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Opción: ");

            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": AgregarServicio(); break;
                case "2": ListarServicios(true); break;
            }

            if (opcion != "0")
            {
                Console.WriteLine("\nPresione Enter para continuar...");
                Console.ReadLine();
            }
        }

        static void AgregarServicio()
        {
            EscribirConColor("\n--- AGREGAR NUEVO SERVICIO ---", ConsoleColor.Yellow);
            Console.Write("Nombre del Servicio (Ej: Baño y Corte): ");
            string? nombre = Console.ReadLine();
            Console.Write("Descripción (opcional): ");
            string? descripcion = Console.ReadLine();
            Console.Write("Precio: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal precio)) return;

            if (string.IsNullOrWhiteSpace(nombre) || precio <= 0)
            {
                EscribirError("Nombre y Precio válido son obligatorios.");
                return;
            }

            Servicio nuevo = new Servicio(0, nombre, precio) { Descripcion = descripcion };

            if (servicioRepo.Agregar(nuevo))
            {
                EscribirExito($"Servicio '{nombre}' agregado. Precio: {precio:C}");
            }
            else
            {
                EscribirError("No se pudo agregar el servicio.");
            }
        }

        static void ListarServicios(bool pausar)
        {
            EscribirConColor("\n--- LISTA DE SERVICIOS ---", ConsoleColor.DarkYellow);
            List<Servicio> servicios = servicioRepo.ObtenerTodos();

            if (!servicios.Any())
            {
                Console.WriteLine("No hay servicios registrados.");
                return;
            }

            foreach (var s in servicios)
            {
                Console.WriteLine($"{s.ObtenerDetalles()} - Desc: {s.Descripcion ?? "N/A"}");
            }
        }

        // ===================================
        // CITAS - CRUD
        // ===================================

        static void GestionarCitas()
        {
            Console.Clear();
            EscribirConColor("--- GESTIÓN DE CITAS ---", ConsoleColor.Green);
            Console.WriteLine("1. Agendar Cita");
            Console.WriteLine("2. Listar Citas");
            Console.WriteLine("3. Actualizar Estado de Cita");
            Console.WriteLine("4. Eliminar Cita");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Opción: ");

            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": AgendarCita(); break;
                case "2": ListarCitas(true); break;
                case "3": ActualizarEstadoCita(); break;
                case "4": EliminarCita(); break;
            }

            if (opcion != "0")
            {
                Console.WriteLine("\nPresione Enter para continuar...");
                Console.ReadLine();
            }
        }

        static void AgendarCita()
        {
            EscribirConColor("\n--- AGENDAR NUEVA CITA ---", ConsoleColor.Yellow);

            // 1. Seleccionar Mascota
            ListarMascotas();
            Console.Write("\nID de la Mascota para la cita: ");
            if (!int.TryParse(Console.ReadLine(), out int mascotaId)) return;
            if (mascotaRepo.ObtenerPorId(mascotaId) == null)
            {
                EscribirError("Mascota no encontrada.");
                return;
            }

            // 2. Seleccionar Servicio
            ListarServicios(false);
            Console.Write("\nID del Servicio a realizar: ");
            if (!int.TryParse(Console.ReadLine(), out int servicioId)) return;
            if (servicioRepo.ObtenerPorId(servicioId) == null)
            {
                EscribirError("Servicio no encontrado.");
                return;
            }

            // 3. Fecha y Hora
            Console.Write("Fecha y Hora (YYYY-MM-DD HH:MM): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime fechaHora)) return;

            // 4. Crear Cita
            Cita nueva = new Cita
            {
                MascotaID = mascotaId,
                ServicioID = servicioId,
                FechaHora = fechaHora,
                Estado = "Programada",
                Notas = ""
            };

            if (citaRepo.Agregar(nueva))
            {
                EscribirExito($"Cita agendada para el {fechaHora:g} (Estado: Programada).");
            }
            else
            {
                EscribirError("No se pudo agendar la cita.");
            }
        }

        static void ListarCitas(bool pausar)
        {
            EscribirConColor("\n--- LISTA DE CITAS ---", ConsoleColor.DarkYellow);
            List<Cita> citas = citaRepo.ObtenerTodos();

            if (!citas.Any())
            {
                Console.WriteLine("No hay citas registradas.");
                return;
            }

            foreach (var c in citas)
            {
                // Uso del método abstracto ObtenerDetalles
                Console.WriteLine($"ID {c.Id}: {c.ObtenerDetalles()}");
                EscribirConColor($"    -> Mascota: {c.Mascota?.Nombre ?? "N/A"} | Servicio: {c.Servicio?.NombreServicio ?? "N/A"}", ConsoleColor.DarkCyan);
            }
        }

        static void ActualizarEstadoCita()
        {
            ListarCitas(false);
            Console.Write("\nIngrese el ID de la cita a actualizar: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            Cita? citaExistente = citaRepo.ObtenerPorId(id);
            if (citaExistente == null)
            {
                EscribirError("Cita no encontrada.");
                return;
            }

            Console.WriteLine($"\nEstado actual: {citaExistente.Estado}");
            Console.WriteLine("Ingrese nuevo estado (Ej: Completada, Cancelada, Reprogramada): ");
            string? nuevoEstado = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(nuevoEstado))
            {
                citaExistente.Estado = nuevoEstado;
                if (citaRepo.Actualizar(citaExistente))
                {
                    EscribirExito($"Estado de cita actualizado a: {nuevoEstado}");
                }
                else
                {
                    EscribirError("al actualizar el estado.");
                }
            }
        }

        static void EliminarCita()
        {
            Console.Clear();
            EscribirConColor("--- ELIMINAR CITA ---", ConsoleColor.Red);

            // Muestra la lista de citas para que el usuario pueda elegir el ID
            ListarCitas(false);

            Console.Write("\nIngrese el ID de la cita a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int idCita) || idCita <= 0)
            {
                Console.WriteLine("[ERROR] ID de cita inválido.");
                Console.ReadKey();
                return;
            }

            // Llama al método de la capa DAL (CitaRepository)
            if (citaRepo.Eliminar(idCita))
            {
                EscribirConColor($"[ÉXITO] Cita con ID {idCita} eliminada correctamente.", ConsoleColor.Cyan);
            }
            else
            {
                Console.WriteLine("[ERROR] No se pudo eliminar la cita.");
            }
            Console.ReadKey();
        }

        // =======================================================================
        // [NUEVO MÓDULO] FACTURACIÓN
        // =======================================================================

        static void MenuFacturacion()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("-------------------------------------------------");
                EscribirConColor("       MENÚ DE FACTURACIÓN Y REPORTES            ", ConsoleColor.Green);
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("1. Generar Factura por Cita");
                Console.WriteLine("2. Listar todas las Facturas");
                Console.WriteLine("3. Eliminar Factura");
                EscribirConColor("0. Volver al Menú Principal", ConsoleColor.DarkRed);
                Console.WriteLine("-------------------------------------------------");

                Console.Write("Seleccione una opción: ");
                string? opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        GenerarFactura();
                        break;
                    case "2":
                        ListarFacturas();
                        break;
                    case "3":
                        EliminarFactura();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        EscribirError("Opción no válida.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void GenerarFactura()
        {
            Console.Clear();
            EscribirConColor("--- GENERAR FACTURA POR CITA ---", ConsoleColor.Yellow);

            // 1. Mostrar citas que pueden ser facturadas (ej: Completadas)
            Console.WriteLine("Citas con estado 'Completada': (Ejemplo)");
            var citasCompletadas = citaRepo.ObtenerTodos().Where(c => c.Estado == "Completada").ToList();

            if (citasCompletadas.Count == 0)
            {
                EscribirConColor("[INFO] No hay citas 'Completadas' para facturar.", ConsoleColor.Blue);
                Console.ReadKey();
                return;
            }

            foreach (var c in citasCompletadas)
            {
                Console.WriteLine($"[ID: {c.Id}] Fecha: {c.FechaHora:g} - Mascota ID: {c.MascotaID} - Servicio ID: {c.ServicioID}");
            }

            Console.Write("\nIngrese el ID de la Cita a facturar: ");
            if (!int.TryParse(Console.ReadLine(), out int citaId))
            {
                EscribirError("ID de Cita inválido.");
                Console.ReadKey();
                return;
            }

            // 2. Obtener datos de Cita y Servicio
            Cita? cita = citasCompletadas.FirstOrDefault(c => c.Id == citaId);

            if (cita == null)
            {
                EscribirError("Cita no encontrada o no está en estado 'Completada'.");
                Console.ReadKey();
                return;
            }

            Servicio? servicio = servicioRepo.ObtenerPorId(cita.ServicioID);

            if (servicio == null)
            {
                EscribirError($"No se encontró el servicio (ID: {cita.ServicioID}) para facturar.");
                Console.ReadKey();
                return;
            }

            // 3. Cálculo de la Factura (Lógica de Negocio en la Capa PL para simplicidad de la demo)
            decimal subTotal = servicio.Precio;
            const decimal tasaImpuestos = 0.18M; // 18% de impuestos
            decimal impuestos = subTotal * tasaImpuestos;
            decimal total = subTotal + impuestos;

            // 4. Crear el objeto Factura y Guardar
            Factura nuevaFactura = new Factura(
                id: 0,
                citaID: cita.Id,
                fechaEmision: DateTime.Now,
                subTotal: subTotal,
                impuestos: impuestos,
                total: total
            );

            if (facturaRepo.Agregar(nuevaFactura))
            {
                Console.WriteLine("\n=========================================");
                EscribirConColor($"Factura generada y registrada en BD.", ConsoleColor.Green);
                Console.WriteLine($"Cita: {cita.Id} | Servicio: {servicio.NombreServicio}");
                Console.WriteLine($"Subtotal: {subTotal:C} | Impuestos (18%): {impuestos:C}");
                EscribirConColor($"TOTAL A PAGAR: {total:C}", ConsoleColor.Yellow);
                Console.WriteLine("=========================================");
            }
            else
            {
                EscribirError("No se pudo guardar la factura. Verifique la conexión a la BD.");
            }
            Console.ReadKey();
        }

        static void ListarFacturas()
        {
            Console.Clear();
            EscribirConColor("--- LISTADO DE FACTURAS ---", ConsoleColor.DarkYellow);

            List<Factura> facturas = facturaRepo.ObtenerTodos();

            if (facturas.Count == 0)
            {
                Console.WriteLine("No hay facturas registradas.");
            }
            else
            {
                foreach (var f in facturas)
                {
                    // Uso del método abstracto ObtenerDetalles de Factura
                    Console.WriteLine(f.ObtenerDetalles());
                    EscribirConColor($"   Montos: SubTotal: {f.SubTotal:C} | Impuestos: {f.Impuestos:C} | TOTAL: {f.Total:C}", ConsoleColor.DarkCyan);
                }
            }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        static void EliminarFactura()
        {
            Console.Clear();
            EscribirConColor("--- ANULAR/ELIMINAR FACTURA ---", ConsoleColor.Red);

            // Es crucial listar las facturas para que el usuario sepa qué ID borrar
            ListarFacturas(); // Asumo que este método ya existe y usa facturaRepo.ObtenerTodos()

            Console.Write("\nIngrese el ID de la factura a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int idFactura) || idFactura <= 0)
            {
                Console.WriteLine("[ERROR] ID de factura inválido.");
                Console.ReadKey();
                return;
            }

            Console.Write($"¿Está seguro de eliminar la Factura ID {idFactura}? (S/N): ");
            if (Console.ReadLine()?.ToUpper() != "S")
            {
                Console.WriteLine("Eliminación cancelada.");
                Console.ReadKey();
                return;
            }

            if (facturaRepo.Eliminar(idFactura))
            {
                EscribirConColor($"[ÉXITO] Factura con ID {idFactura} eliminada correctamente.", ConsoleColor.Cyan);
            }
            else
            {
                Console.WriteLine("[ERROR] No se pudo eliminar la factura. Verifique si el ID existe.");
            }
            Console.ReadKey();
        }

    }
}