// <copyright file="GetTaxF24QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="GetTaxF24Query"/>.</summary>
/// <param name="store">The delegations.</param>
public sealed class GetTaxF24QueryHandler(TaxF24Store store) : IRequestHandler<GetTaxF24Query, TaxF24DetailDto>
{
    /// <inheritdoc/>
    public Task<TaxF24DetailDto> Handle(GetTaxF24Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxF24DetailDto> HandleCoreAsync(GetTaxF24Query request, CancellationToken cancellationToken)
    {
        var delegation = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await store.LinesOfAsync(delegation.Id, cancellationToken).ConfigureAwait(false);
        var issues = await store.CheckAsync(delegation, rows, cancellationToken).ConfigureAwait(false);
        return new TaxF24DetailDto(store.Present(delegation, rows), issues);
    }
}
