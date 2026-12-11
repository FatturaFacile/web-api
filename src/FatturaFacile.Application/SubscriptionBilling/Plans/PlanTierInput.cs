// <copyright file="PlanTierInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// A tier of the price ladder of a plan as sent by the client.
/// </summary>
/// <param name="FromQuantity">The first quantity of the tier.</param>
/// <param name="ToQuantity">The last quantity of the tier; open-ended when null.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="FlatFee">The flat fee; 0 when absent.</param>
public sealed record PlanTierInput(Optional<decimal?> FromQuantity, Optional<decimal?> ToQuantity, Optional<decimal?> UnitPrice, Optional<decimal?> FlatFee);
