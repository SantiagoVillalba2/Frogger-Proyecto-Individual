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
        public const int AnchoVentana = 957;
        public const int AltoHud = 0;
        public const int AltoMapa = 468;
        public const int AltoVentana = AltoHud + AltoMapa;

        public const int TamanoSalto = 48; // Cuántos píxeles avanza la rana en cada salto
    }
}
