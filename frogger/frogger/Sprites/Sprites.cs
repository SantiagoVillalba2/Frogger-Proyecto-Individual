using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frogger.Sprites
{
    public class Sprite
    {
        // Esta es la textura, va a guardar la imagen
        public Texture2D textura;

        // Coordenadas de dónde va a estar el sprite, medido con el plano cartesiano (x, y)
        // en píxeles dentro del juego. Es la posición del CENTRO del sprite.
        // (Así, si cambiamos la imagen por otra de distinto tamaño, el sprite no "salta" de lugar).
        public Vector2 posicion { get; set; }

        // El tamaño del sprite en píxeles
        public int ancho { get; set; }
        public int alto { get; set; }

        public Sprite(Texture2D textura, Vector2 posicion, int ancho, int alto)
        {
            this.textura = textura;
            this.posicion = posicion;
            this.ancho = ancho;
            this.alto = alto;
        }

        // Cambia la imagen del sprite por otra (por ejemplo, la rana mirando a otro lado).
        // También actualiza el tamaño para que coincida con la imagen nueva.
        public void CambiarTextura(Texture2D nuevaTextura)
        {
            textura = nuevaTextura;
            ancho = nuevaTextura.Width;
            alto = nuevaTextura.Height;
        }

        // Dibuja el sprite en pantalla, centrado en su posición
        public void Dibujar(SpriteBatch spriteBatch)
        {
            Rectangle destino = new Rectangle(
                (int)posicion.X - ancho / 2,
                (int)posicion.Y - alto / 2,
                ancho,
                alto);

            spriteBatch.Draw(textura, destino, Color.White);
        }
    }
}
