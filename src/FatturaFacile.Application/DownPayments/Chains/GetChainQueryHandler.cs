// <copyright file="GetChainQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Handles <see cref="GetChainQuery"/>.
/// </summary>
/// <param name="loader">The loader of the chain.</param>
/// <param name="reader">The reader of the graph.</param>
public sealed class GetChainQueryHandler(ChainLoader loader, ChainReader reader) : IRequestHandler<GetChainQuery, ChainDetailDto>
{
    /// <inheritdoc/>
    public Task<ChainDetailDto> Handle(GetChainQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChainDetailDto> HandleCoreAsync(GetChainQuery request, CancellationToken cancellationToken)
    {
        var chain = await loader.ChainAsync(request.ChainId, cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(chain, cancellationToken).ConfigureAwait(false);
    }
}
