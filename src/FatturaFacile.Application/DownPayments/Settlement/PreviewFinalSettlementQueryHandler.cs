// <copyright file="PreviewFinalSettlementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Handles <see cref="PreviewFinalSettlementQuery"/>.
/// </summary>
/// <param name="loader">The loader of the chain.</param>
/// <param name="settler">The final settlement.</param>
public sealed class PreviewFinalSettlementQueryHandler(ChainLoader loader, FinalSettler settler)
    : IRequestHandler<PreviewFinalSettlementQuery, FinalSettlementPreviewDto>
{
    /// <inheritdoc/>
    public Task<FinalSettlementPreviewDto> Handle(PreviewFinalSettlementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FinalSettlementPreviewDto> HandleCoreAsync(PreviewFinalSettlementQuery query, CancellationToken cancellationToken)
    {
        var chain = await loader.ChainAsync(query.ChainId, cancellationToken).ConfigureAwait(false);
        return await settler.PreviewAsync(chain, cancellationToken).ConfigureAwait(false);
    }
}
