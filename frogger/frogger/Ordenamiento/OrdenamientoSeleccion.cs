using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using frogger.BaseDeDatos;

namespace frogger.Ordenamiento
{
    internal class OrdenamientoSeleccion
    {
        // mayor a menor puntaje
        public void Ordenar(List<Partida> partidas)
        {
            // i es la posición que vamos a completar
            for(int i = 0; i < partidas.Count - 1; i++)
            {
                int mayor = i; // el mayor es el primero sin ordenar
                // buscamos en el resto de la lista uno más grande
                for (int o = i + 1; o < partidas.Count - 1; o++)
                {
                    if (partidas[o].puntaje > partidas[mayor].puntaje)
                    {
                        mayor = o; // se guarda la posición
                    }
                }
                // intercambio mayor encontrado con el de la posición en i
                Partida auxiliar = partidas[i];
                partidas[i] = partidas[mayor];
                partidas[mayor] = auxiliar;
            }
        }
    }
}
