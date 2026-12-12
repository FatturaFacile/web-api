// <copyright file="PortfolioAccountRole.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// A posting role of the portfolio with the ledger account it uses when the company chose none.
/// </summary>
/// <param name="Role">The role.</param>
/// <param name="Code">The account code.</param>
/// <param name="Name">The account name.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="NormalBalance">The normal balance.</param>
public sealed record PortfolioAccountRole(string Role, string Code, string Name, string AccountType, string NormalBalance);
