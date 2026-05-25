using DriverDispatcher.Core;
using DriverDispatcher.Core.Algorithms;
using DriverDispatcher.Core.Models;
using DriverDispatcher.Core.Models.DriverDispatcher.Core.Models;
using System;

var algorithms = new IDriverSearchAlgorithm[]
{
    new LinearScanSortAlgorithm(),
    new HeapAlgorithm(),
    new FixedBufferAlgorithm(),
    new PartialSortAlgorithm()
};

var manager = new DriverManager(algorithms);

// Пример добавления водителей (можно сгенерировать случайно или прочитать из файла)
for (int i = 0; i < 1000; i++)
{
    var rand = new Random(i);
    manager.AddOrUpdateDriver(i, rand.Next(0, 1000), rand.Next(0, 1000));
}

Console.WriteLine("Enter order coordinates (X Y):");
var input = Console.ReadLine()?.Split();
if (input?.Length == 2 && int.TryParse(input[0], out int ox) && int.TryParse(input[1], out int oy))
{
    var order = new Order { X = ox, Y = oy };
    var results = manager.FindNearestDriversAllAlgorithms(order, 5);
    foreach (var (algoName, drivers) in results)
    {
        Console.WriteLine($"\nAlgorithm: {algoName}");
        foreach (var d in drivers)
            Console.WriteLine($"  Driver {d.Id} at ({d.X},{d.Y})");
    }
}