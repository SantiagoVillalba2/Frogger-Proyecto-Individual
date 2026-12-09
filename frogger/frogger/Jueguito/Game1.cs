using frogger.Autos;
using frogger.Usuario;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace frogger.Jueguito
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Mapa mapa;
        Rana rana;
        List<Carril> carriles;
        Random azar;


        // textura mapa
        Texture2D texturaMapa;

        // vidas
        int vidas;

        //nivel
        int nivel;

        // para mostrar las vidas
        SpriteFont fuente;
        Texture2D pixel;

        // texturas de rana
        Texture2D ranaParada;
        Texture2D ranaIzquierda;
        Texture2D ranaDerecha;
        Texture2D ranaAbajo;

        // texturas de los autos
        Texture2D autoDerecha;
        Texture2D autoIzquierda;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = ValoresConstantes.AnchoVentana;
            _graphics.PreferredBackBufferHeight = ValoresConstantes.AltoVentana;
            _graphics.ApplyChanges();
            Window.Title = "Frogger";

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // Cargamos el mapa
            texturaMapa = Content.Load<Texture2D>("Sprites/mapa");
            mapa = new Mapa(texturaMapa);

            // fuente
            fuente = Content.Load<SpriteFont>("fuente/fuente");

            // Cargamos las 4 direcciones de la rana
            ranaParada = Content.Load<Texture2D>("Sprites/rana");
            ranaIzquierda = Content.Load<Texture2D>("Sprites/rana_izquierda");
            ranaDerecha = Content.Load<Texture2D>("Sprites/rana_derecha");
            ranaAbajo = Content.Load<Texture2D>("Sprites/rana_abajo");

            rana = new Rana(ranaParada, ranaIzquierda, ranaDerecha, ranaAbajo);
            vidas = ValoresConstantes.VidasIniciales;
            nivel = 1;

            // cargamos las direcciones de los autos
            autoDerecha = Content.Load<Texture2D>("Sprites/auto_derecha");
            autoIzquierda = Content.Load<Texture2D>("Sprites/auto_izquierda");

            azar = new Random(); // creamos el azar para la separación de los autos
            CrearCarriles();

            // Crea un píxel blanco en memoria para poder dibujar rectángulos de colores
            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new Color[] { Color.White });

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            KeyboardState teclas = Keyboard.GetState();
            // Mueve la rana cuando apretás flechas o WASD
            rana.Saltar(teclas);

            // calcula la cantidad de segundos que pasaron desde el cuadro anterior y actualiza cada carril
            float tiempo = (float)gameTime.ElapsedGameTime.TotalSeconds;
            foreach (Carril carril in carriles)
            {
                carril.Actualizar(tiempo);
            }

            // agarramos la hitbox de la rana
            Rectangle hitboxRana = rana.ObtenerHitbox();

            // revisamos si chocó con un auto de algún carril
            foreach (Carril carril in carriles)
            {
                if (carril.HayChoque(hitboxRana))
                {
                    vidas--;          // restamos una vida
                    rana.Reiniciar(); // devolvemos la rana al inicio

                    // por ahora, si se queda sin vidas se reinicia el contador
                    if (vidas <= 0)
                    {
                        vidas = ValoresConstantes.VidasIniciales;
                        nivel = 1; // vuelve al nivel 1
                        CrearCarriles(); // vuelve los autos a la velocidad del nivel 1
                    }

                    break; // Salimos del bucle para no restar más de una vida en el mismo choque
                }
            }

            // si la rana pasó todos los carriles, reinicia su posición
            if (rana.Posicion.Y <= ValoresConstantes.YMeta)
            {
                rana.Reiniciar();
                if (nivel < ValoresConstantes.EtapaMaxima)
                {
                    nivel++;
                    CrearCarriles(); // Crea los autos de nuevo, más rápidos
                }
                else
                {
                    // completó los 3 niveles pero por ahora empieza de vuelta desde el nivel 1
                    nivel = 1;
                    CrearCarriles();
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();
            mapa.Dibujar(_spriteBatch);

            // dibuja los autos de cada carril
            foreach (Carril carril in carriles)
            {
                carril.Dibujar(_spriteBatch);
            }

            rana.Dibujar(_spriteBatch);
            DibujarHud();
            _spriteBatch.End();

            base.Draw(gameTime);
        }

        void DibujarHud()
        {
            // Dibuja la franja negra en la parte superior
            _spriteBatch.Draw(pixel, new Rectangle(0, 0, ValoresConstantes.AnchoVentana, ValoresConstantes.AltoHud), Color.Black);

            // escribe las vidas y los niveles
            _spriteBatch.DrawString(fuente, "Vidas: " + vidas + "     Nivel: " + nivel + "/" + ValoresConstantes.EtapaMaxima, new Vector2(15, 9), Color.White);
        }

        void CrearCarriles()
        {
            carriles = new List<Carril>();  // hace que la lista anterior pase a estar vacía para crear carriles nuevos
            // Calcula el aumento de velocidad según el nivel:
            // Nivel 1: 1 + 0.5 * 0 = 1.0 (velocidad normal)
            // Nivel 2: 1 + 0.5 * 1 = 1.5 (50% más rápido)
            // Nivel 3: 1 + 0.5 * 2 = 2.0 (100% más rápido)
            float multiplicador = 1f + 0.5f * (nivel - 1);

            // recorre cada fila de la matriz de carriles
            for (int i = 0; i < mapa.CantidadCarriles; i++)
            {
                float y = mapa.ObtenerY(i); // lee la altura del carril
                int direccion = mapa.ObtenerDireccion(i); // lee si va a la derecha o a la izquierda
                float velocidad = mapa.ObtenerVelocidad(i) * multiplicador; // multiplica la velocidad base por el nivel.

                // crea el carril con esos datos y lo guarda en la lista.
                carriles.Add(new Carril(autoDerecha, autoIzquierda, y, direccion, velocidad, azar));
            }
        }
    }
}
