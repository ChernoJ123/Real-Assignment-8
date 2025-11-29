namespace Geometry.Domain.CylinderModel;

/// <summary>
/// Repository interface for managing <see cref="Cylinder"/> entities.
/// Provides methods for retrieving and persisting Cylinder instances.
/// </summary>
public interface ICylinderRepository
{
    /// <summary>
    /// Retrieves a <see cref="Cylinder"/> by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the Cylinder to retrieve.</param>
    /// <returns>
    /// The <see cref="Cylinder"/> with the specified identifier, or null if not found.
    /// </returns>
    Task<Cylinder?> ReadById(Guid id);

    /// <summary>
    /// Saves or updates a <see cref="Cylinder"/> entity in the repository.
    /// </summary>
    /// <param name="cylinder">The <see cref="Cylinder"/> entity to save or update.</param>
    /// <returns>
    /// The unique identifier of the saved <see cref="Cylinder"/>.
    /// </returns>
    Task<Guid> Insert(Cylinder cylinder);

    /// <summary>
    /// Deletes a <see cref="Cylinder"/> by its unique identifier.
    /// </summary>
    /// <param name="id">The identifier of the cylinder to delete.</param>
    /// <returns>A task representing the asynchronous delete operation.</returns>
    Task Delete(Guid id);
}
