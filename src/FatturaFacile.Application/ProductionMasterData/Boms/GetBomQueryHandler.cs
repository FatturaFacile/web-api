// <copyright file="GetBomQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Reads a revision.</summary>
/// <param name="boms">The boms.</param>
/// <param name="reader">The reader.</param>
public sealed class GetBomQueryHandler(IRepository<BillOfMaterials> boms, BomReader reader)
    : IRequestHandler<GetBomQuery, BomDto>
{
    /// <inheritdoc/>
    public Task<BomDto> Handle(GetBomQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomDto> HandleCoreAsync(GetBomQuery request, CancellationToken cancellationToken)
    {
        var bom = await boms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        return await reader.DescribeAsync(bom, cancellationToken).ConfigureAwait(false);
    }
}
