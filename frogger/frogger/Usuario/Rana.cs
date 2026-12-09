using frogger.Jueguito;
using frogger.Sprites;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frogger.Usuario
{
    internal class Rana
    {
        Sprite sprite; // Guarda la imagen, la posición y el tamaño de la rana

        Texture2D texturaParado; // Mirando hacia arriba (posición inicial y al saltar arriba)
        Texture2D texturaIzquierda;
        Texture2D texturaDerecha;
        Texture2D texturaAbajo;

        private KeyboardState teclasAnteriores; // Teclas del cuadro anterior (para detectar CUÁNDO se aprieta)

        // Posición (centro) de la rana. Desde afuera solo se puede leer.
        public Vector2 Posicion
        {
            get { return sprite.posicion; }
        }

        public Rana(Texture2D parado, Texture2D izquierda, Texture2D derecha, Texture2D abajo)
        {
            texturaParado = parado;
            texturaIzquierda = izquierda;
            texturaDerecha = derecha;
            texturaAbajo = abajo;

            // Creamos el sprite de la rana
            sprite = new Sprite(parado, Vector2.Zero, parado.Width, parado.Height);

            Reiniciar(); // posición inicial
        }


        // Hace saltar a la rana según la tecla que se apretó.
        // Devuelve true si la rana saltó, false si no.
        public bool Saltar(KeyboardState teclas)
        {
            Vector2 direccion = Vector2.Zero;

            // Usamos else if así solo detecta una sola dirección por salto
            
            if (SeApreto(teclas, Keys.Left, Keys.A))
            {
                direccion.X -= 1;
                sprite.CambiarTextura(texturaIzquierda);
            }
            else if (SeApreto(teclas, Keys.Right, Keys.D))
            {
                direccion.X += 1;
                sprite.CambiarTextura(texturaDerecha);
            }
            else if (SeApreto(teclas, Keys.Up, Keys.W))
            {
                direccion.Y -= 1;
                sprite.CambiarTextura(texturaParado);
            }
            else if (SeApreto(teclas, Keys.Down, Keys.S))
            {
                direccion.Y += 1;
                sprite.CambiarTextura(texturaAbajo);
            }

            teclasAnteriores = teclas; // Guardamos las teclas para el próximo cuadro

            // Si no se apretó ninguna dirección, no hay salto
            if (direccion == Vector2.Zero)
            {
                return false;
            }

            // esto es el salto, se mueve usando el valor constante de cuánto salta la rana hacia la dirección elegida
            Vector2 posicionVieja = sprite.posicion;
            sprite.posicion += direccion * ValoresConstantes.TamanoSalto;
            LimitarAPantalla();

            // Si chocó con el borde y no se movió, no cuenta como salto
            return sprite.posicion != posicionVieja;
        }

        // Esto es para que cuando mantengas la tecla apretada sea solo para un salto
        private bool SeApreto(KeyboardState teclas, Keys tecla1, Keys tecla2)
        {
            bool primera = teclas.IsKeyDown(tecla1) && teclasAnteriores.IsKeyUp(tecla1);
            bool segunda = teclas.IsKeyDown(tecla2) && teclasAnteriores.IsKeyUp(tecla2);
            return primera || segunda;
        }

        // Evita que la rana se salga de la pantalla
        private void LimitarAPantalla()
        {
            float x = MathHelper.Clamp(sprite.posicion.X, 26, ValoresConstantes.AnchoVentana - 26);
            float y = MathHelper.Clamp(sprite.posicion.Y, ValoresConstantes.AltoHud + 14, ValoresConstantes.AltoVentana - 20);

            sprite.posicion = new Vector2(x, y);
        }

        // coloca la rana abajo en el centro mirando hacia arriba
        public void Reiniciar()
        {
            sprite.posicion = new Vector2(ValoresConstantes.AnchoVentana / 2f, ValoresConstantes.AltoVentana - 38);
            sprite.CambiarTextura(texturaParado);
            teclasAnteriores = Keyboard.GetState();
        }

        // hitbox de 28x28 (por los valores constantes) para detectar choques
        public Rectangle ObtenerHitbox()
        {
            int tamano = ValoresConstantes.HitboxRana;
            return new Rectangle((int)sprite.posicion.X - tamano / 2, (int)sprite.posicion.Y - tamano / 2, tamano, tamano);
        }

        public void Dibujar(SpriteBatch spriteBatch)
        {
            sprite.Dibujar(spriteBatch);
        }
    }
}
