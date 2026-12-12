// <copyright file="PortfolioAccountingLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>A line of an entry as the accountant will see it.</summary>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="DebitAmount">The debit.</param>
/// <param name="CreditAmount">The credit.</param>
/// <param name="Description">The description.</param>
public sealed record PortfolioAccountingLineDto(string AccountCode, string AccountName, decimal DebitAmount, decimal CreditAmount, string Description);
