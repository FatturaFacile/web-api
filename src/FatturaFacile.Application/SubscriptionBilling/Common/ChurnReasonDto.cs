// <copyright file="ChurnReasonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The cancellations of a window with the same reason code.
/// </summary>
/// <param name="ReasonCode">The reason code ("unspecified" when none was given).</param>
/// <param name="Subscriptions">The subscriptions cancelled.</param>
/// <param name="LostMrr">The monthly recurring revenue lost.</param>
/// <param name="Share">The share of all the cancellations of the window.</param>
public sealed record ChurnReasonDto(string ReasonCode, int Subscriptions, decimal LostMrr, decimal Share);
