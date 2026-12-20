# Clínica – Gestión de turnos de pacientes

Aplicación de consola en **C#** para registrar y consultar los turnos de pacientes de una clínica.
Corresponde a la **Guía de Prácticas #01** de *Estructura de Datos* (UEA-L-UFB-032), Unidad I: Tipos de datos,
Sistema B: *Turnos de pacientes de una clínica*.

**Integrantes:** Anthony Espín Vintimilla · Jhair Riofrío Ríos

**Carrera:** Tecnologías de la Información · Universidad Estatal Amazónica · Periodo 2026 – 2027

## Requisitos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) o superior.
  Si usa una versión más nueva, cambie `<TargetFramework>net8.0</TargetFramework>` en `ClinicaTurnos.csproj`
  por la versión instalada (por ejemplo `net9.0`).
- Una terminal (Windows, Linux o macOS). No requiere paquetes externos.

## Cómo ejecutar el programa

```bash
git clone https://github.com/anthonyev2008/EstructuraDatos1.git
cd EstructuraDatos1
dotnet run
```

También puede abrir `ClinicaTurnos.csproj` en Visual Studio o Visual Studio Code y presionar *Ejecutar*.

## Menú del programa

| Opción | Función |
|---|---|
| 1. Registrar turno | Pide cédula, nombres, edad, especialidad, día, horario, valor de la consulta y si es prioritaria. |
| 2. Visualizar turnos | Muestra en una tabla todos los turnos registrados. |
| 3. Consultar por criterio | Busca por cédula, especialidad, día o atención prioritaria. |
| 4. Reporte de disponibilidad | Matriz día × horario (L libre, O ocupado, P prioritario), turnos libres por día y por horario, ocupación y totales. |
| 5. Salir | Cierra el programa. |

## Datos del problema y tipo asignado

| Dato | Tipo en C# | Justificación |
|---|---|---|
| Cédula | `string` | Es un identificador; no se opera aritméticamente y puede iniciar con 0. |
| Nombres | `string` | Texto de longitud variable. |
| Edad | `int` | Número entero sin decimales. |
| Especialidad | `string` | Se elige de un vector de especialidades. |
| Día y horario del turno | `int` (dentro del `struct Turno`) | Índices de la matriz de disponibilidad. |
| Valor de la consulta | `decimal` | Valor monetario; evita errores de redondeo de `float`/`double`. |
| Atención prioritaria | `bool` | Solo tiene dos estados. |
| Estado de cada celda de la matriz | `char` | `'L'`, `'O'` o `'P'`. |

## Estructuras de datos utilizadas

- **Vector:** `Paciente[]` en la clase `Clinica` (capacidad fija de 40) y `int[]`/`string[]` para consultas, conteos y catálogos.
- **Matriz:** `char[,]` en la clase `AgendaSemanal` (5 días × 8 horarios) para la disponibilidad de turnos.
- **Estructura:** `readonly struct Turno` (día y horario).
- **Registro:** `record Paciente` (datos del paciente y su turno).
- **Programación orientada a objetos:** clases `Clinica` y `AgendaSemanal` con atributos privados encapsulados; clase estática `Entrada` para validar datos.

No se usan colecciones dinámicas (`List`, `Dictionary`, etc.).

## Conversiones de tipos

- `(double)ocupados / total * 100` — conversión explícita para calcular el porcentaje de ocupación sin perder decimales.
- `int.TryParse` y `decimal.TryParse` — texto a número (acepta coma o punto decimal).
- `char.ToUpper` y comparación de `char` — respuesta S/N a valor lógico `bool`.

## Validaciones y control de errores

- Menú, edad, día, horario y especialidad: solo números dentro del intervalo permitido.
- Cédula: exactamente 10 dígitos y sin repetirse.
- Nombres: solo letras y espacios (3 a 60 caracteres).
- Valor: número entre 0 y 1000.
- Turno ocupado: se rechaza y se pide otro.
- Excepciones controladas con `try-catch` (`InvalidOperationException`, `EndOfStreamException`).

## Estructura del repositorio

```
ClinicaTurnos.csproj
Program.cs        # menú y opciones
Paciente.cs       # struct Turno y record Paciente
Clinica.cs        # vector de pacientes, búsquedas y totales
AgendaSemanal.cs  # matriz de disponibilidad y reportes
Entrada.cs        # lectura y validación de datos
```

## Uso de inteligencia artificial

[Declare aquí el uso de IA: qué agente se empleó, para qué, instrucciones principales y cómo se verificó el resultado.
Ver la sección correspondiente del informe.]
