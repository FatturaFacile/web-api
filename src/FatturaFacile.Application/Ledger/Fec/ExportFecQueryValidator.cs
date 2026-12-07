// <copyright file="ExportFecQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;

namespace FatturaFacile.Application.Ledger.Fec;

/// <summary>
/// Validates <see cref="ExportFecQuery"/>: the fiscal year is required (an unknown one answers 404).
/// </summary>
public sealed class ExportFecQueryValidator : YearStatementValidator<ExportFecQuery>;
