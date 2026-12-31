// <copyright file="RetailPromotionWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Checks the fields of a promotion, writes them on the entity and saves it.</summary>
/// <param name="promotions">The promotions.</param>
/// <param name="products">The products.</param>
/// <param name="validator">The rules of the fields.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RetailPromotionWriter(
    IRepository<RetailPromotion> promotions,
    IRepository<CatalogProduct> products,
    IValidator<RetailPromotionInput> validator,
    IUnitOfWork unitOfWork)
{
    /// <summary>Writes and saves.</summary>
    /// <param name="promotion">The entity, new or tracked.</param>
    /// <param name="input">All its fields.</param>
    /// <param name="isNew">Whether the entity has to be added.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ValidationException">A field breaks a rule.</exception>
    /// <exception cref="FieldRuleViolationException">The code is taken or the product is unknown.</exception>
    public Task SaveAsync(RetailPromotion promotion, RetailPromotionInput input, bool isNew, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(promotion);
        ArgumentNullException.ThrowIfNull(input);
        return SaveCoreAsync(promotion, input, isNew, cancellationToken);
    }

    private static FieldRuleViolationException Taken() =>
        new("retail_promotion_code_taken", "code", "A promotion with this code already exists.");

    private async Task SaveCoreAsync(RetailPromotion promotion, RetailPromotionInput input, bool isNew, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(input, cancellationToken).ConfigureAwait(false);
        var code = input.Code!.Trim();
        var id = promotion.Id;
        if (await promotions.AnyAsync(p => p.Code == code && p.Id != id, cancellationToken).ConfigureAwait(false))
        {
            throw Taken();
        }

        if (input.ProductId is { } product && !await products.AnyAsync(p => p.Id == product, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("pos_reference_not_found", "product_id", "The selected record does not exist.");
        }

        promotion.Code = code;
        promotion.Name = input.Name!.Trim();
        promotion.Type = input.Type!;
        promotion.Value = input.Value ?? 0m;
        promotion.ProductId = input.ProductId;
        promotion.BuyQuantity = input.BuyQuantity;
        promotion.GetQuantity = input.GetQuantity;
        promotion.MinSubtotal = input.MinSubtotal;
        promotion.StartsAt = input.StartsAt?.UtcDateTime;
        promotion.EndsAt = input.EndsAt?.UtcDateTime;
        promotion.Weekdays = RetailPromotionWeekdays.Format(input.Weekdays);
        promotion.TimeFrom = input.TimeFrom;
        promotion.TimeTo = input.TimeTo;
        promotion.Priority = input.Priority ?? 0;
        promotion.IsStackable = input.IsStackable ?? false;
        promotion.IsActive = input.IsActive ?? true;
        if (isNew)
        {
            await promotions.AddAsync(promotion, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            throw Taken();
        }
    }
}
