using System;
using System.Globalization;
using System.IO;

namespace HappyPet
{
    internal static class Program
    {
        private static readonly CultureInfo Ar = CultureInfo.GetCultureInfo("es-AR");

        public static int Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--pruebas")
            {
                try { Probar(); Console.WriteLine("Pruebas internas: OK"); return 0; }
                catch (Exception e) { Console.Error.WriteLine(e); return 1; }
            }
            if (args.Length > 1) { Console.Error.WriteLine("Uso: HappyPet [ruta XML | --pruebas]"); return 2; }
            string ruta = args.Length == 1 ? args[0] : "happypet.xml";
            Veterinaria v;
            try
            {
                bool nueva = !File.Exists(ruta);
                v = Archivo.Cargar(ruta);
                if (nueva)
                {
                    CargarEjemplos(v);
                    Archivo.Guardar(v,ruta);
                    Console.WriteLine("Base nueva: se cargaron 4 mascotas ficticias de ejemplo.");
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine("No se pudo abrir o inicializar la base; no se reemplazaron datos: " + e.Message);
                return 1;
            }

            while (true)
            {
                Console.WriteLine("\nHappyPet | 1 Listar | 2 Alta | 3 Total estimado | 4 Mayor edad | 5 Registrar vacunación | 6 Agendar turno | 7 Ver turnos | 0 Salir");
                string op = Console.ReadLine();
                if (op == null || op.Trim() == "0") return 0;
                try
                {
                    switch (op.Trim())
                    {
                        case "1":
                            if (v.CantidadMascotas() == 0) Console.WriteLine("No hay mascotas.");
                            for (int i = 0; i < v.CantidadMascotas(); i++) Console.WriteLine(v.VerMascota(i));
                            break;
                        case "2":
                            Alta(v);
                            Archivo.Guardar(v,ruta);
                            Console.WriteLine("Mascota registrada.");
                            break;
                        case "3":
                            Console.WriteLine(string.Format(Ar,"Total estimado: ${0:N2}",Total(v)));
                            break;
                        case "4":
                            var mayor = Mayor(v);
                            Console.WriteLine(mayor == null ? "No hay mascotas." : mayor.ToString());
                            break;
                        case "5":
                            IVacunable mascota = v.BuscarMascota(Entero("ID de mascota: "));
                            string referencia = Leer("Referencia del registro: ");
                            mascota.Vacunar(referencia,DateTime.Today);
                            Archivo.Guardar(v,ruta);
                            Console.WriteLine("Vacunación registrada.");
                            break;
                        case "6":
                            int id = Entero("ID de mascota: ");
                            v.BuscarMascota(id);
                            DateTime fecha;
                            if (!DateTime.TryParseExact(Leer("Fecha y hora (dd/MM/yyyy HH:mm): "),"dd/MM/yyyy HH:mm",
                                    Ar,DateTimeStyles.None,out fecha) || fecha <= DateTime.Now)
                                throw new ArgumentException("Ingresá una fecha y hora futura válidas.");
                            for (int i = 0; i < v.CantidadTurnos(); i++)
                                if (v.VerTurno(i).Fecha == fecha)
                                    throw new ArgumentException("Ya hay un turno en ese horario.");
                            v.AgregarTurno(new Turno(id,fecha,Leer("Motivo: ")));
                            Archivo.Guardar(v,ruta);
                            Console.WriteLine("Turno agendado.");
                            break;
                        case "7":
                            if (v.CantidadTurnos() == 0) Console.WriteLine("No hay turnos.");
                            for (int i = 0; i < v.CantidadTurnos(); i++)
                            {
                                Turno t = v.VerTurno(i);
                                Console.WriteLine("{0:dd/MM/yyyy HH:mm} - {1} (#{2}) - {3}",
                                    t.Fecha,v.BuscarMascota(t.MascotaId).Nombre,t.MascotaId,t.Motivo);
                            }
                            break;
                        default: Console.WriteLine("Opción inválida."); break;
                    }
                }
                catch (EndOfStreamException) { return 0; }
                catch (IOException e) { Console.Error.WriteLine("No se pudo guardar: " + e.Message); return 1; }
                catch (UnauthorizedAccessException e) { Console.Error.WriteLine("No se pudo guardar: " + e.Message); return 1; }
                catch (ArgumentException e) { Console.WriteLine(e.Message); }
                catch (FormatException e) { Console.WriteLine(e.Message); }
            }
        }

        private static string Leer(string mensaje)
        {
            Console.Write(mensaje);
            string s = Console.ReadLine();
            if (s == null) throw new EndOfStreamException();
            return Mascota.TextoObligatorio(s);
        }

        private static int Entero(string mensaje)
        {
            int n;
            if (!int.TryParse(Leer(mensaje),NumberStyles.Integer,Ar,out n))
                throw new ArgumentException("Ingresá un número entero válido.");
            return n;
        }

        private static void Alta(Veterinaria v)
        {
            string tipo = Leer("Especie (P/G): ").ToUpperInvariant();
            if (tipo != "P" && tipo != "G") throw new ArgumentException("Usá P para perro, G para gato.");
            int id = 1;
            for (int i = 0; i < v.CantidadMascotas(); i++) id = Math.Max(id,v.VerMascota(i).Id + 1);
            string nombre = Leer("Nombre: ");
            int edad = Entero("Edad en años: ");
            decimal peso;
            var s = Leer("Peso en kg (ej. 5,5): ").Replace(',','.');
            if (!decimal.TryParse(s,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out peso))
                throw new ArgumentException("Peso inválido. No uses separador de miles.");
            string responsable = Leer("Responsable: ");
            if (tipo == "P") v.AgregarMascota(new Perro(id,nombre,edad,peso,responsable,Leer("Raza: ")));
            else
            {
                string interior = Leer("¿Es de interior? (S/N): ").ToUpperInvariant();
                if (interior != "S" && interior != "N") throw new ArgumentException("Ingresá S o N.");
                v.AgregarMascota(new Gato(id,nombre,edad,peso,responsable,interior == "S"));
            }
        }

        internal static decimal Total(Veterinaria v)
        {
            decimal total = 0;
            for (int i = 0; i < v.CantidadMascotas(); i++) total += v.VerMascota(i).CostoAtencion();
            return total;
        }

        internal static Mascota Mayor(Veterinaria v)
        {
            Mascota mayor = null;
            for (int i = 0; i < v.CantidadMascotas(); i++)
            {
                Mascota actual = v.VerMascota(i);
                if (mayor == null || actual.Edad > mayor.Edad) mayor = actual;
            }
            return mayor;
        }

        private static void CargarEjemplos(Veterinaria v)
        {
            v.AgregarMascota(new Perro(1,"Otto",15,25m,"Alex","Pitbull"));
            v.AgregarMascota(new Perro(2,"Otto",10,25m,"Cris","Pitbull"));
            v.AgregarMascota(new Gato(3,"Mishi",5,8m,"Ariel",true));
            v.AgregarMascota(new Gato(4,"Mishi",5,8m,"Dani",false));
        }

        private static void Exigir(bool ok,string detalle)
        {
            if (!ok) throw new InvalidOperationException("Prueba fallida: " + detalle);
        }

        private static void Probar()
        {
            var v = new Veterinaria();
            Exigir(Mayor(v) == null && Total(v) == 0m,"base vacía");
            var recienNacidos = new Veterinaria();
            recienNacidos.AgregarMascota(new Gato(1,"Prueba",0,1m,"Demo",true));
            Exigir(Mayor(recienNacidos).Id == 1,"mayor cuando todas tienen 0 años");
            CargarEjemplos(v);
            Exigir(v.VerMascota(0).CostoAtencion() == 3500m,"fórmula perro");
            Exigir(v.VerMascota(2).CostoAtencion() == 2000m,"gato interior");
            Exigir(v.VerMascota(3).CostoAtencion() == 3000m,"gato exterior");
            Exigir(Total(v) == 12000m,"total polimórfico");
            Exigir(Mayor(v).Id == 1,"mayor edad");
            bool duplicado = false;
            try { v.AgregarMascota(v.VerMascota(0)); } catch (ArgumentException) { duplicado = true; }
            Exigir(duplicado,"ID duplicado");
            bool turnoInvalido = false;
            try { v.AgregarTurno(new Turno(999,DateTime.Today,"Control")); } catch (ArgumentException) { turnoInvalido = true; }
            Exigir(turnoInvalido,"turno sin mascota");
            var fecha = new DateTime(2030,6,1,12,30,0);
            IVacunable perro = v.BuscarMascota(1);
            perro.Vacunar("Ref. & 123",fecha);
            IVacunable gato = v.BuscarMascota(3);
            gato.Vacunar("Ref. 456",fecha);
            v.AgregarTurno(new Turno(1,fecha.AddDays(1),"Control <demo>"));
            string ruta = Path.Combine(Path.GetTempPath(),"happypet-" + Guid.NewGuid().ToString("N") + ".xml");
            try
            {
                Archivo.Guardar(v,ruta);
                Archivo.Guardar(v,ruta);
                Veterinaria otra = Archivo.Cargar(ruta);
                Exigir(otra.CantidadMascotas() == 4 && Total(otra) == Total(v),"guardar y recuperar mascotas");
                Exigir(otra.BuscarMascota(1).UltimoRegistro == "Ref. & 123" && otra.BuscarMascota(3).FechaUltimoRegistro == fecha,
                    "guardar dos registros por interfaz");
                Exigir(otra.CantidadTurnos() == 1 && otra.VerTurno(0).Motivo == "Control <demo>","guardar turnos");
            }
            finally { if (File.Exists(ruta)) File.Delete(ruta); }
        }
    }
}
