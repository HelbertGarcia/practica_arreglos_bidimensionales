using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== EJERCICIO 1: PROMEDIO DE ESTUDIANTES Y ASIGNATURAS ===");
        EjecutarPromedioEstudiantes();

        Console.WriteLine("\n" + new string('-', 50) + "\n");

        Console.WriteLine("=== EJERCICIO 2: MATRIZ DINÁMICA, MÁXIMO Y MÍNIMO ===");
        EjecutarProcesamientoMatriz();

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }

    /// <summary>
    /// Ejercicio 1: Calificaciones de 4 estudiantes en 3 asignaturas.
    /// </summary>
    private static void EjecutarPromedioEstudiantes()
    {
        int totalEstudiantes = 4;
        int totalAsignaturas = 3;

        // Matriz de 4 filas (estudiantes) x 3 columnas (asignaturas)
        double[,] notas = new double[4, 3]
        {
            { 85.5, 90.0, 78.0 },
            { 92.0, 88.5, 95.0 },
            { 70.0, 65.0, 80.0 },
            { 100.0, 95.0, 98.0 }
        };

        // 1. Promedio de cada estudiante (por fila)
        Console.WriteLine("-- Promedio por Estudiante --");
        for (int i = 0; i < totalEstudiantes; i++)
        {
            double sumaEstudiante = 0;
            for (int j = 0; j < totalAsignaturas; j++)
            {
                sumaEstudiante += notas[i, j];
            }
            double promedioEstudiante = sumaEstudiante / totalAsignaturas;
            Console.WriteLine($"Estudiante {i + 1}: {promedioEstudiante:F2}");
        }

        // 2. Promedio de cada asignatura (por columna)
        Console.WriteLine("\n-- Promedio por Asignatura --");
        for (int j = 0; j < totalAsignaturas; j++)
        {
            double sumaAsignatura = 0;
            for (int i = 0; i < totalEstudiantes; i++)
            {
                sumaAsignatura += notas[i, j];
            }
            double promedioAsignatura = sumaAsignatura / totalEstudiantes;
            Console.WriteLine($"Asignatura {j + 1}: {promedioAsignatura:F2}");
        }
    }

    /// <summary>
    /// Ejercicio 2: Matriz personalizada, impresión tabular, máximo y mínimo con ubicaciones.
    /// </summary>
    private static void EjecutarProcesamientoMatriz()
    {
        // Solicitar filas y columnas
        Console.Write("Ingresa el número de filas: ");
        int filas = int.Parse(Console.ReadLine()!);

        Console.Write("Ingresa el número de columnas: ");
        int columnas = int.Parse(Console.ReadLine()!);

        int[,] matriz = new int[filas, columnas];

        // Llenado manual de la matriz por teclado
        Console.WriteLine("\n--- Ingreso de valores ---");
        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Console.Write($"Matriz[{i}, {j}]: ");
                matriz[i, j] = int.Parse(Console.ReadLine()!);
            }
        }

        // Mostrar la matriz organizada en forma tabular
        Console.WriteLine("\n--- Matriz Ingresada ---");
        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Console.Write($"{matriz[i, j]}\t");
            }
            Console.WriteLine();
        }

        // Variables para rastrear el valor mayor/menor y sus posiciones
        int maximo = matriz[0, 0];
        int filaMax = 0, colMax = 0;

        int minimo = matriz[0, 0];
        int filaMin = 0, colMin = 0;

        // Recorrido con ciclos anidados para encontrar max y min
        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                if (matriz[i, j] > maximo)
                {
                    maximo = matriz[i, j];
                    filaMax = i;
                    colMax = j;
                }

                if (matriz[i, j] < minimo)
                {
                    minimo = matriz[i, j];
                    filaMin = i;
                    colMin = j;
                }
            }
        }

        // Imprimir resultados
        Console.WriteLine("\n--- Resultados del Análisis ---");
        Console.WriteLine($"Valor Mayor: {maximo} | Posición: Fila [{filaMax}], Columna [{colMax}]");
        Console.WriteLine($"Valor Menor: {minimo} | Posición: Fila [{filaMin}], Columna [{colMin}]");
    }
}