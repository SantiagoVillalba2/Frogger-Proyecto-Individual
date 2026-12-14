using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frogger.BaseDeDatos
{
    internal class Estadistica
    {
        public int id_estadistica { get; set; }

        public int saltos { get; set; }

        public int tiempo_jugado { get; set; } // en segundos
        public int muertes { get; set; }
        public int carriles_pasados { get; set; }
        public int id_jugador { get; set; }
    }
}
