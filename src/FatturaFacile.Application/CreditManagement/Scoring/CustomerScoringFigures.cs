// <copyright file="CustomerScoringFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>What the automatic factors of a scorecard measure on a customer.</summary>
/// <param name="OpenInvoices">The open receivables.</param>
/// <param name="OverdueAmount">The overdue part of the receivables.</param>
/// <param name="MaxDaysOverdue">The days overdue of the oldest overdue item.</param>
/// <param name="UtilisationPercent">The share of the credit limit in use, or <see langword="null"/> without a limit.</param>
/// <param name="RelationshipMonths">The full months since the first invoice.</param>
public sealed record CustomerScoringFigures(decimal OpenInvoices, decimal OverdueAmount, int MaxDaysOverdue, decimal? UtilisationPercent, int RelationshipMonths);
