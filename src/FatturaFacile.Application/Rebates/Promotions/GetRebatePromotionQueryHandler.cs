// <copyright file="GetRebatePromotionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Handles <see cref="GetRebatePromotionQuery"/>.
/// </summary>
/// <param name="promotions">The promotions.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetRebatePromotionQueryHandler(IRepository<RebatePromotion> promotions, ITenantCalendar calendar)
    : IRequestHandler<GetRebatePromotionQuery, RebatePromotionDto>
{
    /// <inheritdoc/>
    public Task<RebatePromotionDto> Handle(GetRebatePromotionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebatePromotionDto> HandleCoreAsync(GetRebatePromotionQuery query, CancellationToken cancellationToken)
    {
        var promotion = await promotions.GetByIdAsync(query.PromotionId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.PromotionNotFound();
        return RebatePresenter.Present(promotion, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
    }
}
