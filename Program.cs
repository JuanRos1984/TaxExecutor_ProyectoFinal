
using System;
using System.Collections.Generic;

public class TaskExecutor
{
    private readonly Queue<string> taskQueue = new Queue<string>();
    private const int MaxRetries = 3;

    public void AddTask(string task)
    {
        if (string.IsNullOrWhiteSpace(task))
        {
            Console.Error.WriteLine("[ERROR] Task is null or empty. Skipping enqueue.");
            return;
        }
        taskQueue.Enqueue(task);
    }

    public void ProcessTasks()
    {
        while (taskQueue.Count > 0)
        {
            string task = taskQueue.Dequeue();
            Console.WriteLine($"[INFO] Processing task: {task}");
            ExecuteWithRetry(task);
        }
    }

    private void ExecuteWithRetry(string task)
    {
        int attempt = 0;
        bool success = false;

        while (attempt < MaxRetries && !success)
        {
            attempt++;
            try
            {
                ExecuteTask(task);
                success = true;
                Console.WriteLine($"[SUCCESS] Task '{task}' completed on attempt {attempt}.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[ERROR] Task '{task}' failed on attempt {attempt}. Reason: {ex.Message}");
                if (attempt < MaxRetries)
                {
                    Console.WriteLine($"[INFO] Retrying task '{task}'...");
                }
                else
                {
                    Console.Error.WriteLine($"[FAILURE] Task '{task}' permanently failed after {MaxRetries} attempts.");
                }
            }
        }
    }

    private void ExecuteTask(string task)
    {
        // Simulación de validación y ejecución
        if (task.Contains("Fail"))
        {
            throw new Exception("Simulated task failure.");
        }
        Console.WriteLine($"[INFO] Task '{task}' executed successfully.");
    }
}

class Program
{
    static void Main()
    {
        TaskExecutor executor = new TaskExecutor();

        executor.AddTask("Task 1");
        executor.AddTask(null); // Se ignora con mensaje de error
        executor.AddTask("Fail Task"); // Fallará y reintentará
        executor.AddTask("Task 2");

        executor.ProcessTasks();
    }
}
/*
Análisis de rendimiento
        Antes: 
            Complejidad temporal O(n)
            Fallos interrumpen la aplicacion
            Sin reintentos

        Después: 
            Complejidad temporal O(n)
            Manejo de excepciones
            Reintentos
            Logging

        La complejidad no cambia pero el programa luego de los cambios es más robusto            


*/