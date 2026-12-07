// <copyright file="GetComparativeStatementsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Validates <see cref="GetComparativeStatementsQuery"/> with the rule of the year statements.
/// </summary>
public sealed class GetComparativeStatementsQueryValidator : YearStatementValidator<GetComparativeStatementsQuery>;
