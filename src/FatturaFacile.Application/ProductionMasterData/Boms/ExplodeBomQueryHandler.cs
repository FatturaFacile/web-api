// <copyright file="ExplodeBomQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Explodes a revision.</summary>
/// <param name="boms">The boms.</param>
/// <param name="exploder">The exploder.</param>
/// <param name="clock">The clock.</param>
public sealed class ExplodeBomQueryHandler(IRepository<BillOfMaterials> boms, BomExploder exploder, IDateTimeProvider clock)
    : IRequestHandler<ExplodeBomQuery, BomExplosionDto>
{
    /// <inheritdoc/>
    public Task<BomExplosionDto> Handle(ExplodeBomQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomExplosionDto> HandleCoreAsync(ExplodeBomQuery request, CancellationToken cancellationToken)
    {
        var bom = await boms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        var quantity = string.IsNullOrEmpty(request.Quantity) ? 1m : decimal.Parse(request.Quantity, NumberStyles.Number, CultureInfo.InvariantCulture);
        var date = string.IsNullOrEmpty(request.Date)
            ? DateOnly.FromDateTime(clock.UtcNow)
            : DateOnly.ParseExact(request.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var rows = await exploder.ExplodeAsync(bom, quantity, date, cancellationToken).ConfigureAwait(false);
        return new BomExplosionDto(bom.Id, quantity, rows);
    }
}
