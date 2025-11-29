using Geometry.Domain.CylinderModel;
using Microsoft.EntityFrameworkCore;

namespace Geometry.Infrastructure.Persistence.EFCore;

/// <summary>
/// Entity Framework Core implementation of the <see cref="ICylinderRepository"/> interface.
/// Provides persistence operations for Cylinder entities using EF Core.
/// </summary>
public class CylinderRepository : ICylinderRepository
{
    private readonly GeometryDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="CylinderRepository"/> class.
    /// </summary>
    /// <param name="context">Database context for persistence operations.</param>
    /// <exception cref="ArgumentNullException">Thrown when context is null.</exception>
    public CylinderRepository(GeometryDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Retrieves a <see cref="Cylinder"/> by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the cylinder.</param>
    /// <returns>
    /// A task whose result contains the cylinder if found; otherwise, null.
    /// </returns>
    public async Task<Cylinder?> ReadById(Guid id)
    {
        var cylinderDBO = await _context.Cylinders
            .FirstOrDefaultAsync(c => c.Id == id);

        return cylinderDBO == null ? null : CylinderMapper.ToDomain(cylinderDBO);
    }

    /// <summary>
    /// Saves or updates a <see cref="Cylinder"/> entity in the repository.
    /// </summary>
    /// <param name="cylinder">The cylinder to insert or update.</param>
    /// <returns>
    /// A task whose result contains the unique identifier of the stored cylinder.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when cylinder is null.</exception>
    public async Task<Guid> Insert(Cylinder cylinder)
    {
        if (cylinder == null)
        {
            throw new ArgumentNullException(nameof(cylinder));
        }

        var existingCylinder = await _context.Cylinders
            .FirstOrDefaultAsync(c => c.Id == cylinder.Id);

        if (existingCylinder != null)
        {
            // Update existing entity
            existingCylinder.Radius = cylinder.Radius;
            existingCylinder.Height = cylinder.Height;

            _context.Cylinders.Update(existingCylinder);
        }
        else
        {
            // Insert new entity
            var dbo = CylinderMapper.ToDBO(cylinder);
            await _context.Cylinders.AddAsync(dbo);
        }

        await _context.SaveChangesAsync();
        return cylinder.Id;
    }

    /// <summary>
    /// Deletes a <see cref="Cylinder"/> by its unique identifier.
    /// </summary>
    /// <param name="id">The identifier of the cylinder to delete.</param>
    public async Task Delete(Guid id)
    {
        var existingCylinder = await _context.Cylinders
            .FirstOrDefaultAsync(c => c.Id == id);

        if (existingCylinder == null)
        {
            return; // No-op if not found
        }

        _context.Cylinders.Remove(existingCylinder);
        await _context.SaveChangesAsync();
    }
}
