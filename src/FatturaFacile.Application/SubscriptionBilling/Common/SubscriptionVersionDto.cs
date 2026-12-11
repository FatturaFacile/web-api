// <copyright file="SubscriptionVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// One version of a subscription.
/// </summary>
/// <param name="VersionNumber">The number.</param>
/// <param name="ChangeType">The kind of change.</param>
/// <param name="EffectiveDate">The day the change takes effect.</param>
/// <param name="MrrBefore">The monthly recurring revenue before.</param>
/// <param name="MrrAfter">The monthly recurring revenue after.</param>
/// <param name="ProrationAmount">The proration amount.</param>
/// <param name="ChangeReason">Why the subscription changed.</param>
public sealed record SubscriptionVersionDto(int VersionNumber, string ChangeType, DateOnly EffectiveDate, decimal MrrBefore, decimal MrrAfter, decimal ProrationAmount, string? ChangeReason);
