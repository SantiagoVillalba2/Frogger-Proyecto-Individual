using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frogger.BaseDeDatos
{
    internal class GuardadoDatos
    {
        // si el nombre no existe lo crea, y devuelve su id
        public int GuardarJugador(string nombre)
        {
            using var db = new AppDbContext();
            Jugador jugador = db.jugadores.FirstOrDefault(j => j.nombre == nombre);

            if (jugador == null)
            {
                jugador = new Jugador();
                jugador.nombre = nombre;
                db.jugadores.Add(jugador);
                db.SaveChanges();
            }

            return jugador.id_j;
        }

        public void GuardarPartida(int idJugador, int puntaje, int saltos, int segundos, int muertes, int carriles)
        {
            using var db = new AppDbContext();

            Partida partidaNueva = new Partida();
            partidaNueva.id_jugador = idJugador;
            partidaNueva.puntaje = puntaje;
            db.partida.Add(partidaNueva);

            Estadistica estadistica = db.estadisticas.FirstOrDefault(e => e.id_jugador == idJugador);

            if (estadistica == null)
            {
                estadistica = new Estadistica();
                estadistica.id_jugador = idJugador;
                estadistica.saltos = 0;
                estadistica.tiempo_jugado = 0;
                estadistica.muertes = 0;
                estadistica.carriles_pasados = 0;
                db.estadisticas.Add(estadistica);
            }

            estadistica.saltos += saltos;
            estadistica.tiempo_jugado += segundos;
            estadistica.muertes += muertes;
            estadistica.carriles_pasados += carriles;

            db.SaveChanges();
        }

        // trae todos los jugadores para armar el árbol
        public List<Jugador> CargarJugadores()
        {
            using var db = new AppDbContext();
            return db.jugadores.OrderBy(j => j.id_j).ToList(); // en orden de registro
        }
    }
}
