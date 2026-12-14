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

            // Busca el primer jugador y que su nombre coincida exactamente con el ingresado
            Jugador jugador = db.jugadores.FirstOrDefault(j => j.nombre == nombre);

            // Si no encontró ningún registro con ese nombre, crea un jugador nuevo
            if (jugador == null)
            {
                jugador = new Jugador();
                jugador.nombre = nombre;
                db.jugadores.Add(jugador);
                db.SaveChanges();
            }
            // Devuelve el ID del jugador (ya sea el que existía o el recién creado)
            return jugador.id_j;
        }

        public void GuardarPartida(int idJugador, int puntaje, int saltos, int segundos, int muertes, int carriles)
        {
            using var db = new AppDbContext();

            Partida partidaNueva = new Partida();
            partidaNueva.id_jugador = idJugador;
            partidaNueva.puntaje = puntaje;
            db.partida.Add(partidaNueva);

            // Busca si el jugador ya tiene una fila de estadísticas acumuladas
            Estadistica estadistica = db.estadisticas.FirstOrDefault(e => e.id_jugador == idJugador);

            // Si es la primera vez que juega, inicializa su fila de estadísticas en cero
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
            // suma cada estadística al total histórico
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

            // Devuelve todos los registros de la tabla jugadores ordenados por ID ascendente en forma de lista
            return db.jugadores.OrderBy(j => j.id_j).ToList(); // en orden de registro
        }
    }
}
