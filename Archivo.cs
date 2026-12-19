using System;
using System.Globalization;
using System.IO;
using System.Xml.Linq;

namespace HappyPet
{
    internal static class Archivo
    {
        private static readonly CultureInfo Invariable = CultureInfo.InvariantCulture;

        public static Veterinaria Cargar(string ruta)
        {
            var v = new Veterinaria();
            if (!File.Exists(ruta)) return v;
            var raiz = XDocument.Load(ruta).Root;
            if (raiz == null || raiz.Name != "HappyPet" || (string)raiz.Attribute("version") != "1")
                throw new FormatException("El archivo no es una base HappyPet versión 1.");
            foreach (var e in raiz.Elements("mascota"))
            {
                int id = (int)e.Attribute("id");
                var edad = (int)e.Attribute("edad");
                var peso = (decimal)e.Attribute("peso");
                var nombre = (string)e.Attribute("nombre");
                var responsable = (string)e.Attribute("responsable");
                Mascota m;
                switch ((string)e.Attribute("tipo"))
                {
                    case "perro": m = new Perro(id,nombre,edad,peso,responsable,(string)e.Attribute("raza")); break;
                    case "gato": m = new Gato(id,nombre,edad,peso,responsable,(bool)e.Attribute("interior")); break;
                    default: throw new FormatException("Tipo de mascota inválido.");
                }
                var fecha = (string)e.Attribute("fechaRegistro");
                if (fecha != null)
                    m.Vacunar((string)e.Attribute("registro"),DateTime.ParseExact(fecha,"O",Invariable,DateTimeStyles.RoundtripKind));
                v.AgregarMascota(m);
            }
            foreach (var e in raiz.Elements("turno"))
                v.AgregarTurno(new Turno((int)e.Attribute("mascotaId"),
                    DateTime.ParseExact((string)e.Attribute("fecha"),"O",Invariable,DateTimeStyles.RoundtripKind),
                    (string)e.Attribute("motivo")));
            return v;
        }

        public static void Guardar(Veterinaria v,string ruta)
        {
            var raiz = new XElement("HappyPet",new XAttribute("version","1"));
            for (int i = 0; i < v.CantidadMascotas(); i++)
            {
                Mascota m = v.VerMascota(i);
                var e = new XElement("mascota",new XAttribute("id",m.Id),new XAttribute("nombre",m.Nombre),
                    new XAttribute("edad",m.Edad),new XAttribute("peso",m.PesoKg),
                    new XAttribute("responsable",m.Responsable));
                if (m is Perro)
                {
                    e.Add(new XAttribute("tipo","perro"),new XAttribute("raza",((Perro)m).Raza));
                }
                else
                {
                    e.Add(new XAttribute("tipo","gato"),new XAttribute("interior",((Gato)m).EsDeInterior));
                }
                if (m.FechaUltimoRegistro.HasValue)
                    e.Add(new XAttribute("fechaRegistro",m.FechaUltimoRegistro.Value.ToString("O",Invariable)),
                        new XAttribute("registro",m.UltimoRegistro));
                raiz.Add(e);
            }
            for (int i = 0; i < v.CantidadTurnos(); i++)
            {
                Turno t = v.VerTurno(i);
                raiz.Add(new XElement("turno",new XAttribute("mascotaId",t.MascotaId),
                    new XAttribute("fecha",t.Fecha.ToString("O",Invariable)),new XAttribute("motivo",t.Motivo)));
            }
            string temporal = ruta + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                new XDocument(raiz).Save(temporal);
                if (File.Exists(ruta)) File.Replace(temporal,ruta,null);
                else File.Move(temporal,ruta);
            }
            finally { if (File.Exists(temporal)) File.Delete(temporal); }
        }
    }
}
