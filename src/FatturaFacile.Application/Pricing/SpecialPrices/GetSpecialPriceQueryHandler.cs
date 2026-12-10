// <copyright file="GetSpecialPriceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.SpecialPrices;

/// <summary>
/// Handles <see cref="GetSpecialPriceQuery"/>.
/// </summary>
/// <param name="prices">The special prices.</param>
public sealed class GetSpecialPriceQueryHandler(IRepository<CustomerSpecialPrice> prices) : IRequestHandler<GetSpecialPriceQuery, CustomerSpecialPriceDto>
{
    /// <inheritdoc/>
    public Task<CustomerSpecialPriceDto> Handle(GetSpecialPriceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomerSpecialPriceDto> HandleCoreAsync(GetSpecialPriceQuery request, CancellationToken cancellationToken)
    {
        var price = await prices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PricingErrors.SpecialPrice();
        return SpecialPricePresenter.Present(price);
    }
}
