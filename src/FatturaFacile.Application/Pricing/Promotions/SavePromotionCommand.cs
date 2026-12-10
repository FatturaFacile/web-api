// <copyright file="SavePromotionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// Creates a promotion (no <see cref="Id"/>) or updates one ("POST" and "PUT"/"PATCH" on "/api/v1/pricing/promotions");
/// on an update the omitted fields keep their value.
/// </summary>
/// <param name="Id">The promotion to update, or <see langword="null"/> to create one.</param>
public sealed record SavePromotionCommand(Guid? Id = null) : ICommand<PromotionDto>, ITransactionalRequest
{
    /// <summary>Gets the code (required on creation, at most 40 characters, unique in the company).</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name (required on creation, at most 160 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the type (required on creation: BUY_X_GET_Y, FREE_GIFT, BUNDLE_DISCOUNT or CART_VALUE_TIER).</summary>
    public Optional<string?> Type { get; init; }

    /// <summary>Gets the type-specific rules (required on creation, a JSON object kept as sent).</summary>
    public Optional<JsonElement?> Rules { get; init; }

    /// <summary>Gets the first day of the promotion.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day of the promotion, not before the first.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>Gets a value indicating whether the promotion combines with the others (false when missing).</summary>
    public Optional<bool?> IsStackable { get; init; }

    /// <summary>Gets a value indicating whether the promotion is in force (true when missing).</summary>
    public Optional<bool?> IsActive { get; init; }
}
