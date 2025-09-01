using System.Reflection;

namespace Celuweb.ERPCloud.Products.Application;

/// <summary>
/// Assembly marker for Products Application layer
/// </summary>
public static class AssemblyMarker
{
    public static Assembly Assembly => typeof(AssemblyMarker).Assembly;
}
