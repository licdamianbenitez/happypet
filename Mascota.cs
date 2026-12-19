using System;

namespace HappyPet
{
    public abstract class Mascota : IVacunable
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; }
        public int Edad { get; private set; }
        public decimal PesoKg { get; private set; }
        public string Responsable { get; private set; }
        public string UltimoRegistro { get; private set; }
        public DateTime? FechaUltimoRegistro { get; private set; }

        protected Mascota(int id, string nombre, int edad, decimal peso, string responsable)
        {
            if (id < 1 || edad < 0 || edad > 50 || peso <= 0 || peso > 200)
                throw new ArgumentException("Revisá ID, edad (0 a 50) y peso (mayor que 0 y hasta 200 kg).");
            Id = id;
            Nombre = TextoObligatorio(nombre);
            Edad = edad;
            PesoKg = peso;
            Responsable = TextoObligatorio(responsable);
        }

        internal static string TextoObligatorio(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) throw new ArgumentException("El texto no puede quedar vacío.");
            return texto.Trim();
        }

        public abstract decimal CostoAtencion();
        public abstract string Detalle();

        public void Vacunar(string registro, DateTime fecha)
        {
            UltimoRegistro = TextoObligatorio(registro);
            FechaUltimoRegistro = fecha;
        }

        public override string ToString()
        {
            return string.Format("#{0} {1}, {2} años, {3:0.##} kg, {4}. Responsable: {5}. Atención: ${6:0.00}.{7}",
                Id, Nombre, Edad, PesoKg, Detalle(), Responsable, CostoAtencion(),
                FechaUltimoRegistro.HasValue 
                    ? string.Format(" Último registro: {0} ({1:dd/MM/yyyy}).", UltimoRegistro, FechaUltimoRegistro.Value) : "");
        }
    }
}
