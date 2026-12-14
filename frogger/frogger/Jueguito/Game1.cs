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
                        vidas--;          // restamos una vida
                        muertes++;        // contamos la muerte para las estadísticas
                        rana.Reiniciar(); // devolvemos la rana al inicio

                        // sin vidas: termina la partida y se guarda
                        if (vidas <= 0)
                        {
                            estado = EstadoJuego.Menu;
                            GuardarPartida();
                            return;
                        }

                        break; // Salimos del bucle para no restar más de una vida en el mismo choque
                    }
                }

                // cuántos carriles quedaron detrás de la rana
                int pasados = mapa.ContarCarrilesPasados(rana.Posicion.Y);
                // verifica si la rana superó algún carril nuevo que todavía no había sumado puntos en este intento
                if (pasados > carrilesPasadosNivel)
                {
                    int nuevos = pasados - carrilesPasadosNivel; // calcula la diferencia entre los carriles superados ahora y los que ya estaban contabilizados
                    puntaje += nuevos * 100;                     // 100 puntos por carril
                    carrilesPasados += nuevos; // acumula los carriles cruzados al total histórico de la partida para las estadísticas
                    carrilesPasadosNivel = pasados; // actualiza el récord de carriles superados en este nivel para no volver a sumar los mismos
                }

                // si la rana pasó todos los carriles, reinicia su posición
                if (rana.Posicion.Y <= ValoresConstantes.YMeta)
                {
                    carrilesPasadosNivel = 0; // nuevo nivel, los carriles vuelven a sumar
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


        void ActualizarMenu()
        {
            MouseState mouseActual = Mouse.GetState();

            // detecta un clic izquierdo nuevo (apretado ahora y suelto en el frame anterior)
            bool clicIzquierdo = mouseActual.LeftButton == ButtonState.Pressed && mouse.LeftButton == ButtonState.Released;

            if (clicIzquierdo)
            {
                if (rectInicio.Contains(mouseActual.Position))
                {
                    string nombre = nombreJugador.Trim(); // quita los espacios en blanco al principio y al final del nombre ingresado

                    if (nombre == "")
                    {
                        mensajeError = "Escribi un nombre"; // no deja jugar sin nombre
                    }
                    else
                    {
                            // busca el jugador en la base de datos o lo crea si es nuevo, y guarda su ID
                            idJugador = guardado.GuardarJugador(nombre);

                            // Reinicia valores y arranca la partida
                            vidas = ValoresConstantes.VidasIniciales;
                            nivel = 1;
                            puntaje = 0;
                            saltos = 0;
                            muertes = 0;
                            carrilesPasados = 0;
                            carrilesPasadosNivel = 0;
                            segundosJugados = 0;
                            mensajeError = ""; // limpia cualquier mensaje de error previo en pantalla
                            rana.Reiniciar();
                            CrearCarriles();
                            partidaEnCurso = true; // marca que hay una partida activa para habilitar el guardado al terminar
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
            // fondo negro del menú ocupando toda la ventana
            _spriteBatch.Draw(texturaFondoMenu, new Rectangle(0, 0, ValoresConstantes.AnchoVentana, ValoresConstantes.AltoVentana), Color.White);

            // título "FROGGER"
            _spriteBatch.Draw(texturaTitulo, rectTitulo, Color.White);

            // caja para escribir el nombre
            _spriteBatch.Draw(texturaCajaTexto, rectCajaTexto, Color.White);
            _spriteBatch.DrawString(fuente, nombreJugador + "_", new Vector2(rectCajaTexto.X + 12, rectCajaTexto.Y + 9), Color.Black);

            _spriteBatch.Draw(botonInicio, rectInicio, Color.White);
            _spriteBatch.Draw(botonSalir, rectSalir, Color.White);

            // muestra los errores debajo de la caja del nombre
            _spriteBatch.DrawString(fuente, mensajeError, new Vector2(rectCajaTexto.X, 228), Color.Red);
            // mensaje blanco, centrado justo arriba de la caja del nombre
            if (jugadorEncontrado)
            {
                string mensaje = "Jugador encontrado";
                float x = rectCajaTexto.Center.X - fuente.MeasureString(mensaje).X / 2; // calcula la posición horizontal para que el texto quede centrado respecto a la caja de nombre
                _spriteBatch.DrawString(fuente, mensaje, new Vector2(x, rectCajaTexto.Y - 22), Color.White); // dibuja el mensaje en color blanco por encima de la caja de texto
            }
        }

        // guarda puntaje y estadísticas de la partida actual
        void GuardarPartida()
        {
            // Solo guarda si había una partida activa, evitando guardados duplicados
            if (partidaEnCurso)
            {
                partidaEnCurso = false; // marca la partida como finalizada para que no se vuelva a guardar
                guardado.GuardarPartida(idJugador, puntaje, saltos, (int)segundosJugados, muertes, carrilesPasados); // Envía el puntaje y las estadísticas de la partida a la base de datos
                CargarArbol();   // incluye al jugador si era nuevo
                BuscarJugador(); // Vuelve a buscar el nombre escrito para actualizar el aviso en el menú
            }
        }


        void EscribirNombre(object sender, TextInputEventArgs e)
        {
            // ignora cualquier tecla escrita si el juego no está en la pantalla del menú
            if (estado != EstadoJuego.Menu)
            {
                return;
            }
            // Si el usuario presionó la tecla de borrar
            if (e.Key == Keys.Back)
            {
                // verifica que haya al menos un carácter escrito para poder borrarlo
                if (nombreJugador.Length > 0)
                {
                    nombreJugador = nombreJugador.Substring(0, nombreJugador.Length - 1); // Elimina el último carácter de la cadena del nombre
                    mensajeError = ""; // Borra el mensaje de error si había alguno visible
                }
            }
            // revisa que no supere el largo máximo y que la fuente tenga dibujado ese carácter
            else if (nombreJugador.Length < ValoresConstantes.LargoMaximo && fuente.Characters.Contains(e.Character))
            {
                nombreJugador += e.Character;
                mensajeError = "";
            }

            BuscarJugador(); // busca cada vez que se escribe o borra
        }

        // arma el árbol con los jugadores de la base
        void CargarArbol()
        {
            arbol = new Arbolito(); // se arma de cero para no repetir jugadores

            // Trae la lista completa de jugadores desde la base de datos e inserta cada uno en el árbol
           foreach (Jugador jugador in guardado.CargarJugadores())
           {
                    arbol.Insertar(jugador);
           }
        }

        // Busca en el árbol binario el nombre ingresado sin espacios y guarda true si existe o false si no
        void BuscarJugador()
        {
            jugadorEncontrado = arbol.Buscar(nombreJugador.Trim()) != null;
        }
    }
}
