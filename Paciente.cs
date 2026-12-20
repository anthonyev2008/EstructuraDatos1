namespace ClinicaTurnos;

/// <summary>
/// ESTRUCTURA (struct de solo lectura): representa lógicamente un solo valor, el turno
/// (día + horario). Ocupa 8 bytes (dos int), es inmutable y es un tipo de valor:
/// al asignarla se copia el contenido.
/// </summary>
public readonly struct Turno
{
    public int Dia { get; }       // entero: 0 = lunes ... 4 = viernes
    public int Hora { get; }      // entero: 0 = 08:00 ... 7 = 15:00

    public Turno(int dia, int hora)
    {
        Dia = dia;
        Hora = hora;
    }

    public override string ToString() => $"{AgendaSemanal.NombreDia(Dia)} {AgendaSemanal.NombreHora(Hora)}";
}

/// <summary>
/// REGISTRO (record): agrupa los datos de un paciente con su turno. Es un tipo de referencia
/// inmutable, con igualdad por valor y ToString generado por el compilador.
/// </summary>
public sealed record Paciente(
    string Cedula,          // texto (10 dígitos)
    string Nombres,         // texto
    int Edad,               // entero
    string Especialidad,    // texto
    Turno Turno,            // estructura (día y horario)
    decimal Valor,          // real: decimal, apropiado para valores monetarios
    bool Prioritaria)       // lógico
{
    /// <summary>Carácter que representa al turno en la matriz: 'P' prioritario, 'O' normal.</summary>
    public char Simbolo => Prioritaria ? 'P' : 'O';
}
