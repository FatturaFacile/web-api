// <copyright file="GetTaxVstRefundClaimQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="GetTaxVstRefundClaimQuery"/>.</summary>
/// <param name="store">The records.</param>
public sealed class GetTaxVstRefundClaimQueryHandler(TaxVstStore store)
    : IRequestHandler<GetTaxVstRefundClaimQuery, TaxVstRefundClaimDto>
{
    /// <inheritdoc/>
    public Task<TaxVstRefundClaimDto> Handle(GetTaxVstRefundClaimQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxVstRefundClaimDto> HandleCoreAsync(GetTaxVstRefundClaimQuery request, CancellationToken cancellationToken)
    {
        var claim = await store.RequireClaimAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return store.Present(claim);
    }
}
