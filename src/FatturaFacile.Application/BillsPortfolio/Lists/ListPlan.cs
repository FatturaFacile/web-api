// <copyright file="ListPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>The effects, terms and figures of a list.</summary>
/// <param name="ListType">The list type.</param>
/// <param name="BankAccountId">The bank account.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ValueDate">The value date of a cheque deposit.</param>
/// <param name="Terms">The terms.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Rows">The effects with their quotes.</param>
public sealed record ListPlan(
    string ListType,
    Guid BankAccountId,
    string Currency,
    DateOnly? ValueDate,
    ListTerms Terms,
    ListTotals Totals,
    IReadOnlyList<(PortfolioEffect Effect, EffectQuote Quote)> Rows);
