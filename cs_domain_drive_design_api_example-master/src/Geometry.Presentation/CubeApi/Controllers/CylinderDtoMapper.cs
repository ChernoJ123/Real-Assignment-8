using Geometry.Domain.CylinderModel;
using Geometry.Presentation.CubeApi.DTOs;

namespace Geometry.Presentation.CubeApi.Mappers;

/// <summary>
/// Maps between cylinder domain entities and DTOs.
/// </summary>
public static class CylinderDtoMapper
{
    /// <summary>
    /// Maps a <see cref="CreateCylinderRequest"/> to a domain <see cref="Cylinder"/>.
    /// </summary>
    public static Cylinder ToDomain(CreateCylinderRequest request)
        => new Cylinder(Guid.NewGuid(), request.Radius, request.Height);

    /// <summary>
    /// Maps an identifier and <see cref="UpdateCylinderRequest"/> to a domain <see cref="Cylinder"/>.
    /// </summary>
    public static Cylinder ToDomain(Guid id, UpdateCylinderRequest request)
        => new Cylinder(id, request.Radius, request.Height);

    /// <summary>
    /// Maps a domain <see cref="Cylinder"/> to a <see cref="CylinderResponse"/>.
    /// </summary>
    public static CylinderResponse ToDto(Cylinder cylinder)
        => new CylinderResponse
        {
            Id = cylinder.Id,
            Radius = cylinder.Radius,
            Height = cylinder.Height
        };
}
