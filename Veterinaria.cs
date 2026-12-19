using System;
using System.Collections.Generic;

namespace HappyPet
{
    public sealed class Turno
    {
        public int MascotaId { get; private set; }
        public DateTime Fecha { get; private set; }
        public string Motivo { get; private set; }
        public Turno(int mascotaId, DateTime fecha, string motivo)
        {
            MascotaId = mascotaId;
            Fecha = fecha;
            Motivo = Mascota.TextoObligatorio(motivo);
        }
    }

    public sealed class Veterinaria
    {
        private readonly List<Mascota> mascotas = new List<Mascota>();
        private readonly List<Turno> turnos = new List<Turno>();
        private readonly Dictionary<int, Mascota> porId = new Dictionary<int, Mascota>();
        public int CantidadMascotas() { return mascotas.Count; }
        public Mascota VerMascota(int indice) { return mascotas[indice]; }
        public int CantidadTurnos() { return turnos.Count; }
        public Turno VerTurno(int indice) { return turnos[indice]; }
        public Mascota BuscarMascota(int id)
        {
            Mascota m;
            if (!porId.TryGetValue(id, out m)) throw new ArgumentException("No existe una mascota con ese ID.");
            return m;
        }
        public void AgregarMascota(Mascota m)
        {
            if (m == null) throw new ArgumentNullException("m");
            if (porId.ContainsKey(m.Id)) throw new ArgumentException("El ID ya está registrado.");
            porId.Add(m.Id,m);
            mascotas.Add(m);
        }
        public void AgregarTurno(Turno t)
        {
            if (t == null) throw new ArgumentNullException("t");
            BuscarMascota(t.MascotaId);
            turnos.Add(t);
        }
    }
}
