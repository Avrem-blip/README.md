using DriverDispatcher.Core.Models;
using DriverDispatcher.Core.Models.DriverDispatcher.Core.Models;
using System.Collections.Generic;

namespace DriverDispatcher.Core.Algorithms;

public interface IDriverSearchAlgorithm
{
    string Name { get; }
    IReadOnlyList<Driver> FindNearestDrivers(Order order, IList<Driver> drivers, int count = 5);
}