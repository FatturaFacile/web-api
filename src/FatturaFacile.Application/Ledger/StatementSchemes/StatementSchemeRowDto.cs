// <copyright file="StatementSchemeRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.StatementSchemes;

/// <summary>
/// A row of a statement scheme as the API shows it (Laravel "StatementSchemeResource").
/// </summary>
/// <param name="Code">The row code.</param>
/// <param name="Label">The label.</param>
/// <param name="RowType">The row type.</param>
/// <param name="Sign">The sign: 1 or -1.</param>
/// <param name="AccountPrefixes">The account prefixes.</param>
/// <param name="Formula">The formula operands.</param>
public sealed record StatementSchemeRowDto(
    string Code,
    string Label,
    string RowType,
    int Sign,
    IReadOnlyList<string> AccountPrefixes,
    IReadOnlyList<StatementFormulaOperand> Formula);
