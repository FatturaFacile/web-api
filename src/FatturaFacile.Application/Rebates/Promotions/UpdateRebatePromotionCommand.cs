// <copyright file="UpdateRebatePromotionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Changes a promotion, or switches it on and off with <see cref="IsActive"/> ("PUT /api/v1/rebates/promotions/{id}"); a field that is not
/// sent stays as it is.
/// </summary>
/// <param name="PromotionId">The promotion.</param>
public sealed record UpdateRebatePromotionCommand(Guid PromotionId) : ICommand<RebatePromotionDto>, ITransactionalRequest, IRebatePromotionBody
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
