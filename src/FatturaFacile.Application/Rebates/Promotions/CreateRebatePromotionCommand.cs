// <copyright file="CreateRebatePromotionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Creates a promotion ("POST /api/v1/rebates/promotions"): a percentage (up to 100) or fixed discount valid from the start to the end date,
/// optionally for one product, one customer and a minimum quantity. The code is unique in the company.
/// </summary>
public sealed record CreateRebatePromotionCommand : ICommand<RebatePromotionDto>, ITransactionalRequest, IRebatePromotionBody
{
    /// <inheritdoc/>
    public Optional<string?> Code { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Name { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DiscountType { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> DiscountValue { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> ProductId { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> ContactId { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> MinQuantity { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> StartsOn { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> EndsOn { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }
}
