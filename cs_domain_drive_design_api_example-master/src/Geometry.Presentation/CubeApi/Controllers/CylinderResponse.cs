namespace Geometry.Presentation.CubeApi.DTOs;

/// <summary>
/// Response model representing a cylinder.
/// </summary>
public class CylinderResponse
{
    /// <summary>
    /// The unique identifier of the cylinder.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Radius of the cylinder's base.
    /// </summary>
    public double Radius { get; set; }

    /// <summary>
    /// Height of the cylinder.
    /// </summary>
    public double Height { get; set; }
}
