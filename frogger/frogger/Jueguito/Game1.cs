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

            // Cargamos las 4 direcciones de la rana
            ranaParada = Content.Load<Texture2D>("Sprites/rana");
            ranaIzquierda = Content.Load<Texture2D>("Sprites/rana_izquierda");
            ranaDerecha = Content.Load<Texture2D>("Sprites/rana_derecha");
            ranaAbajo = Content.Load<Texture2D>("Sprites/rana_abajo");

            rana = new Rana(ranaParada, ranaIzquierda, ranaDerecha, ranaAbajo);
            vidas = ValoresConstantes.VidasIniciales;

            // cargamos las direcciones de los autos
            autoDerecha = Content.Load<Texture2D>("Sprites/auto_derecha");
            autoIzquierda = Content.Load<Texture2D>("Sprites/auto_izquierda");

            azar = new Random(); // creamos el azar para la separación de los autos
            carriles = new List<Carril>(); // creamos los carriles

            // lee los datos de cada carril (altura Y, dirección y velocidad) en el mapa y los crea
            for (int i = 0; i < mapa.CantidadCarriles; i++)
            {
                float y = mapa.ObtenerY(i);
                int direccion = mapa.ObtenerDireccion(i);
                float velocidad = mapa.ObtenerVelocidad(i);

                carriles.Add(new Carril(autoDerecha, autoIzquierda, y, direccion, velocidad, azar));
            }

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
                    }

                    break; // Salimos del bucle para no restar más de una vida en el mismo choque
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
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
