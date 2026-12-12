// <copyright file="UpdateRebatePromotionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Handles <see cref="UpdateRebatePromotionCommand"/>. The result must keep the end date on or after the start date and a percentage
/// discount up to 100, even when the request sent only one of the fields involved.
/// </summary>
/// <param name="promotions">The promotions.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRebatePromotionCommandHandler(IRepository<RebatePromotion> promotions, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRebatePromotionCommand, RebatePromotionDto>
{
    /// <inheritdoc/>
    public Task<RebatePromotionDto> Handle(UpdateRebatePromotionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebatePromotionDto> HandleCoreAsync(UpdateRebatePromotionCommand command, CancellationToken cancellationToken)
    {
        var promotion = await promotions.GetByIdAsync(command.PromotionId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.PromotionNotFound();
        var terms = new RebatePromotionTerms(
            command.DiscountType.Value ?? promotion.DiscountType,
            command.DiscountValue.Value ?? promotion.DiscountValue,
            command.ProductId.HasValue ? command.ProductId.Value : promotion.ProductId,
            command.ContactId.HasValue ? command.ContactId.Value : promotion.ContactId,
            command.MinQuantity.HasValue ? command.MinQuantity.Value : promotion.MinQuantity,
            command.StartsOn.Value ?? promotion.StartsOn,
            command.EndsOn.Value ?? promotion.EndsOn,
            command.Notes.HasValue ? command.Notes.Value : promotion.Notes);
        if (terms.EndsOn < terms.StartsOn)
        {
            throw RebateErrors.PromotionPeriod();
        }

        if (string.Equals(terms.DiscountType, RebateDiscountTypes.Percentage, StringComparison.Ordinal) && terms.DiscountValue > RebatePromotionRules.MaxPercentage)
        {
            throw RebateErrors.PromotionPercentageMax();
        }

        promotion.Redefine(terms);
        if (command.Code.Value is { } code)
        {
            promotion.Recode(code);
        }

        if (command.Name.Value is { } name)
        {
            promotion.Rename(name);
        }

        if (command.IsActive.Value is { } active)
        {
            promotion.SetActive(active);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RebatePresenter.Present(promotion, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
    }
}
