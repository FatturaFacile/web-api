// <copyright file="GetCapaActionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using MediatR;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Handles <see cref="GetCapaActionQuery"/>.</summary>
/// <param name="book">The actions.</param>
public sealed class GetCapaActionQueryHandler(CapaBook book) : IRequestHandler<GetCapaActionQuery, CapaActionDto>
{
    /// <inheritdoc/>
    public Task<CapaActionDto> Handle(GetCapaActionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CapaActionDto> HandleCoreAsync(GetCapaActionQuery request, CancellationToken cancellationToken)
    {
        var action = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(action, cancellationToken).ConfigureAwait(false);
    }
}
