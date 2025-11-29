namespace Geometry.Presentation.CubeApi.DTOs;

/// <summary>
/// Request model for updating an existing cylinder.
/// </summary>
public class UpdateCylinderRequest
{
    /// <summary>
    /// New radius of the cylinder's base. Must be greater than 0.
    /// </summary>
    public double Radius { get; set; }

    /// <summary>
    /// New height of the cylinder. Must be greater than 0.
    /// </summary>
    public double Height { get; set; }
}
