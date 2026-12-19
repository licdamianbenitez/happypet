using System;

namespace HappyPet
{
    public sealed class Gato : Mascota
    {
        public bool EsDeInterior { get; private set; }
        public Gato(int id, string nombre, int edad, decimal peso, string responsable, bool esDeInterior)
            : base(id,nombre,edad,peso,responsable) { EsDeInterior = esDeInterior; }
        public override decimal CostoAtencion() { return EsDeInterior ? 2000m : 3000m; }
        public override string Detalle() { return EsDeInterior ? "Gato de interior" : "Gato que no es de interior"; }
    }
}
