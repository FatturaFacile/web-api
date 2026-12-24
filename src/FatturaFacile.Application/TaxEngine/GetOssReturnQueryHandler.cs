// <copyright file="GetOssReturnQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="GetOssReturnQuery"/>.</summary>
/// <param name="store">The store.</param>
public sealed class GetOssReturnQueryHandler(OssReturnStore store) : IRequestHandler<GetOssReturnQuery, OssReturnDto>
{
    /// <inheritdoc/>
    public Task<OssReturnDto> Handle(GetOssReturnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OssReturnDto> HandleCoreAsync(GetOssReturnQuery request, CancellationToken cancellationToken)
    {
        var row = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(row, cancellationToken).ConfigureAwait(false);
    }
}
