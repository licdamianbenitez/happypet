using System;

namespace HappyPet
{
    public sealed class Perro : Mascota
    {
        public string Raza { get; private set; }
        public Perro(int id, string nombre, int edad, decimal peso, string responsable, string raza)
            : base(id,nombre,edad,peso,responsable) { Raza = TextoObligatorio(raza); }
        public override decimal CostoAtencion() { return PesoKg * 80m + 1500m; }
        public override string Detalle() { return "Perro (" + Raza + ")"; }
    }
}
