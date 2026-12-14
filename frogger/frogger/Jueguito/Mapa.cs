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
        Texture2D textura; // La imagen del mapa

        // Matriz de carriles: posicion Y, dirección (1 derecha, -1 izquierda), velocidad
        float[,] carriles =
        {
            {  55f,      1f,       110f },
            { 198f,     -1f,       150f },
            { 363f,      1f,       190f }
        };

        // Textura del mapa
        public Mapa(Texture2D textura)
        {
            this.textura = textura;
        }

        // Cantidad de carriles (cantidad de filas de la matriz)
        public int CantidadCarriles
        {
            get { return carriles.GetLength(0); }
        }

        // Altura del carril en la ventana (Próximamente lo del altohud va a ser la franja del puntaje)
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

        // Dibuja la imagen del mapa estirada para que ocupe toda la zona de juego
        public void Dibujar(SpriteBatch spriteBatch)
        {
            Rectangle destino = new Rectangle(0, ValoresConstantes.AltoHud, ValoresConstantes.AnchoVentana, ValoresConstantes.AltoMapa);
            spriteBatch.Draw(textura, destino, Color.White);
        }

        public int ContarCarrilesPasados(float ranaY)
        {
            // Inicializa el contador de carriles superados en cero
            int pasados = 0;

            // Recorre todos los carriles definidos en la matriz del mapa
            for (int i = 0; i < CantidadCarriles; i++)
            {
                // Compara el borde inferior de la hitbox de la rana contra el borde superior de los autos del carril
                // Si la rana quedó completamente por encima de ese carril (Y menor), lo cuenta como pasado
                if (ranaY + ValoresConstantes.HitboxRana / 2 <= ObtenerY(i) - ValoresConstantes.HitboxAutoAlto / 2)
                {
                    pasados++;
                }
            }
            return pasados;
        }
    }
}
