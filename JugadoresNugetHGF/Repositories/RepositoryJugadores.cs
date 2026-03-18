using JugadoresNugetHGF.Models;
using System.Xml.Linq;

namespace JugadoresNugetHGF.Repositories
{
    public class RepositoryJugadores
    {
        private XDocument document;
        public RepositoryJugadores()
        {
            string resourceName = "JugadoresNugetHGF.jugadores.xml";
            Stream stream = this.GetType().Assembly.GetManifestResourceStream(resourceName);
            this.document = XDocument.Load(stream);
        }
        public List<Jugador> GetJugadores()
        {
            var consulta = from datos in this.document.Descendants("jugador") select datos;
            List<Jugador> players = new List<Jugador>();

            foreach (var tag in consulta)
            {
                Jugador j = new Jugador();
                j.Numero = int.Parse(tag.Element("numero").Value);
                j.Nombre = tag.Element("nombre").Value;
                j.Posicion = tag.Element("posicion").Value;
                j.Edad = int.Parse(tag.Element("edad").Value);
                j.Imagen = tag.Element("imagen").Value;
                players.Add(j);
            }
            return players;
        }
    }
}

