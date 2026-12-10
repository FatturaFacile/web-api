// <copyright file="QuoteApprovalBreach.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// An approval tier whose limits a quote breaches.
/// </summary>
/// <param name="Level">The level of the tier.</param>
/// <param name="Role">The approver role of the tier.</param>
/// <param name="Triggers">The thresholds that triggered the tier.</param>
public sealed record QuoteApprovalBreach(int Level, string Role, IReadOnlyList<QuoteApprovalTrigger> Triggers);
