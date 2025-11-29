using Geometry.Domain.CylinderModel;

namespace Geometry.Infrastructure.Persistence.EFCore;

/// <summary>
/// Maps between <see cref="Cylinder"/> domain objects and <see cref="CylinderDBO"/> database objects.
/// </summary>
public static class CylinderMapper
{
    /// <summary>
    /// Maps a <see cref="CylinderDBO"/> to a domain <see cref="Cylinder"/>.
    /// </summary>
    public static Cylinder ToDomain(CylinderDBO dbo)
        => new Cylinder(dbo.Id, dbo.Radius, dbo.Height);

    /// <summary>
    /// Maps a domain <see cref="Cylinder"/> to a <see cref="CylinderDBO"/>.
    /// </summary>
    public static CylinderDBO ToDBO(Cylinder cylinder)
        => new CylinderDBO
        {
            Id = cylinder.Id,
            Radius = cylinder.Radius,
            Height = cylinder.Height
        };
}
