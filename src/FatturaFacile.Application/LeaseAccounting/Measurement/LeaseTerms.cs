// <copyright file="LeaseTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Measurement;

/// <summary>The cash flows of one version of a lease schedule.</summary>
/// <param name="PaymentAmount">The payment in force at the first period of the version.</param>
/// <param name="FrequencyMonths">The months between two payments.</param>
/// <param name="Timing">"advance" or "arrears".</param>
/// <param name="EscalationRatePercent">The fixed annual escalation, zero for flat and index-linked payments.</param>
/// <param name="PurchaseOptionPrice">Paid with the last period when the option is reasonably certain.</param>
public sealed record LeaseTerms(decimal PaymentAmount, int FrequencyMonths, string Timing, decimal EscalationRatePercent, decimal? PurchaseOptionPrice);
