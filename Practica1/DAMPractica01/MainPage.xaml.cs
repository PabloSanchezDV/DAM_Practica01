
namespace DAMPractica01
{
    using TicTacToe;
    public partial class MainPage : ContentPage
    {
        TicTacToe ticTacToe;
        Button[,] botones;
        /// <summary>
        /// Determina si la partida la inician las X (true) o las O (false)
        /// </summary>
        bool turnoInvertido;

        /// <summary>
        /// Color del contorno de las casillas al mostrar la línea ganadora
        /// </summary>
        Color lineaGanadoraColor = Color.FromArgb("#fea711");
        /// <summary>
        /// Color por defecto del contorno de las casillas
        /// </summary>
        Color lineaColorDefault = Color.FromArgb("#e6e6fa");

        int tiempoDeMuestaLineaGanadora = 1000; //ms

        public MainPage()
        {
            InitializeComponent();
            InicializarJuego();
        }

        void InicializarJuego()
        {
            ticTacToe = new TicTacToe();
            botones = new Button[3, 3];
            turnoInvertido = false;
        }
        
        /// <summary>
        /// En base al botón pulsado, actualiza la jugada y el tablero en consecuencia
        /// </summary>
        /// <remarks>
        /// Permite actualizar casillas, mostrar la línea ganadora y reiniciar el tablero de manera automática
        /// </remarks>
        /// <param name="sender">Objeto que dispara el evento</param>
        /// <param name="e">Argumentos asociados al evento</param>
        public async void CasillaPulsada(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            var param = button.CommandParameter;

            Casilla casilla = DividirCasilla(param.ToString());

            int turno = ticTacToe.jugada(casilla.columna, casilla.fila);
            
            if (turno == -1)
                return;

            ActualizarMarcadorCasilla(casilla, turno, button);

            int ganador = ticTacToe.Ganador(out TicTacToe.LineaGanadora lineaGanadora);

            if (ganador == -1)
            {
                Reiniciar(turno);
            }
            else if (ganador > 0)
            {
                await MostrarGanador(ganador, lineaGanadora);
                Reiniciar(ganador);
            }
        }

        /// <summary>
        /// Cambia el marcador (imagen) asociado a la casilla dada según el turno
        /// </summary>
        /// <remarks>
        /// Añade el botón a la lista de botones para su posterior reinicio
        /// </remarks>
        /// <param name="casilla">Casilla a cambiar</param>
        /// <param name="turno">Turno del jugador activo</param>
        /// <param name="button">Botón pulsado asociado a la casilla</param>
        private void ActualizarMarcadorCasilla(Casilla casilla, int turno, Button button)
        {
            if (turnoInvertido)
                turno++;

            if (turno % 2 == 0)
            {
                button.ImageSource = "img_x.png";
                ActualizarMarcadorTurno("O");
            }
            else
            {
                button.ImageSource = "img_o.png";
                ActualizarMarcadorTurno("X");
            }

            botones[casilla.fila, casilla.columna] = button;
        }

        /// <summary>
        /// Actualiza el Label de turno
        /// </summary>
        /// <param name="textoTurno">Texto a mostrar</param>
        private void ActualizarMarcadorTurno(string textoTurno)
        {
            TurnoLabel.Text = textoTurno;
        }

        /// <summary>
        /// Cambia el color del contorno de las casillas de la línea ganadora de forma asíncrona. 
        /// En función del turno, actualiza el contador de victorias
        /// </summary>
        /// <param name="ganador">Jugador ganador</param>
        /// <param name="lineaGanadora">Línea donde se ha hecho el tres en raya</param>
        /// <returns>Un valor booleano necesario para disparar el await</returns>
        private async Task<bool> MostrarGanador(int ganador, TicTacToe.LineaGanadora lineaGanadora)
        {
            if (turnoInvertido)
                ganador++;

            await MostrarLineaGanadora(lineaGanadora);

            if (ganador % 2 == 0)
                VictoriasOLabel.Text = (Convert.ToInt32(VictoriasOLabel.Text) + 1).ToString();
            else
                VictoriasXLabel.Text = (Convert.ToInt32(VictoriasXLabel.Text) + 1).ToString();

            return true;
        }

        /// <summary>
        /// Cambia el color del contorno de las casillas de la línea ganadora durante el tiempo establecido
        /// antes de devolverlo a su color original
        /// </summary>
        /// <param name="lineaGanadora">Línea a mostrar</param>
        /// <returns>Un valor booleano necesario para disparar el await</returns>
        private async Task<bool> MostrarLineaGanadora(TicTacToe.LineaGanadora lineaGanadora)
        {
            CambiarCasillas(lineaGanadora, lineaGanadoraColor);
            await Task.Delay(tiempoDeMuestaLineaGanadora);
            CambiarCasillas(lineaGanadora, lineaColorDefault);
            return true;
        }

        /// <summary>
        /// Cambiar el color del contorno de las casillas de la línea ganadora según el color dado
        /// </summary>
        /// <param name="lineaGanadora">Línea ganadora</param>
        /// <param name="color">Color al que cambiar el contorno</param>
        private void CambiarCasillas(TicTacToe.LineaGanadora lineaGanadora, Color color)
        {
            switch (lineaGanadora)
            {
                case TicTacToe.LineaGanadora.PrimeraFila:
                    CambiarCasillasFila(0, color);
                    break;
                case TicTacToe.LineaGanadora.SegundaFila:
                    CambiarCasillasFila(1, color);
                    break;
                case TicTacToe.LineaGanadora.TerceraFila:
                    CambiarCasillasFila(2, color);
                    break;
                case TicTacToe.LineaGanadora.PrimeraColumna:
                    CambiarCasillasColumna(0, color);
                    break;
                case TicTacToe.LineaGanadora.SegundaColumna:
                    CambiarCasillasColumna(1, color);
                    break;
                case TicTacToe.LineaGanadora.TerceraColumna:
                    CambiarCasillasColumna(2, color);
                    break;
                case TicTacToe.LineaGanadora.DiagonalPrincipal:
                    CambiarCasillasDiagonalPrincipal(color);
                    break;
                case TicTacToe.LineaGanadora.DiagonalSecundaria:
                    CambiarCasillasDiagonalSecundaria(color);
                    break;
            }
        }

        /// <summary>
        /// Cambia el color del contorno de las casillas de la fila dada por el color dado
        /// </summary>
        /// <param name="fila">Fila a cambiar</param>
        /// <param name="color">Color al que cambiar el contorno</param>
        private void CambiarCasillasFila(int fila, Color color)
        {
            for(int i = 0; i < 3; i++)
            {
                CambiarCasilla(i, fila, color);
            }
        }

        /// <summary>
        /// Cambia el color del contorno de las casillas de la columna dada por el color dado
        /// </summary>
        /// <param name="columna">Columna a cambiar</param>
        /// <param name="color">Color al que cambiar el contorno</param>
        private void CambiarCasillasColumna(int columna, Color color)
        {
            for (int i = 0; i < 3; i++)
            {
                CambiarCasilla(columna, i, color);
            }
        }

        /// <summary>
        ///  Cambia el color del contorno de las casillas de la diagonal principal por el color dado
        /// </summary>
        /// <param name="color">Color al que cambiar el contorno</param>
        private void CambiarCasillasDiagonalPrincipal(Color color)
        {
            for (int i = 0; i < 3; i++)
            {
                CambiarCasilla(i, i, color);
            }
        }

        /// <summary>
        ///  Cambia el color del contorno de las casillas de la diagonal secundaria por el color dado
        /// </summary>
        /// <param name="color">Color al que cambiar el contorno</param>
        private void CambiarCasillasDiagonalSecundaria(Color color)
        {
            for (int i = 0; i < 3; i++)
            {
                CambiarCasilla(i, 2 - i, color);
            }
        }

        /// <summary>
        /// Cambia el color del contorno de una casilla por el color dado
        /// </summary>
        /// <param name="columna">Columna de la casilla a cambiar</param>
        /// <param name="fila">Fila de la casilla a cambiar</param>
        /// <param name="color">Color al que cambiar el contorno</param>
        private void CambiarCasilla(int columna, int fila, Color color)
        {
            botones[columna, fila].BorderColor = color;
        }

        /// <summary>
        /// Reinicia el tablero a su estado inicial. Tiene en cuenta el turno
        /// del último jugador para que empiece el contrario.
        /// </summary>
        /// <param name="ganador"></param>
        private void Reiniciar(int ganador)
        {
            ticTacToe.Reiniciar();

            for(int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (botones[i,j] != null)
                        botones[i, j].ImageSource = "";
                }
            }

            if (turnoInvertido)
                ganador++;

            if (ganador % 2 == 0)
                turnoInvertido = true;
            else
                turnoInvertido = false;
        }

        /// <summary>
        /// Divide la posición de la casilla dada en formato columna,fila en un objeto de tipo Casilla
        /// </summary>
        /// <param name="casillaString">Posición de la casilla en formato columna,fila</param>
        /// <returns>Una instancia del objeto Casilla con los valores de Fila y Columna del string dado</returns>
        private Casilla DividirCasilla(string casillaString)
        {
            string[] str = casillaString.Split(",");
            return new Casilla(Convert.ToInt32(str[0]), Convert.ToInt32(str[1]));
        }

        /// <summary>
        /// Clase que almacena las variables de posición de una casilla
        /// </summary>
        private class Casilla
        {
            public int columna;
            public int fila;

            public Casilla(int columna, int fila)
            {
                this.columna = columna;
                this.fila = fila;
            }
        }
    }
}
