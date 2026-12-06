// <copyright file="ThreeWayMatchOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// The outcome of the arithmetic of a three-way match.
/// </summary>
/// <param name="Status">The status (see <see cref="FatturaFacile.Domain.Procurement.ThreeWayMatchStatuses"/>).</param>
/// <param name="ValueToInvoice">The value of the goods received that is not invoiced yet.</param>
/// <param name="Variance">The net of the invoice less the value to invoice.</param>
/// <param name="Allowed">The variance the tolerance allows.</param>
/// <param name="VariancePercent">The variance in percent of the value to invoice.</param>
public sealed record ThreeWayMatchOutcome(string Status, decimal ValueToInvoice, decimal Variance, decimal Allowed, decimal VariancePercent);
