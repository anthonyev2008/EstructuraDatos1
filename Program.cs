using System.Text;
using ClinicaTurnos;

Console.OutputEncoding = Encoding.UTF8;
var clinica = new Clinica();
bool salir = false;

Console.WriteLine("=== CLÍNICA: GESTIÓN DE TURNOS DE PACIENTES ===");

try
{
    while (!salir)
    {
        MostrarMenu();
        int opcion = Entrada.LeerEntero("Seleccione una opción (1-5): ", 1, 5);
        Console.WriteLine();

        try
        {
            switch (opcion)
            {
                case 1: RegistrarTurno(clinica); break;
                case 2: VisualizarTurnos(clinica); break;
                case 3: ConsultarPorCriterio(clinica); break;
                case 4: MostrarReporte(clinica); break;
                case 5: salir = true; Console.WriteLine("Programa finalizado. ¡Hasta pronto!"); break;
            }
        }
        catch (InvalidOperationException ex)
        {
            // Errores de reglas del negocio: cédula repetida, turno ocupado, sin espacio
            Console.WriteLine($"  No se pudo completar la operación: {ex.Message}");
        }
    }
}
catch (EndOfStreamException)
{
    Console.WriteLine();
    Console.WriteLine("Entrada finalizada. Programa cerrado.");
}

// ---------------------------------------------------------------------------

static void MostrarMenu()
{
    Console.WriteLine();
    Console.WriteLine("------------- MENÚ -------------");
    Console.WriteLine("1. Registrar turno");
    Console.WriteLine("2. Visualizar turnos");
    Console.WriteLine("3. Consultar por criterio");
    Console.WriteLine("4. Reporte de disponibilidad");
    Console.WriteLine("5. Salir");
}

static void RegistrarTurno(Clinica clinica)
{
    Console.WriteLine("--- Registrar turno ---");
    if (clinica.Agenda.TotalLibres() == 0)
    {
        Console.WriteLine("  No quedan turnos libres en la semana.");
        return;
    }

    string cedula = Entrada.LeerCedula("Cédula (10 dígitos): ");
    if (clinica.ExisteCedula(cedula))
    {
        Console.WriteLine("  Ya existe un turno registrado con esa cédula.");
        return;
    }

    string nombres = Entrada.LeerNombre("Nombres: ");
    int edad = Entrada.LeerEntero("Edad (0-120): ", 0, 120);

    Console.WriteLine("Especialidades:");
    for (int i = 0; i < Clinica.Especialidades.Length; i++)
        Console.WriteLine($"  {i + 1}. {Clinica.Especialidades[i]}");
    int esp = Entrada.LeerEntero("Seleccione la especialidad: ", 1, Clinica.Especialidades.Length);

    Console.WriteLine();
    clinica.Agenda.Mostrar();
    Console.WriteLine();

    int dia, hora;
    while (true)
    {
        Console.WriteLine("Días: 1 Lunes, 2 Martes, 3 Miércoles, 4 Jueves, 5 Viernes");
        dia = Entrada.LeerEntero("Día del turno (1-5): ", 1, AgendaSemanal.Dias) - 1;
        Console.WriteLine("Horarios: 1=08:00 2=09:00 3=10:00 4=11:00 5=12:00 6=13:00 7=14:00 8=15:00");
        hora = Entrada.LeerEntero("Horario del turno (1-8): ", 1, AgendaSemanal.Horarios) - 1;

        if (clinica.Agenda.EstaLibre(dia, hora)) break;
        Console.WriteLine("  Ese turno ya está ocupado. Elija otro día u horario.");
    }

    decimal valor = Entrada.LeerValor("Valor de la consulta en USD (0-1000): ");
    bool prioritaria = Entrada.LeerSiNo("¿Atención prioritaria? (S/N): ");

    var turno = new Turno(dia, hora);
    var paciente = new Paciente(cedula, nombres, edad, Clinica.Especialidades[esp - 1],
                                turno, valor, prioritaria);
    clinica.Registrar(paciente);

    Console.WriteLine($"  Turno registrado: {nombres}, {turno}.");
}

static void VisualizarTurnos(Clinica clinica)
{
    Console.WriteLine("--- Turnos registrados ---");
    if (clinica.Cantidad == 0)
    {
        Console.WriteLine("  Todavía no hay turnos registrados.");
        return;
    }

    int[] todos = new int[clinica.Cantidad];
    for (int i = 0; i < todos.Length; i++) todos[i] = i;
    ImprimirTabla(clinica, todos);
}

static void ConsultarPorCriterio(Clinica clinica)
{
    Console.WriteLine("--- Consultar por criterio ---");
    Console.WriteLine("1. Cédula");
    Console.WriteLine("2. Especialidad");
    Console.WriteLine("3. Día");
    Console.WriteLine("4. Atención prioritaria");
    int criterio = Entrada.LeerEntero("Criterio (1-4): ", 1, 4);

    int[] resultado;
    switch (criterio)
    {
        case 1:
            string cedula = Entrada.LeerCedula("Cédula a buscar: ");
            int pos = clinica.BuscarPorCedula(cedula);
            resultado = pos >= 0 ? new[] { pos } : new int[0];
            break;
        case 2:
            for (int i = 0; i < Clinica.Especialidades.Length; i++)
                Console.WriteLine($"  {i + 1}. {Clinica.Especialidades[i]}");
            int esp = Entrada.LeerEntero("Seleccione la especialidad: ", 1, Clinica.Especialidades.Length);
            resultado = clinica.BuscarPorEspecialidad(Clinica.Especialidades[esp - 1]);
            break;
        case 3:
            Console.WriteLine("Días: 1 Lunes, 2 Martes, 3 Miércoles, 4 Jueves, 5 Viernes");
            int dia = Entrada.LeerEntero("Día (1-5): ", 1, AgendaSemanal.Dias) - 1;
            resultado = clinica.BuscarPorDia(dia);
            break;
        default:
            resultado = clinica.BuscarPrioritarios();
            break;
    }

    if (resultado.Length == 0)
        Console.WriteLine("  No se encontraron turnos con ese criterio.");
    else
        ImprimirTabla(clinica, resultado);
}

static void MostrarReporte(Clinica clinica)
{
    Console.WriteLine("--- Reporte de disponibilidad de turnos ---");
    clinica.Agenda.Mostrar();
    Console.WriteLine();

    Console.WriteLine("Turnos libres por día:");
    for (int d = 0; d < AgendaSemanal.Dias; d++)
        Console.WriteLine($"  {AgendaSemanal.NombreDia(d),-10}: {clinica.Agenda.LibresPorDia(d)} de {AgendaSemanal.Horarios}");

    Console.WriteLine("Turnos libres por horario:");
    for (int h = 0; h < AgendaSemanal.Horarios; h++)
        Console.WriteLine($"  {AgendaSemanal.NombreHora(h)}: {clinica.Agenda.LibresPorHorario(h)} de {AgendaSemanal.Dias}");

    Console.WriteLine();
    Console.WriteLine($"Turnos libres en la semana : {clinica.Agenda.TotalLibres()} de {clinica.Agenda.TotalTurnos}");
    Console.WriteLine($"Ocupación de la semana     : {clinica.Agenda.PorcentajeOcupacion():F1} %");
    Console.WriteLine($"Pacientes registrados      : {clinica.Cantidad}");
    Console.WriteLine($"Valor total estimado       : ${clinica.TotalValor():F2}");
    Console.WriteLine($"Valor promedio por consulta: ${clinica.PromedioValor():F2}");

    int[] porEsp = clinica.ContarPorEspecialidad();
    Console.WriteLine("Turnos por especialidad:");
    for (int e = 0; e < porEsp.Length; e++)
        Console.WriteLine($"  {Clinica.Especialidades[e],-18}: {porEsp[e]}");
}

static void ImprimirTabla(Clinica clinica, int[] posiciones)
{
    Console.WriteLine($"{"Cédula",-11}{"Nombres",-22}{"Edad",-6}{"Especialidad",-18}{"Turno",-18}{"Valor",-9}{"Prior."}");
    Console.WriteLine(new string('-', 92));
    foreach (int pos in posiciones)
    {
        Paciente p = clinica.Obtener(pos);
        string turno = p.Turno.ToString();
        string prior = p.Prioritaria ? "Sí" : "No";
        Console.WriteLine($"{p.Cedula,-11}{p.Nombres,-22}{p.Edad,-6}{p.Especialidad,-18}{turno,-18}{"$" + p.Valor.ToString("F2"),-9}{prior}");
    }
}
