// <copyright file="GetRmaQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Handles <see cref="GetRmaQuery"/>.
/// </summary>
/// <param name="reader">The return reader.</param>
public sealed class GetRmaQueryHandler(RmaReader reader) : IRequestHandler<GetRmaQuery, RmaDto>
{
    /// <inheritdoc/>
    public Task<RmaDto> Handle(GetRmaQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<RmaDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var rma = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }
}
