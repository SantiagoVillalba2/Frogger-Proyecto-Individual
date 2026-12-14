using frogger.BaseDeDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frogger.Arbol
{
    internal class Nodo
    {
        public Jugador Jugador;
        public Nodo Izquierda;
        public Nodo Derecha;

        public Nodo(Jugador jugador)
        {
            Jugador = jugador;
        }
    }
}
