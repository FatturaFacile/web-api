// <copyright file="MrrMovementsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The movements of the monthly recurring revenue in a window, by kind.
/// </summary>
/// <param name="New">New subscriptions.</param>
/// <param name="Expansion">Increases.</param>
/// <param name="Contraction">Decreases (negative).</param>
/// <param name="Churn">Cancellations, expirations, pauses and suspensions (negative).</param>
/// <param name="Reactivation">Resumes and recoveries.</param>
public sealed record MrrMovementsDto(decimal New, decimal Expansion, decimal Contraction, decimal Churn, decimal Reactivation);
