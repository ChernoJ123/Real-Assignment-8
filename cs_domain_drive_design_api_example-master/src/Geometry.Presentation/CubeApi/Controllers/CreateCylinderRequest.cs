namespace Geometry.Presentation.CubeApi.DTOs;

/// <summary>
/// Request model for creating a cylinder.
/// </summary>
public class CreateCylinderRequest
{
    /// <summary>
    /// Radius of the cylinder's base. Must be greater than 0.
    /// </summary>
    public double Radius { get; set; }

    /// <summary>
    /// Height of the cylinder. Must be greater than 0.
    /// </summary>
    public double Height { get; set; }
}
