// <copyright file="SimulateArt165Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Simulates the Art. 165 TUIR credit from the figures given; nothing is read or saved.</summary>
/// <param name="Year">The calendar year, from 2024 to 2100.</param>
/// <param name="GrossIncomeChf">The gross income in CHF, with at most two decimals.</param>
/// <param name="SocialContributionsChf">The deductible Swiss social contributions in CHF, with at most two decimals.</param>
/// <param name="SwissTaxPaidChf">The Swiss tax paid in CHF, with at most two decimals.</param>
/// <param name="ExchangeRate">The CHF/EUR rate, greater than 0 with at most six decimals.</param>
/// <param name="OtherIncomeEur">The other Italian income in euro, with at most two decimals.</param>
public sealed record SimulateArt165Query(
    int? Year,
    decimal? GrossIncomeChf,
    decimal? SocialContributionsChf,
    decimal? SwissTaxPaidChf,
    decimal? ExchangeRate,
    decimal? OtherIncomeEur)
    : IQuery<FrontierStatementDto>;
