using DriverDispatcher.Core.Algorithms;
using DriverDispatcher.Core.Models.DriverDispatcher.Core.Models;
using DriverDispatcher.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System;

public class FixedBufferAlgorithm : IDriverSearchAlgorithm
{
    public string Name => "FixedBuffer (k nearest)";

    public IReadOnlyList<Driver> FindNearestDrivers(Order order, IList<Driver> drivers, int count)
    {
        if (drivers == null || drivers.Count == 0 || count <= 0)
            return Array.Empty<Driver>();

        var buffer = new (long distSq, Driver driver)[count];
        for (int i = 0; i < buffer.Length; i++)
            buffer[i] = (long.MaxValue, null!);

        foreach (var driver in drivers)
        {
            long distSq = DistanceSq(order, driver);
            // Вставляем, если расстояние меньше максимального в буфере
            int maxIdx = FindMaxDistanceIndex(buffer);
            if (distSq < buffer[maxIdx].distSq)
            {
                buffer[maxIdx] = (distSq, driver);
            }
        }

        // Убираем неинициализированные элементы и сортируем по расстоянию
        var valid = buffer.Where(x => x.driver != null).ToArray();
        Array.Sort(valid, (a, b) => a.distSq.CompareTo(b.distSq));

        return valid.Take(count).Select(x => x.driver).ToList();
    }

    private static int FindMaxDistanceIndex((long distSq, Driver driver)[] buffer)
    {
        int maxIdx = 0;
        long maxDist = buffer[0].distSq;
        for (int i = 1; i < buffer.Length; i++)
        {
            if (buffer[i].distSq > maxDist)
            {
                maxDist = buffer[i].distSq;
                maxIdx = i;
            }
        }
        return maxIdx;
    }

    private static long DistanceSq(Order order, Driver driver)
    {
        long dx = order.X - driver.X;
        long dy = order.Y - driver.Y;
        return dx * dx + dy * dy;
    }
}