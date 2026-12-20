namespace ClinicaTurnos;

/// <summary>
/// Clase que encapsula el VECTOR de registros (Paciente[]) y coordina la agenda (matriz).
/// Se usa un arreglo de tamaño fijo, sin colecciones dinámicas.
/// </summary>
public class Clinica
{
    public static readonly string[] Especialidades =
    {
        "Medicina General", "Pediatría", "Odontología", "Cardiología", "Ginecología"
    };

    private readonly Paciente[] pacientes = new Paciente[AgendaSemanal.Dias * AgendaSemanal.Horarios];
    private int cantidad;                       // posiciones ocupadas del vector
    private readonly AgendaSemanal agenda = new();

    public int Cantidad => cantidad;
    public AgendaSemanal Agenda => agenda;

    public Paciente Obtener(int posicion)
    {
        if (posicion < 0 || posicion >= cantidad)
            throw new IndexOutOfRangeException("Posición no válida en la lista de pacientes.");
        return pacientes[posicion];
    }

    public bool ExisteCedula(string cedula) => BuscarPorCedula(cedula) >= 0;

    /// <summary>Búsqueda lineal. Devuelve la posición o -1 si no existe.</summary>
    public int BuscarPorCedula(string cedula)
    {
        for (int i = 0; i < cantidad; i++)
            if (pacientes[i].Cedula == cedula) return i;
        return -1;
    }

    public void Registrar(Paciente p)
    {
        if (cantidad >= pacientes.Length)
            throw new InvalidOperationException("No hay espacio para más turnos.");
        if (ExisteCedula(p.Cedula))
            throw new InvalidOperationException("Ya existe un turno registrado con esa cédula.");

        agenda.Ocupar(p.Turno.Dia, p.Turno.Hora, p.Prioritaria);   // lanza excepción si el turno está ocupado
        pacientes[cantidad] = p;
        cantidad++;
    }

    /// <summary>Posiciones de los pacientes de una especialidad.</summary>
    public int[] BuscarPorEspecialidad(string especialidad)
    {
        int[] temp = new int[cantidad];
        int n = 0;
        for (int i = 0; i < cantidad; i++)
            if (pacientes[i].Especialidad == especialidad) temp[n++] = i;
        return Recortar(temp, n);
    }

    /// <summary>Posiciones de los pacientes con turno en un día.</summary>
    public int[] BuscarPorDia(int dia)
    {
        int[] temp = new int[cantidad];
        int n = 0;
        for (int i = 0; i < cantidad; i++)
            if (pacientes[i].Turno.Dia == dia) temp[n++] = i;
        return Recortar(temp, n);
    }

    /// <summary>Posiciones de los pacientes con atención prioritaria.</summary>
    public int[] BuscarPrioritarios()
    {
        int[] temp = new int[cantidad];
        int n = 0;
        for (int i = 0; i < cantidad; i++)
            if (pacientes[i].Prioritaria) temp[n++] = i;
        return Recortar(temp, n);
    }

    public decimal TotalValor()
    {
        decimal total = 0;
        for (int i = 0; i < cantidad; i++)
            total += pacientes[i].Valor;
        return total;
    }

    public decimal PromedioValor() => cantidad == 0 ? 0 : TotalValor() / cantidad;

    /// <summary>Cantidad de turnos por especialidad (vector paralelo a Especialidades).</summary>
    public int[] ContarPorEspecialidad()
    {
        int[] conteo = new int[Especialidades.Length];
        for (int i = 0; i < cantidad; i++)
            for (int e = 0; e < Especialidades.Length; e++)
                if (pacientes[i].Especialidad == Especialidades[e]) conteo[e]++;
        return conteo;
    }

    private static int[] Recortar(int[] origen, int n)
    {
        int[] resultado = new int[n];
        for (int i = 0; i < n; i++) resultado[i] = origen[i];
        return resultado;
    }
}
