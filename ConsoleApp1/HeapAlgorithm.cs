using DriverDispatcher.Core.Algorithms;
using DriverDispatcher.Core.Models.DriverDispatcher.Core.Models;
using DriverDispatcher.Core.Models;
using System.Collections.Generic;
using System;

public class HeapAlgorithm : IDriverSearchAlgorithm
{
    public string Name => "Max-Heap (size k)";

    public IReadOnlyList<Driver> FindNearestDrivers(Order order, IList<Driver> drivers, int count)
    {
        if (drivers == null || drivers.Count == 0 || count <= 0)
            return Array.Empty<Driver>();

        // Max-heap хранит элементы как (расстояние, водитель), головой является самый дальний из отобранных
        var heap = new PriorityQueue<Driver, long>(Comparer<long>.Create((a, b) => b.CompareTo(a))); // max-heap

        foreach (var driver in drivers)
        {
            long distSq = DistanceSq(order, driver);
            if (heap.Count < count)
            {
                heap.Enqueue(driver, distSq);
            }
            else if (distSq < heap.PeekPriority())
            {
                heap.Dequeue();
                heap.Enqueue(driver, distSq);
            }
        }

        var result = new List<Driver>(heap.Count);
        while (heap.Count > 0)
            result.Add(heap.Dequeue());

        result.Reverse(); // от ближайшего к дальнему
        return result;
    }

    private static long DistanceSq(Order order, Driver driver)
    {
        long dx = order.X - driver.X;
        long dy = order.Y - driver.Y;
        return dx * dx + dy * dy;
    }
}