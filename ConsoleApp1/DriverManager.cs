using DriverDispatcher.Core.Algorithms;
using DriverDispatcher.Core.Models;
using DriverDispatcher.Core.Models.DriverDispatcher.Core.Models;
using System.Collections.Generic;
using System;

namespace DriverDispatcher.Core;

public class DriverManager
{
    private readonly List<Driver> _drivers = new();
    private readonly List<IDriverSearchAlgorithm> _algorithms;

    public IReadOnlyList<Driver> Drivers => _drivers.AsReadOnly();

    public DriverManager(IEnumerable<IDriverSearchAlgorithm> algorithms)
    {
        _algorithms = algorithms.ToList();
    }

    public void AddOrUpdateDriver(int id, int x, int y)
    {
        var existing = _drivers.FirstOrDefault(d => d.Id == id);
        if (existing != null)
        {
            existing.X = x;
            existing.Y = y;
        }
        else
        {
            _drivers.Add(new Driver { Id = id, X = x, Y = y });
        }
    }

    public IReadOnlyList<Driver> FindNearestDrivers(Order order, string algorithmName, int count = 5)
    {
        var algo = _algorithms.FirstOrDefault(a => a.Name == algorithmName);
        if (algo == null)
            throw new ArgumentException($"Algorithm '{algorithmName}' not found");

        return algo.FindNearestDrivers(order, _drivers, count);
    }

    public IReadOnlyList<(string AlgorithmName, IReadOnlyList<Driver> Drivers)>
        FindNearestDriversAllAlgorithms(Order order, int count = 5)
    {
        return _algorithms.Select(algo => (algo.Name, algo.FindNearestDrivers(order, _drivers, count))).ToList();
    }
}