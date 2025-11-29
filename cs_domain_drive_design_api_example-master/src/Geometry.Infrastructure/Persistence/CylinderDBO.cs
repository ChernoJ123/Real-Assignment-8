namespace Geometry.Infrastructure.Persistence.EFCore;

/// <summary>
/// Database representation of a Cylinder entity.
/// </summary>
public class CylinderDBO
{
    public Guid Id { get; set; }

    /// <summary>
    /// Radius of the cylinder base.
    /// </summary>
    public double Radius { get; set; }

    /// <summary>
    /// Height of the cylinder.
    /// </summary>
    public double Height { get; set; }
}
