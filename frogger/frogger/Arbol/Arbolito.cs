using frogger.BaseDeDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frogger.Arbol
{
    internal class Arbolito
    {
            public Nodo raiz;

            public void Insertar(Jugador jugador)
            {
                raiz = Recursiva(raiz, jugador);
            }

            public Nodo Recursiva(Nodo nodo, Jugador jugador)
            {
                if (nodo == null)
                {
                    return new Nodo(jugador);
                }

                if (Comparar(jugador.nombre, nodo.Jugador.nombre) < 0)
                {
                    nodo.Izquierda = Recursiva(nodo.Izquierda, jugador);
                }
                else
                {
                    nodo.Derecha = Recursiva(nodo.Derecha, jugador);
                }

                return nodo;
            }

            public Jugador Buscar(string nombre)
            {
                Nodo actual = raiz;

                while (actual != null)
                {
                    int comparacion = Comparar(nombre, actual.Jugador.nombre);

                    if (comparacion == 0)
                    {
                        return actual.Jugador;
                    }

                    if (comparacion < 0)
                    {
                        actual = actual.Izquierda;
                    }
                    else
                    {
                        actual = actual.Derecha;
                    }
                }
                return null;
            }

            // no distingue mayúsculas de minúsculas: "Juan" y "juan" son el mismo usuario
            private int Comparar(string a, string b)
            {
                return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
            }
    }
}

