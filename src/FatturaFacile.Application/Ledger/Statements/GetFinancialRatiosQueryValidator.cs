// <copyright file="GetFinancialRatiosQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Validates <see cref="GetFinancialRatiosQuery"/> with the rule of the year statements.
/// </summary>
public sealed class GetFinancialRatiosQueryValidator : YearStatementValidator<GetFinancialRatiosQuery>;
