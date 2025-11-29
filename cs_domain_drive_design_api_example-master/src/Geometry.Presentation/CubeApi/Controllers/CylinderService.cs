using Geometry.Domain.CylinderModel;

namespace Geometry.Application;

/// <summary>
/// Application service for managing cylinder-related operations.
/// </summary>
public class CylinderService
{
    private readonly ICylinderRepository _repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="CylinderService"/> class.
    /// </summary>
    /// <param name="repository">The repository used to persist cylinders.</param>
    public CylinderService(ICylinderRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Inserts or updates a cylinder in the underlying repository.
    /// </summary>
    /// <param name="cylinder">The cylinder to insert or update.</param>
    /// <returns>The identifier of the stored cylinder.</returns>
    public Task<Guid> Insert(Cylinder cylinder)
        => _repository.Insert(cylinder);

    /// <summary>
    /// Reads a cylinder by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the cylinder.</param>
    /// <returns>The cylinder if found; otherwise, null.</returns>
    public Task<Cylinder?> ReadById(Guid id)
        => _repository.ReadById(id);

    /// <summary>
    /// Deletes a cylinder with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the cylinder to delete.</param>
    public Task Delete(Guid id)
        => _repository.Delete(id);
}
