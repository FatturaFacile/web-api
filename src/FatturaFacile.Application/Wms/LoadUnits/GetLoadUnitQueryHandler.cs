// <copyright file="GetLoadUnitQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Handles <see cref="GetLoadUnitQuery"/> (Laravel "LoadUnitController::show").
/// </summary>
/// <param name="units">The load units.</param>
/// <param name="reader">The load unit presenter.</param>
public sealed class GetLoadUnitQueryHandler(IRepository<LoadUnit> units, LoadUnitReader reader)
    : IRequestHandler<GetLoadUnitQuery, LoadUnitDto>
{
    /// <inheritdoc/>
    public Task<LoadUnitDto> Handle(GetLoadUnitQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoadUnitDto> HandleCoreAsync(GetLoadUnitQuery request, CancellationToken cancellationToken)
    {
        var unit = await units.GetByIdAsync(request.LoadUnitId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.LoadUnitNotFound();
        return (await reader.PresentAsync([unit], cancellationToken).ConfigureAwait(false))[0];
    }
}
