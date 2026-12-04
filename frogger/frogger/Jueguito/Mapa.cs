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

        // Textura del mapa
        public Mapa(Texture2D textura)
        {
            this.textura = textura;
        }

        // Dibuja la imagen del mapa estirada para que ocupe toda la zona de juego
        public void Dibujar(SpriteBatch spriteBatch)
        {
            Rectangle destino = new Rectangle(0, ValoresConstantes.AltoHud, ValoresConstantes.AnchoVentana, ValoresConstantes.AltoMapa);
            spriteBatch.Draw(textura, destino, Color.White);
        }
    }
}
