// <copyright file="IRebatePromotionBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// The fields of the promotion form, shared by the creation and the change.
/// </summary>
public interface IRebatePromotionBody
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the discount type.</summary>
    public Optional<string?> DiscountType { get; }

    /// <summary>Gets the discount value.</summary>
    public Optional<decimal?> DiscountValue { get; }

    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; }

    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> ContactId { get; }

    /// <summary>Gets the minimum quantity.</summary>
    public Optional<decimal?> MinQuantity { get; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartsOn { get; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> EndsOn { get; }

    /// <summary>Gets a value indicating whether the promotion is switched on.</summary>
    public Optional<bool?> IsActive { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }
}
