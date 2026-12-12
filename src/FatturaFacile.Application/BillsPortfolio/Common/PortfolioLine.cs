// <copyright file="PortfolioLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// A line of a portfolio entry before the account is resolved.
/// </summary>
/// <param name="Account">"receivable", "payable", "bank" or a posting role.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
/// <param name="Description">The description.</param>
public sealed record PortfolioLine(string Account, decimal Debit, decimal Credit, string Description);
