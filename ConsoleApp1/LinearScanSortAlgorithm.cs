using DriverDispatcher.Core.Algorithms;
using DriverDispatcher.Core.Models.DriverDispatcher.Core.Models;
using DriverDispatcher.Core.Models;
using System.Collections.Generic;
using System;

public class LinearScanSortAlgorithm : IDriverSearchAlgorithm
{
    public string Name => "LinearScan + Sort";

    public IReadOnlyList<Driver> FindNearestDrivers(Order order, IList<Driver> drivers, int count)
    {
        if (drivers == null || drivers.Count == 0 || count <= 0)
            return Array.Empty<Driver>();

        return drivers
            .Select(d => new { Driver = d, DistanceSq = DistanceSq(order, d) })
            .OrderBy(x => x.DistanceSq)
            .Take(count)
            .Select(x => x.Driver)
            .ToList();
    }

    private static long DistanceSq(Order order, Driver driver)
    {
        long dx = order.X - driver.X;
        long dy = order.Y - driver.Y;
        return dx * dx + dy * dy;
    }
}