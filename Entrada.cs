using System.Globalization;

namespace ClinicaTurnos;

/// <summary>Lectura y validación de datos ingresados por teclado.</summary>
public static class Entrada
{
    private static string Leer(string mensaje)
    {
        Console.Write(mensaje);
        string? linea = Console.ReadLine();
        if (linea == null) throw new EndOfStreamException("Se cerró la entrada de datos.");
        return linea.Trim();
    }

    public static string LeerCedula(string mensaje)
    {
        while (true)
        {
            string texto = Leer(mensaje);
            bool valida = texto.Length == 10;
            foreach (char c in texto)
                if (!char.IsDigit(c)) valida = false;

            if (valida) return texto;
            Console.WriteLine("  Entrada no válida: la cédula debe tener exactamente 10 dígitos.");
        }
    }

    public static string LeerNombre(string mensaje)
    {
        while (true)
        {
            string texto = Leer(mensaje);
            bool valido = texto.Length >= 3 && texto.Length <= 60;
            foreach (char c in texto)
                if (!char.IsLetter(c) && c != ' ') valido = false;

            if (valido) return texto;
            Console.WriteLine("  Entrada no válida: use solo letras y espacios (entre 3 y 60 caracteres).");
        }
    }

    public static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        while (true)
        {
            string texto = Leer(mensaje);
            // TryParse convierte texto -> int sin lanzar excepción si el formato es incorrecto
            if (int.TryParse(texto, out int valor) && valor >= minimo && valor <= maximo)
                return valor;
            Console.WriteLine($"  Entrada no válida: ingrese un número entero entre {minimo} y {maximo}.");
        }
    }

    public static decimal LeerValor(string mensaje)
    {
        while (true)
        {
            // Se acepta coma o punto como separador decimal, sin depender de la configuración regional
            string texto = Leer(mensaje).Replace(',', '.');
            if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor)
                && valor >= 0 && valor <= 1000)
                return valor;
            Console.WriteLine("  Entrada no válida: ingrese un valor entre 0 y 1000 (ejemplo: 25.50).");
        }
    }

    /// <summary>Lee un carácter S/N y lo convierte a bool.</summary>
    public static bool LeerSiNo(string mensaje)
    {
        while (true)
        {
            string texto = Leer(mensaje);
            if (texto.Length == 1)
            {
                char c = char.ToUpper(texto[0]);
                if (c == 'S') return true;
                if (c == 'N') return false;
            }
            Console.WriteLine("  Entrada no válida: responda S o N.");
        }
    }
}
