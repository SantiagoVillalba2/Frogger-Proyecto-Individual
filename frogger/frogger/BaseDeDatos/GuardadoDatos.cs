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

            // busca el primer jugador y que su nombre coincida
            Jugador jugador = db.jugadores.FirstOrDefault(j => j.nombre == nombre);

            // crea un jugador nuevo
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

            // busca si el jugador ya tiene estadísticas
            Estadistica estadistica = db.estadisticas.FirstOrDefault(e => e.id_jugador == idJugador);

            // primera vez que juega, arranca todo de 0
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
            // suma cada estadística al total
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

            // registros de la tabla, ordenados por id
            return db.jugadores.OrderBy(j => j.id_j).ToList();
        }

        // partidas sin ordenar
        public List<Partida> CargarPartidas()
        {
            using var db = new AppDbContext();
            return db.partida.ToList();
        }
    }
}
