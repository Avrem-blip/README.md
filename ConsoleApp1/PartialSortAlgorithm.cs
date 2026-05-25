using DriverDispatcher.Core.Algorithms;
using DriverDispatcher.Core.Models.DriverDispatcher.Core.Models;
using DriverDispatcher.Core.Models;
using System.Collections.Generic;
using System;

public class PartialSortAlgorithm : IDriverSearchAlgorithm
{
    public string Name => "Partial Sort (List.Sort)";

    public IReadOnlyList<Driver> FindNearestDrivers(Order order, IList<Driver> drivers, int count)
    {
        if (drivers == null || drivers.Count == 0 || count <= 0)
            return Array.Empty<Driver>();

        var list = drivers.Select(d => new { d, dist = DistanceSq(order, d) }).ToList();
        list.Sort((a, b) => a.dist.CompareTo(b.dist));
        return list.Take(count).Select(x => x.d).ToList();
    }

    private static long DistanceSq(Order order, Driver driver)
    {
        long dx = order.X - driver.X;
        long dy = order.Y - driver.Y;
        return dx * dx + dy * dy;
    }
}