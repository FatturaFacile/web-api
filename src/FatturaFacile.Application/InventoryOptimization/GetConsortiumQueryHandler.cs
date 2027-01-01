// <copyright file="GetConsortiumQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get consortium query handler.</summary>
/// <param name="views">The views.</param>
public sealed class GetConsortiumQueryHandler(ConsortiumViews views) : IRequestHandler<GetConsortiumQuery, ConsortiumDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ConsortiumDto> Handle(GetConsortiumQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsortiumDto> HandleCoreAsync(GetConsortiumQuery request, CancellationToken cancellationToken)
    {
        var consortium = await views.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await views.ConsortiumAsync(consortium, withPriceBreaks: true, cancellationToken).ConfigureAwait(false);
    }
}
