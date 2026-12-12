// <copyright file="LoadUnitScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The shared part of the operations on load units: loading a unit, checking it can change and presenting it after the save.
/// </summary>
/// <param name="units">The load units.</param>
/// <param name="reader">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LoadUnitScope(IRepository<LoadUnit> units, LoadUnitReader reader, IUnitOfWork unitOfWork)
{
    /// <summary>Loads a unit.</summary>
    /// <param name="unitId">The unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked unit.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such unit.</exception>
    public async Task<LoadUnit> LoadAsync(Guid unitId, CancellationToken cancellationToken) =>
        await units.GetByIdAsync(unitId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.LoadUnitNotFound();

    /// <summary>Loads a unit whose content can still change.</summary>
    /// <param name="unitId">The unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked unit.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The status does not allow a change.</exception>
    public async Task<LoadUnit> LoadEditableAsync(Guid unitId, CancellationToken cancellationToken)
    {
        var unit = await LoadAsync(unitId, cancellationToken).ConfigureAwait(false);
        return WmsLoadUnitStatuses.Editable.Contains(unit.Status, StringComparer.Ordinal) ? unit : throw LoadUnitActionErrors.StatusNotAllowed(unit.Status);
    }

    /// <summary>
    /// Writes the unit, which moves its version even when nothing else changed, so two operations on the same unit cannot both succeed.
    /// </summary>
    /// <param name="unit">The unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task SaveAsync(LoadUnit unit, CancellationToken cancellationToken)
    {
        units.Update(unit);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Presents a unit.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented unit.</returns>
    public async Task<LoadUnitDto> PresentAsync(LoadUnit unit, CancellationToken cancellationToken) =>
        (await reader.PresentAsync([unit], cancellationToken).ConfigureAwait(false))[0];
}
