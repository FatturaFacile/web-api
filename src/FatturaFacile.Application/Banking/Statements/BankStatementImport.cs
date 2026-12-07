// <copyright file="BankStatementImport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// The outcome of importing a statement file.
/// </summary>
/// <param name="Statement">The stored statement.</param>
/// <param name="Duplicates">The number of movements skipped because they had been imported before.</param>
/// <param name="Reconciled">The number of movements the automatic reconciliation matched.</param>
public sealed record BankStatementImport(BankStatement Statement, int Duplicates, int Reconciled);
