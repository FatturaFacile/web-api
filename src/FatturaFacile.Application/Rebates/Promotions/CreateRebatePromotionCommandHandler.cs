// <copyright file="CreateRebatePromotionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Handles <see cref="CreateRebatePromotionCommand"/>.
/// </summary>
/// <param name="promotions">The promotions.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRebatePromotionCommandHandler(IRepository<RebatePromotion> promotions, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateRebatePromotionCommand, RebatePromotionDto>
{
    /// <inheritdoc/>
    public Task<RebatePromotionDto> Handle(CreateRebatePromotionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebatePromotionDto> HandleCoreAsync(CreateRebatePromotionCommand command, CancellationToken cancellationToken)
    {
        var terms = new RebatePromotionTerms(command.DiscountType.Value!, command.DiscountValue.Value!.Value, command.ProductId.Value, command.ContactId.Value, command.MinQuantity.Value, command.StartsOn.Value!.Value, command.EndsOn.Value!.Value, command.Notes.Value);
        var promotion = new RebatePromotion(command.Code.Value!, command.Name.Value!, terms);
        if (command.IsActive.Value is { } active)
        {
            promotion.SetActive(active);
        }

        await promotions.AddAsync(promotion, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RebatePresenter.Present(promotion, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
    }
}
