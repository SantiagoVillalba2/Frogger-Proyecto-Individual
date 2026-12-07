using frogger.Jueguito;
using frogger.Sprites;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frogger.Autos
{
    internal class Auto
    {
        public float Velocidad; // Píxeles por segundo
        public int Direccion;  // 1 va a ser para la derecha y -1 para la izquierda
        Sprite sprite; // la imagen, la posición y el tamaño del auto

        public Auto(Texture2D textura, float y, float velocidad, int direccion)
        {
            sprite = new Sprite(textura, new Vector2(0, y), textura.Width, textura.Height);
            Velocidad = velocidad;
            Direccion = direccion;
        }

        // mueve el auto solo hacia adelante (solamente cambia su dirección en X)
        public void Mover(float tiempo)
        {
            float nuevaX = sprite.posicion.X + Direccion * Velocidad * tiempo;
            sprite.posicion = new Vector2(nuevaX, sprite.posicion.Y);
        }

        // lo pone por donde tiene que entrar
        public void ColocarAlInicio()
        {
            float x;

            if (Direccion == 1) 
            {
                x = -sprite.ancho / 2f; // entra por la izquierda
            }
            else
            {
                x = ValoresConstantes.AnchoVentana + sprite.ancho / 2f; // entra por la derecha
            }

            sprite.posicion = new Vector2(x, sprite.posicion.Y);
        }

        //solamente detecta si ya salió de la pantalla
        public bool SalioDePantalla()
        {
            if (Direccion == 1)
            {
                return sprite.posicion.X - sprite.ancho / 2f > ValoresConstantes.AnchoVentana;
            }
            return sprite.posicion.X + sprite.ancho / 2f < 0;
        }

        // un rectángulo centrado en el auto para detectar choques
        public Rectangle ObtenerHitbox()
        {
            int ancho = ValoresConstantes.HitboxAutoAncho;
            int alto = ValoresConstantes.HitboxAutoAlto;
            return new Rectangle((int)sprite.posicion.X - ancho / 2, (int)sprite.posicion.Y - alto / 2, ancho, alto);
        }

        // un draw que dibuja el auto
        public void Dibujar(SpriteBatch spriteBatch)
        {
            sprite.Dibujar(spriteBatch);
        }
    }


}
