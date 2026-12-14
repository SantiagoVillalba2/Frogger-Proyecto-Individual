using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frogger.Jueguito
{
    internal class Mapa
    {
        Texture2D textura;

        // Matriz de carriles: posicion Y, dirección (1 derecha, -1 izquierda), velocidad
        float[,] carriles =
        {
            {  55f,      1f,       110f },
            { 198f,     -1f,       150f },
            { 363f,      1f,       190f }
        };

        public Mapa(Texture2D textura)
        {
            this.textura = textura;
        }

        // cantidad de carriles
        public int CantidadCarriles
        {
            get { return carriles.GetLength(0); }
        }

        // altura del carril
        public float ObtenerY(int carril)
        {
            return ValoresConstantes.AltoHud + carriles[carril, 0];
        }

        public int ObtenerDireccion(int carril)
        {
            return (int)carriles[carril, 1];
        }

        public float ObtenerVelocidad(int carril)
        {
            return carriles[carril, 2];
        }

        // dibuja todo el mapa
        public void Dibujar(SpriteBatch spriteBatch)
        {
            Rectangle destino = new Rectangle(0, ValoresConstantes.AltoHud, ValoresConstantes.AnchoVentana, ValoresConstantes.AltoMapa);
            spriteBatch.Draw(textura, destino, Color.White);
        }

        public int ContarCarrilesPasados(float ranaY)
        {

            int pasados = 0;

            for (int i = 0; i < CantidadCarriles; i++)
            {
                // cuenta el carril si la rana ya lo cruzó
                if (ranaY + ValoresConstantes.HitboxRana / 2 <= ObtenerY(i) - ValoresConstantes.HitboxAutoAlto / 2)
                {
                    pasados++;
                }
            }
            return pasados;
        }
    }
}
