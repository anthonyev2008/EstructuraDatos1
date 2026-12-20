namespace ClinicaTurnos;

/// <summary>
/// Clase que encapsula la MATRIZ de disponibilidad de turnos (días x horarios).
/// Cada celda guarda un carácter: 'L' libre, 'O' ocupado, 'P' ocupado con atención prioritaria.
/// </summary>
public class AgendaSemanal
{
    public const int Dias = 5;
    public const int Horarios = 8;

    private static readonly string[] nombresDias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };

    private readonly char[,] celdas = new char[Dias, Horarios];

    public AgendaSemanal()
    {
        for (int d = 0; d < Dias; d++)
            for (int h = 0; h < Horarios; h++)
                celdas[d, h] = 'L';
    }

    public static string NombreDia(int dia) => nombresDias[dia];

    /// <summary>Convierte el índice de horario (entero) en texto: 0 -> "08:00".</summary>
    public static string NombreHora(int hora) => $"{8 + hora:00}:00";

    public bool EstaLibre(int dia, int hora)
    {
        ValidarIndices(dia, hora);
        return celdas[dia, hora] == 'L';
    }

    public char Estado(int dia, int hora)
    {
        ValidarIndices(dia, hora);
        return celdas[dia, hora];
    }

    public void Ocupar(int dia, int hora, bool prioritaria)
    {
        if (!EstaLibre(dia, hora))
            throw new InvalidOperationException("El turno seleccionado ya está ocupado.");
        celdas[dia, hora] = prioritaria ? 'P' : 'O';
    }

    /// <summary>Cantidad de turnos libres de un día (suma por fila).</summary>
    public int LibresPorDia(int dia)
    {
        int libres = 0;
        for (int h = 0; h < Horarios; h++)
            if (celdas[dia, h] == 'L') libres++;
        return libres;
    }

    /// <summary>Cantidad de turnos libres de un horario (suma por columna).</summary>
    public int LibresPorHorario(int hora)
    {
        int libres = 0;
        for (int d = 0; d < Dias; d++)
            if (celdas[d, hora] == 'L') libres++;
        return libres;
    }

    public int TotalLibres()
    {
        int total = 0;
        for (int d = 0; d < Dias; d++)
            total += LibresPorDia(d);
        return total;
    }

    public int TotalTurnos => Dias * Horarios;

    /// <summary>Porcentaje de ocupación. Usa conversión explícita (double) para no perder decimales.</summary>
    public double PorcentajeOcupacion()
    {
        int ocupados = TotalTurnos - TotalLibres();
        return (double)ocupados / TotalTurnos * 100;
    }

    /// <summary>Dibuja la matriz en consola con encabezados de días y horarios.</summary>
    public void Mostrar()
    {
        Console.Write("Horario   ");
        for (int d = 0; d < Dias; d++)
            Console.Write(NombreDia(d).PadRight(11));
        Console.WriteLine();

        for (int h = 0; h < Horarios; h++)
        {
            Console.Write(NombreHora(h).PadRight(10));
            for (int d = 0; d < Dias; d++)
                Console.Write(celdas[d, h].ToString().PadRight(11));
            Console.WriteLine();
        }
        Console.WriteLine("L = libre   O = ocupado   P = ocupado con atención prioritaria");
    }

    private static void ValidarIndices(int dia, int hora)
    {
        if (dia < 0 || dia >= Dias || hora < 0 || hora >= Horarios)
            throw new ArgumentOutOfRangeException(nameof(dia), "Día u horario fuera del intervalo permitido.");
    }
}
