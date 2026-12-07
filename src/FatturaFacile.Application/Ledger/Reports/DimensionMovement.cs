// <copyright file="DimensionMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The debit and credit posted on the income statement accounts of one type for one value of an analysis dimension.
/// </summary>
/// <param name="DimensionId">The cost center, profit center or project.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
public sealed record DimensionMovement(Guid DimensionId, string AccountType, decimal Debit, decimal Credit);
