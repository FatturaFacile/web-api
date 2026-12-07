// <copyright file="GetPeriodIncomeStatementQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Validates <see cref="GetPeriodIncomeStatementQuery"/> with the rules of the period statements.
/// </summary>
public sealed class GetPeriodIncomeStatementQueryValidator : PeriodStatementValidator<GetPeriodIncomeStatementQuery>;
