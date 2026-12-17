// <copyright file="GetCmmsAssetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Handles <see cref="GetCmmsAssetQuery"/>.</summary>
/// <param name="book">The asset book.</param>
public sealed class GetCmmsAssetQueryHandler(CmmsAssetBook book)
    : IRequestHandler<GetCmmsAssetQuery, CmmsAssetDto>
{
    /// <inheritdoc/>
    public Task<CmmsAssetDto> Handle(GetCmmsAssetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsAssetDto> HandleCoreAsync(GetCmmsAssetQuery request, CancellationToken cancellationToken)
    {
        var asset = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(asset, cancellationToken).ConfigureAwait(false);
    }
}
