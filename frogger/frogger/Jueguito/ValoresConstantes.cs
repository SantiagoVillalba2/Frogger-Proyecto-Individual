using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frogger.Jueguito
{
    // Todos los números fijos del juego en un solo lugar.
    internal class ValoresConstantes
    {
        // mapa
        public const int AnchoVentana = 957;
        public const int AltoHud = 40; // franja negra para el puntaje y vidas
        public const int AltoMapa = 468;
        public const int AltoVentana = AltoHud + AltoMapa;

        // rana
        public const int HitboxRana = 28;
        public const int TamanoSalto = 48; // Cuántos píxeles avanza la rana en cada salto
        public const int YMeta = AltoHud + 20; // Si la rana llega a esta altura, ganó

        //autos
        public const int HitboxAutoAncho = 80;
        public const int HitboxAutoAlto = 30;
        public const int EtapaMaxima = 3; // niveles del juego

        //Largo nombre
        public const int LargoMaximo = 14;

        
        

        // cantidad de vidas
        public const int VidasIniciales = 3;
    }
}
