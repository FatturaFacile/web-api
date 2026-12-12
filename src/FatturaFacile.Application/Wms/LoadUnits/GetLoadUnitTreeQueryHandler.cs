// <copyright file="GetLoadUnitTreeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Handles <see cref="GetLoadUnitTreeQuery"/>.
/// </summary>
/// <param name="units">The units.</param>
/// <param name="builder">The tree builder.</param>
public sealed class GetLoadUnitTreeQueryHandler(IRepository<LoadUnit> units, LoadUnitTreeBuilder builder)
    : IRequestHandler<GetLoadUnitTreeQuery, LoadUnitTreeDto>
{
    /// <inheritdoc/>
    public Task<LoadUnitTreeDto> Handle(GetLoadUnitTreeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoadUnitTreeDto> HandleCoreAsync(GetLoadUnitTreeQuery request, CancellationToken cancellationToken)
    {
        var unit = await units.GetByIdAsync(request.LoadUnitId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.LoadUnitNotFound();
        return await builder.BuildAsync(unit, cancellationToken).ConfigureAwait(false);
    }
}
