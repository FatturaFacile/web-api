// <copyright file="ReviseBomCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Copies a revision into a new draft.</summary>
/// <param name="boms">The boms.</param>
/// <param name="reviser">The reviser.</param>
/// <param name="reader">The reader.</param>
public sealed class ReviseBomCommandHandler(IRepository<BillOfMaterials> boms, BomReviser reviser, BomReader reader)
    : IRequestHandler<ReviseBomCommand, BomDto>
{
    /// <inheritdoc/>
    public Task<BomDto> Handle(ReviseBomCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomDto> HandleCoreAsync(ReviseBomCommand request, CancellationToken cancellationToken)
    {
        var source = await boms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        if (source.IsLocked)
        {
            throw MasterDataErrors.BomLocked();
        }

        var draft = await reviser.ReviseAsync(source, request.NewRevision.Value, request.Reason.Value, request.EffectiveFrom.Value, request.Components.Value ?? [], cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(draft, cancellationToken).ConfigureAwait(false);
    }
}
