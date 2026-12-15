using frogger.Autos;
using frogger.BaseDeDatos;
using frogger.Usuario;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using frogger.BaseDeDatos;
using frogger.Arbol;
using frogger.Ordenamiento;

namespace frogger.Jueguito
{
    public enum EstadoJuego
    {
        Menu,
        Jugando
    }
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Mapa mapa;
        Rana rana;
        List<Carril> carriles;
        Random azar;

        // menu
        EstadoJuego estado;


        Texture2D texturaTitulo;
        Texture2D texturaFondoMenu;
        Rectangle rectTitulo;
        int anchoBoton;
        int altoBoton;
        int anchoTitulo;
        int altoTitulo;
        Texture2D botonInicio;
        Texture2D botonSalir;
        Rectangle rectInicio;
        Rectangle rectSalir;
        MouseState mouse;

        // para escribir nombre
        Texture2D texturaCajaTexto;
        Rectangle rectCajaTexto;

        // ingreso del nombre
        // Ingreso de nombre
        string nombreJugador = "";
        string mensajeError = "";

        // base de datos
        GuardadoDatos guardado = new GuardadoDatos(); // objeto que guarda en la base
        int idJugador;                  // id del usuario que está jugando

        // teclado
        KeyboardState teclasAnteriores; // teclas del cuadro anterior, para detectar un solo toque

        // Arbol 
        Arbolito arbol = new Arbolito();      // árbol con los jugadores
        bool jugadorEncontrado = false; // controla si se muestra el mensaje

        // Ordenamientos
        OrdenamientoSeleccion ordenamiento = new OrdenamientoSeleccion();
        List<string> mejores = new List<string>(); // 5 mejores partidas

        // datos de la partida actual
        bool partidaEnCurso;            // evita guardar dos veces la misma partida
        int puntaje;
        int saltos;
        int muertes;
        int carrilesPasados;            // total de la partida
        int carrilesPasadosNivel;       // los del cruce actual, para no sumar dos veces
        double segundosJugados;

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
            Window.TextInput += EscribirNombre;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // menu
            botonInicio = Content.Load<Texture2D>("Botones/boton_inicio");
            botonSalir = Content.Load<Texture2D>("Botones/boton_salida");
            texturaTitulo = Content.Load<Texture2D>("Botones/titulo_juego");
            texturaFondoMenu = Content.Load<Texture2D>("Botones/fondo_menu");

            anchoTitulo = 400;
            altoTitulo = 95;
            anchoBoton = 160;
            altoBoton = 50;
            int xTitulo = (ValoresConstantes.AnchoVentana - anchoTitulo) / 2;
            rectTitulo = new Rectangle(xTitulo, 25, anchoTitulo, altoTitulo);
            int xCentro = (ValoresConstantes.AnchoVentana - anchoBoton) / 2;

            rectInicio = new Rectangle(xCentro, 250, anchoBoton, altoBoton);
            rectSalir = new Rectangle(xCentro, 320, anchoBoton, altoBoton);

            // para escribir nombre
            texturaCajaTexto = Content.Load<Texture2D>("Botones/espacio_escribir");

            int anchoCaja = 260;
            int altoCaja = 40;
            int xCaja = (ValoresConstantes.AnchoVentana - anchoCaja) / 2;
            rectCajaTexto = new Rectangle(xCaja, 180, anchoCaja, altoCaja);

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

            CargarArbol(); // árbol inicial
            CargarMejores(); // las mejores partidas

        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState teclas = Keyboard.GetState();
            // true solo en el momento en que se aprieta Escape
            bool escape = teclas.IsKeyDown(Keys.Escape) && teclasAnteriores.IsKeyUp(Keys.Escape);
            teclasAnteriores = teclas; // se guardan para el próximo cuadro

            // Escape cierra el juego solo si estás en el menú
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || (escape && estado == EstadoJuego.Menu))
            {
                Exit();
            }

            if (estado == EstadoJuego.Menu)
            {
                ActualizarMenu();
            }
            else if (estado == EstadoJuego.Jugando)
            {
                // Escape durante la partida: vuelve al menú y guarda
                if (escape)
                {
                    estado = EstadoJuego.Menu;
                    GuardarPartida();
                    return;
                }

                // suma el tiempo que pasó desde el cuadro anterior
                segundosJugados += gameTime.ElapsedGameTime.TotalSeconds;

                // Saltar devuelve true solo si la rana se movió
                if (rana.Saltar(teclas))
                {
                    saltos++;
                }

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
                        vidas--;
                        muertes++;
                        rana.Reiniciar();

                        if (vidas <= 0)
                        {
                            estado = EstadoJuego.Menu;
                            GuardarPartida();
                            return;
                        }

                        break; // Salimos del bucle para no restar más de una vida en el mismo choque
                    }
                }

                int pasados = mapa.ContarCarrilesPasados(rana.Posicion.Y);
                // verifica si la rana superó algún carril nuevo que todavía no había sumado puntos en este intento
                if (pasados > carrilesPasadosNivel)
                {
                    int nuevos = pasados - carrilesPasadosNivel;
                    puntaje += nuevos * 100;
                    carrilesPasados += nuevos;
                    carrilesPasadosNivel = pasados;
                }

                // si la rana pasó todos los carriles, reinicia su posición
                if (rana.Posicion.Y <= ValoresConstantes.YMeta)
                {
                    carrilesPasadosNivel = 0;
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
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();
            if (estado == EstadoJuego.Menu)
            {
                DibujarMenu();
            }
            else if (estado == EstadoJuego.Jugando)
            {
                
                mapa.Dibujar(_spriteBatch);

                // dibuja los autos de cada carril
                foreach (Carril carril in carriles)
                {
                    carril.Dibujar(_spriteBatch);
                }

                rana.Dibujar(_spriteBatch);
                DibujarHud();
            }
            _spriteBatch.End();

            base.Draw(gameTime);
        }

        void DibujarHud()
        {
            // dibuja la franja negra en la parte superior
            _spriteBatch.Draw(pixel, new Rectangle(0, 0, ValoresConstantes.AnchoVentana, ValoresConstantes.AltoHud), Color.Black);

            _spriteBatch.DrawString(fuente, "puntaje: " + puntaje + "    Vidas: " + vidas + "     Nivel: " + nivel + "/" + ValoresConstantes.EtapaMaxima, new Vector2(15, 9), Color.White);
        }

        void CrearCarriles()
        {
            carriles = new List<Carril>();  // hace que la lista anterior pase a estar vacía para crear carriles nuevos
            // sube la velocidad un 50% más rápido
            float multiplicador = 1f + 0.5f * (nivel - 1);

            // recorre cada fila de la matriz de carriles
            for (int i = 0; i < mapa.CantidadCarriles; i++)
            {
                float y = mapa.ObtenerY(i);
                int direccion = mapa.ObtenerDireccion(i);
                float velocidad = mapa.ObtenerVelocidad(i) * multiplicador;

                carriles.Add(new Carril(autoDerecha, autoIzquierda, y, direccion, velocidad, azar));
            }
        }


        void ActualizarMenu()
        {
            MouseState mouseActual = Mouse.GetState();

            // detecta el click solo 1 vez
            bool clicIzquierdo = mouseActual.LeftButton == ButtonState.Pressed && mouse.LeftButton == ButtonState.Released;

            if (clicIzquierdo)
            {
                if (rectInicio.Contains(mouseActual.Position))
                {
                    string nombre = nombreJugador.Trim(); // uso trim para dejar el nombre en "limpio"

                    if (nombre == "")
                    {
                        mensajeError = "Escribi un nombre";
                    }
                    else
                    {
                            // crea el jugador si no existía
                            idJugador = guardado.GuardarJugador(nombre);

                            // reinicia valores y arranca la partida
                            vidas = ValoresConstantes.VidasIniciales;
                            nivel = 1;
                            puntaje = 0;
                            saltos = 0;
                            muertes = 0;
                            carrilesPasados = 0;
                            carrilesPasadosNivel = 0;
                            segundosJugados = 0;
                            mensajeError = "";
                            rana.Reiniciar();
                            CrearCarriles();
                            partidaEnCurso = true; // habilita el guardado
                            estado = EstadoJuego.Jugando;
                    }
                }
                else if (rectSalir.Contains(mouseActual.Position))
                {
                    Exit();
                }
            }

            mouse = mouseActual;
        }

        void DibujarMenu()
        {
            _spriteBatch.Draw(texturaFondoMenu, new Rectangle(0, 0, ValoresConstantes.AnchoVentana, ValoresConstantes.AltoVentana), Color.White);

            _spriteBatch.Draw(texturaTitulo, rectTitulo, Color.White);

            // caja para escribir el nombre
            _spriteBatch.Draw(texturaCajaTexto, rectCajaTexto, Color.White);
            _spriteBatch.DrawString(fuente, nombreJugador + "_", new Vector2(rectCajaTexto.X + 12, rectCajaTexto.Y + 9), Color.Black);

            _spriteBatch.Draw(botonInicio, rectInicio, Color.White);
            _spriteBatch.Draw(botonSalir, rectSalir, Color.White);

            // titulo abajo del boton salir
            string titulo = "Mejores partidas";
            float xTituloMejores = rectSalir.Center.X - fuente.MeasureString(titulo).X / 2;
            _spriteBatch.DrawString(fuente, titulo, new Vector2(xTituloMejores, rectSalir.Bottom + 12), Color.Yellow);

            //cada partida en un renglón, 18 píxeles más abajo que el anterior
            for(int i = 0; i < mejores.Count; i++)
            {
                float x = rectSalir.Center.X - fuente.MeasureString(mejores[i]).X / 2;
                _spriteBatch.DrawString(fuente, mejores[i], new Vector2(x, rectSalir.Bottom + 32 + i * 18), Color.White);
            }
            // muestra los errores debajo de la caja del nombre
            _spriteBatch.DrawString(fuente, mensajeError, new Vector2(rectCajaTexto.X, 228), Color.Red);
            // mensaje arriba de la caja blanca
            if (jugadorEncontrado)
            {
                string mensaje = "Jugador encontrado";
                float x = rectCajaTexto.Center.X - fuente.MeasureString(mensaje).X / 2; // texto centrado
                _spriteBatch.DrawString(fuente, mensaje, new Vector2(x, rectCajaTexto.Y - 22), Color.White); // dibuja un mensaje en color blanco por encima de la caja de texto
            }
        }

        // guarda puntaje y estadísticas de la partida actual
        void GuardarPartida()
        {
            // guarda cuando hay partida
            if (partidaEnCurso)
            {
                partidaEnCurso = false; // termina la partida, no se vuelve a guardar
                guardado.GuardarPartida(idJugador, puntaje, saltos, (int)segundosJugados, muertes, carrilesPasados); // Envía las cosas de la partida a la base de datos
                CargarArbol();   // incluye al jugador si era nuevo
                CargarMejores(); // 5 mejores
                BuscarJugador(); // actualiza el aviso de jugador encontrado

            }
        }

        void CargarMejores()
        {
            List<Partida> partidas = guardado.CargarPartidas();
            List<Jugador> jugadores = guardado.CargarJugadores();

            ordenamiento.Ordenar(partidas); // ordenamiento por selección

            mejores.Clear(); // borra la lista anterior

            for(int i = 0; i < partidas.Count && i < 5; i++)
            {
                string nombre = "";

                // busca el nombre del jugador de esa partida
                foreach(Jugador jugador in jugadores)
                {
                    if(jugador.id_j == partidas[i].id_jugador)
                    {
                        nombre = jugador.nombre;
                    }
                }

                mejores.Add((i + 1) + "." + nombre + " - " + partidas[i].puntaje);
            }
        }
        void EscribirNombre(object sender, TextInputEventArgs e)
        {
            // ignora cualquier tecla escrita si el juego no está en la pantalla del menú
            if (estado != EstadoJuego.Menu)
            {
                return;
            }
            
            if (e.Key == Keys.Back)
            {
                
                if (nombreJugador.Length > 0)
                {
                    nombreJugador = nombreJugador.Substring(0, nombreJugador.Length - 1); // uso substring para borrar el último caracter
                    mensajeError = "";
                }
            }
            // revisa que no supere el largo máximo y que la fuente tenga dibujado ese carácter
            else if (nombreJugador.Length < ValoresConstantes.LargoMaximo && fuente.Characters.Contains(e.Character))
            {
                nombreJugador += e.Character;
                mensajeError = "";
            }

            BuscarJugador(); // para indicar si el jugador existe
        }

        // arma el árbol con los jugadores de la base
        void CargarArbol()
        {
            arbol = new Arbolito(); // se arma de cero para no repetir jugadores

            // trae la lista de jugadores para insertarlo en el árbol
           foreach (Jugador jugador in guardado.CargarJugadores())
           {
                    arbol.Insertar(jugador);
           }
        }

        // busca si el nombre existe
        void BuscarJugador()
        {
            jugadorEncontrado = arbol.Buscar(nombreJugador.Trim()) != null;
        }
    }
}
