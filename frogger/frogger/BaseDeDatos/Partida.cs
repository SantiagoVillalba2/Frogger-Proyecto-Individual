using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frogger.BaseDeDatos
{
    internal class Partida
    {
        public int id_partida { get; set; }
        public int puntaje { get; set; }
        public int id_jugador { get; set; }
    }
}
