// <copyright file="DiffBomsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Compares two revisions.</summary>
/// <param name="boms">The revisions.</param>
/// <param name="differ">The comparison.</param>
public sealed class DiffBomsQueryHandler(IRepository<BillOfMaterials> boms, BomDiffer differ) : IRequestHandler<DiffBomsQuery, BomRevisionDiffDto>
{
    /// <inheritdoc/>
    public Task<BomRevisionDiffDto> Handle(DiffBomsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomRevisionDiffDto> HandleCoreAsync(DiffBomsQuery request, CancellationToken cancellationToken)
    {
        var from = await boms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        var to = await boms.GetByIdAsync(request.OtherId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        return await differ.CompareAsync(from, to, cancellationToken).ConfigureAwait(false);
    }
}
