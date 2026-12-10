// <copyright file="GetPromotionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// Handles <see cref="GetPromotionQuery"/>.
/// </summary>
/// <param name="promotions">The promotions.</param>
public sealed class GetPromotionQueryHandler(IRepository<Promotion> promotions) : IRequestHandler<GetPromotionQuery, PromotionDto>
{
    /// <inheritdoc/>
    public Task<PromotionDto> Handle(GetPromotionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PromotionDto> HandleCoreAsync(GetPromotionQuery request, CancellationToken cancellationToken)
    {
        var promotion = await promotions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PricingErrors.Promotion();
        return PromotionPresenter.Present(promotion);
    }
}
