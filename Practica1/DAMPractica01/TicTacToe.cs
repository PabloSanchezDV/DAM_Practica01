namespace TicTacToe;
/// <summary>
/// Funcionalidad del juego
/// </summary>
public class TicTacToe
{
    private int turno ;
    public int[,] tablero; 
    
/// <summary>
/// Constructor que inicializa el tablero vacío y el turno a 0
/// </summary>
    public TicTacToe()
    {
        Reiniciar();
    }
/// <summary>
/// Realiza jugadas
/// </summary>
/// <param name="c">Columna de la jugada</param>
/// <param name="f">Fila de la jugada</param>
/// <returns>Número de turno o -1 si la jugada es invalida</returns>
    public int jugada(int c, int f)
    {
        if (tablero[c, f] == 0)
        {
            if (turno % 2 == 0)
            {
                tablero[c, f] = 1;
            }
            else
            {
                tablero[c, f] = 2;
            }

            turno += 1;
        }
        else
        {
            return -1;
        }

        return turno;
    }


    /// <summary>
    /// Determina que jugador ha ganado si es que algún jugador ha ganado
    /// </summary>
    /// <param name="lineaGanadora">Línea que dispara la condición de victoria</param>
    /// <returns>Devuelve el jugador ganador 1 o 2 y 0 si no hay ganador. Devuelve -1 cuando el tablero está completo.</returns>
    public int Ganador(out LineaGanadora lineaGanadora)
    {
        if (turno % 2 == 0)
        {
            if (PartidaFinalizada(2, out lineaGanadora))
            {
                return 1;
            }
            else
            {
                if (TableroCompleto())
                    return -1;
                else
                    return 0;
            }
        }
        else
        {
            if (PartidaFinalizada(1, out lineaGanadora))
            {
                return 2;
            }
            else
            {
                if (TableroCompleto())
                    return -1;
                else
                    return 0;
            }
        }
    }
    /// <summary>
    /// Nos devuelve si hay un ganador 
    /// </summary>
    /// <param name="jugador"> Recibe el jugador del cual ha sido el turno</param>
    /// <param name="lineaGanadora">Línea que dispara la condición de victoria</param>
    /// <returns>Devuelve Verdadero si hay un ganador</returns>
    private bool PartidaFinalizada(int jugador, out LineaGanadora lineaGanadora)
    {
        int col = 0;
        int fil = 0;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (tablero[i, j] == jugador)
                {
                    fil += 1;
                }
                if (tablero[j, i] == jugador)
                {
                    col += 1;
                }
            }

            if (fil == 3)
            {
                lineaGanadora = ObtenerFilaGanadora(i);
                return true;
            }
            if(col == 3)
            {
                lineaGanadora = ObtenerColumnaGanadora(i);
                return true;
            }
            col = 0;
            fil = 0;
        }

        if (tablero[0,0] == jugador && tablero[1,1] == jugador && tablero[2,2] == jugador)
        {
            lineaGanadora = LineaGanadora.DiagonalPrincipal;
            return true;
        }
        else if(tablero[0, 2] == jugador && tablero[2, 0] == jugador && tablero[1, 1] == jugador)
        {
            lineaGanadora = LineaGanadora.DiagonalSecundaria;
            return true;
        }

        lineaGanadora = LineaGanadora.Ninguna;
        return false;
    }


    /// <summary>
    /// Comprueba si el tablero está completo
    /// </summary>
    /// <returns>Devuelve verdadero cuando el tablero está completo, falso en caso contrario.</returns>
    private bool TableroCompleto()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (tablero[i, j] == 0)
                    return false;
            }
        }

        return true;
    }

/// <summary>
/// Reinicia el tablero
/// </summary>
    public void Reiniciar()
    {
        turno = 0;
        tablero = new int[3, 3]
        {
            { 0, 0, 0 },
            { 0, 0, 0 },
            { 0, 0, 0 }
        };
    }

    /// <summary>
    /// Devuelve la línea ganadora como enum LineaGanadora en base a la fila dada como int
    /// </summary>
    /// <param name="fila">Fila ganadora como int </param>
    /// <returns>Fila ganadora como enum LineaGanadora</returns>
    /// <exception cref="Exception">Se dispara en caso de que la fila no esté en el intervalo [0,2]</exception>
    private LineaGanadora ObtenerFilaGanadora(int fila)
    {
        switch (fila)
        {
            case 0:
                return LineaGanadora.PrimeraFila;
            case 1:
                return LineaGanadora.SegundaFila;
            case 2:
                return LineaGanadora.TerceraFila;
            default:
                throw new Exception("No se pudo obtener la línea ganadora");
        }
    }

    /// <summary>
    /// Devuelve la columna ganadora como enum LineaGanadora en base a la columna dada como int
    /// </summary>
    /// <param name="columna">Columna ganadora como int</param>
    /// <returns>Columna ganadora como enum LineaGanadora</returns>
    /// <exception cref="Exception">Se dispara en caso de que la columna no esté en el intervalo [0,2]</exception>
    private LineaGanadora ObtenerColumnaGanadora(int columna)
    {
        switch (columna)
        {
            case 0:
                return LineaGanadora.PrimeraColumna;
            case 1:
                return LineaGanadora.SegundaColumna;
            case 2:
                return LineaGanadora.TerceraColumna;
            default:
                throw new Exception("No se pudo obtener la línea ganadora");
        }
    }

    public enum LineaGanadora { PrimeraFila, SegundaFila, TerceraFila, PrimeraColumna, SegundaColumna, TerceraColumna, DiagonalPrincipal, DiagonalSecundaria, Ninguna }
}