// <copyright file="GetCashFlowStatementQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Validates <see cref="GetCashFlowStatementQuery"/> with the rule of the year statements.
/// </summary>
public sealed class GetCashFlowStatementQueryValidator : YearStatementValidator<GetCashFlowStatementQuery>;
