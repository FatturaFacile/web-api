// <copyright file="MigrationGlBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>The balance of the opening entries.</summary>
/// <param name="HasOpeningBalances">Whether there are opening rows.</param>
/// <param name="TotalDebit">The debits.</param>
/// <param name="TotalCredit">The credits.</param>
/// <param name="Difference">Debits minus credits.</param>
/// <param name="IsBalanced">Whether both agree.</param>
public sealed record MigrationGlBalance(bool HasOpeningBalances, decimal TotalDebit, decimal TotalCredit, decimal Difference, bool IsBalanced);
