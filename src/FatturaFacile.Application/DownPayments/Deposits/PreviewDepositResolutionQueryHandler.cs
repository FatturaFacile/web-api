// <copyright file="PreviewDepositResolutionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Deposits;

/// <summary>
/// Handles <see cref="PreviewDepositResolutionQuery"/> (Laravel "DepositService::preview").
/// </summary>
/// <param name="loader">The loader of the records of the chain.</param>
/// <param name="deposits">The deposits.</param>
public sealed class PreviewDepositResolutionQueryHandler(ChainLoader loader, DepositService deposits)
    : IRequestHandler<PreviewDepositResolutionQuery, DepositResolutionPreviewDto>
{
    /// <inheritdoc/>
    public Task<DepositResolutionPreviewDto> Handle(PreviewDepositResolutionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DepositResolutionPreviewDto> HandleCoreAsync(PreviewDepositResolutionQuery query, CancellationToken cancellationToken)
    {
        var chain = await loader.ChainAsync(query.ChainId, cancellationToken).ConfigureAwait(false);
        var deposit = await loader.DepositAsync(chain, query.DepositId, cancellationToken).ConfigureAwait(false);
        var doubled = string.Equals(query.RefundMode.Value ?? "single", "double", StringComparison.Ordinal);
        return await deposits.PreviewAsync(chain, deposit, query.Resolution.Value!, doubled, cancellationToken).ConfigureAwait(false);
    }
}
