// <copyright file="PortfolioAccountingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>A previewed entry.</summary>
/// <param name="Description">The description.</param>
/// <param name="Date">The posting date.</param>
/// <param name="Lines">The lines.</param>
/// <param name="TotalDebit">The total debit.</param>
/// <param name="TotalCredit">The total credit.</param>
/// <param name="Balanced">Whether the entry balances.</param>
public sealed record PortfolioAccountingDto(
    string Description,
    DateOnly Date,
    IReadOnlyList<PortfolioAccountingLineDto> Lines,
    decimal TotalDebit,
    decimal TotalCredit,
    bool Balanced);
