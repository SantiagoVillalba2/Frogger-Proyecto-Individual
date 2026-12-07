using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frogger.Autos
{
    internal class Carril
    {
        float velocidad;
        float anchoAuto; // para saber la separación entre los autos
        Random azar;

        Queue<Auto> colaEspera; // una cola para los autos que esperan para salir
        List<Auto> autosActivos; // autos que ya están en la pantalla

        float temporizador; // tiempo desde que se fue el último auto
        float tiempoParaSiguiente; // cuánto hay que esperar para que salga el próximo auto

        public Carril(Texture2D autoDerecha, Texture2D autoIzquierda, float y, int direccion, float velocidad, Random azar)
        {
            this.velocidad = velocidad;
            this.azar = azar;

            // se elije la dirección de la imagen dependiendo del auto que salga
            Texture2D spriteAuto;
            if (direccion == 1)
            {
                spriteAuto = autoDerecha;
            }
            else
            {
                spriteAuto = autoIzquierda;
            }
            anchoAuto = spriteAuto.Width;

            colaEspera = new Queue<Auto>();
            autosActivos = new List<Auto>();
            temporizador = 0f;
            tiempoParaSiguiente = 0.5f;

            // se crean 6 autos y van todos a la cola
            for (int i = 0; i < 6; i++)
            {
                colaEspera.Enqueue(new Auto(spriteAuto, y, velocidad, direccion));
            }

            // se simulan unos segundos para que al empezar la calle no esté vacía
            // y haya autos circulando
            for (int i = 0; i < 100; i++)
            {
                Actualizar(0.1f);
            }
        }

        // Se llama en cada cuadro del juego
        public void Actualizar(float tiempo)
        {
            temporizador += tiempo;

            // si ya pasó el tiempo y hay un auto esperando, sale
            if (temporizador >= tiempoParaSiguiente && colaEspera.Count > 0)
            {
                Auto auto = colaEspera.Dequeue(); // saca al primero que esté en la fila
                auto.ColocarAlInicio();
                autosActivos.Add(auto);

                temporizador = 0f;

                // una separación al azar entre cada auto que salga
                float separacion = azar.Next(180, 380);
                tiempoParaSiguiente = (anchoAuto + separacion) / velocidad;
            }

            // se mueven los autos (de atrás para adelante, porque vamos a borrar algunos)
            for (int i = autosActivos.Count - 1; i >= 0; i--)
            {
                Auto auto = autosActivos[i];
                auto.Mover(tiempo);

                if (auto.SalioDePantalla())
                {
                    autosActivos.RemoveAt(i);
                    colaEspera.Enqueue(auto); // Vuelve al final de la fila
                }
            }
        }

        // revisa si alguno de los autos activos chocó con la rana
        public bool HayChoque(Rectangle hitboxRana)
        {
            foreach (Auto auto in autosActivos)
            {
                if (auto.ObtenerHitbox().Intersects(hitboxRana))
                {
                    return true;
                }
            }
            return false;
        }
        public void Dibujar(SpriteBatch spriteBatch)
        {
            foreach (Auto auto in autosActivos)
            {
                auto.Dibujar(spriteBatch);
            }
        }
    }
}
