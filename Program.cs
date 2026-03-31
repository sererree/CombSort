using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace CombSortProject
{
    class Program
    {
        // Константа для алгоритма Comb Sort (фактор уменьшения)
        private const double ShrinkFactor = 1.3;

        static void Main(string[] args)
        {
            
            string folderPath = "TestData";
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            Console.WriteLine("Генерация входных данных...");
            GenerateTestData(folderPath, 75, 100, 10000); 

           
            var results = new List<(int Size, long Iterations, double TimeMs)>();

           
            string[] files = Directory.GetFiles(folderPath, "*.txt");

            foreach (var file in files)
            {
                int[] array = File.ReadAllLines(file).Select(int.Parse).ToArray();
                int size = array.Length;

                
                (long iterations, double timeMs) = PerformCombSort(array);

                results.Add((size, iterations, timeMs));
                Console.WriteLine($"Размер: {size,5} | Итераций: {iterations,8} | Время: {timeMs:F4} ms");
            }

           
            SaveResultsToCsv("results.csv", results);
            Console.WriteLine("\nРабота завершена. Данные для графиков сохранены в results.csv");
        }

        
        /// Реализация алгоритма Comb Sort 
                    
        static (long iterations, double timeMs) PerformCombSort(int[] array)
        {
            long iterationCount = 0; 
            int gap = array.Length;
            bool sorted = false;

            Stopwatch sw = Stopwatch.StartNew(); 

            while (!sorted || gap != 1)
            {
                gap = (int)(gap / ShrinkFactor);
                if (gap < 1) gap = 1;

                sorted = true;

                for (int i = 0; i + gap < array.Length; i++)
                {
                    iterationCount++; // Считаем каждую итерацию внутреннего цикла
                    if (array[i] > array[i + gap])
                    {
                        // Обмен элементов
                        int temp = array[i];
                        array[i] = array[i + gap];
                        array[i + gap] = temp;
                        sorted = false;
                    }
                }
            }

            sw.Stop();
            return (iterationCount, sw.Elapsed.TotalMilliseconds);
        }

        
       
                  
        static void GenerateTestData(string folder, int count, int minSize, int maxSize)
        {
            Random rnd = new Random();
            for (int i = 0; i < count; i++)
            {
                int size = rnd.Next(minSize, maxSize + 1);
                int[] data = Enumerable.Range(0, size).Select(_ => rnd.Next(-10000, 10000)).ToArray();
                File.WriteAllLines(Path.Combine(folder, $"test_{i}.txt"), data.Select(x => x.ToString()));
            }
        }

        static void SaveResultsToCsv(string path, List<(int Size, long Iterations, double TimeMs)> results)
        {
            using (var writer = new StreamWriter(path))
            {
                writer.WriteLine("Size;Iterations;TimeMs");
                foreach (var res in results.OrderBy(r => r.Size))
                {
                    writer.WriteLine($"{res.Size};{res.Iterations};{res.TimeMs}");
                }
            }
        }
    }
}
