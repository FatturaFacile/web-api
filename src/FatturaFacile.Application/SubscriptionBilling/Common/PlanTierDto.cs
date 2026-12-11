// <copyright file="PlanTierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// One tier of the price ladder of a plan.
/// </summary>
/// <param name="TierNumber">The position in the ladder, from 1.</param>
/// <param name="FromQuantity">The first quantity of the tier.</param>
/// <param name="ToQuantity">The last quantity of the tier; none when open-ended.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="FlatFee">The flat fee.</param>
public sealed record PlanTierDto(int TierNumber, decimal FromQuantity, decimal? ToQuantity, decimal UnitPrice, decimal FlatFee);
