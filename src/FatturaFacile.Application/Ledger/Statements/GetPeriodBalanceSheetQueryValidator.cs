// <copyright file="GetPeriodBalanceSheetQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Validates <see cref="GetPeriodBalanceSheetQuery"/> with the rules of the period statements.
/// </summary>
public sealed class GetPeriodBalanceSheetQueryValidator : PeriodStatementValidator<GetPeriodBalanceSheetQuery>;
