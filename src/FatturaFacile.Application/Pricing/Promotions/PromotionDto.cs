// <copyright file="PromotionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// A promotion as the API exposes it: the stored attributes without "deleted_at".
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Type">The type: BUY_X_GET_Y, FREE_GIFT, BUNDLE_DISCOUNT or CART_VALUE_TIER.</param>
/// <param name="Rules">The type-specific rules.</param>
/// <param name="ValidFrom">The first day.</param>
/// <param name="ValidTo">The last day.</param>
/// <param name="IsStackable">Whether the promotion combines with the others.</param>
/// <param name="IsActive">Whether the promotion is in force.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
public sealed record PromotionDto(
    Guid Id,
    Guid? TenantId,
    string Code,
    string Name,
    string Type,
    JsonElement Rules,
    DateTime? ValidFrom,
    DateTime? ValidTo,
    bool IsStackable,
    bool IsActive,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy);
