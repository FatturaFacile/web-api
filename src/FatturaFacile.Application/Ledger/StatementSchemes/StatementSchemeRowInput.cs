// <copyright file="StatementSchemeRowInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.StatementSchemes;

/// <summary>
/// A row of a new statement scheme as the request states it.
/// </summary>
/// <param name="Code">The row code, unique in the scheme.</param>
/// <param name="Label">The label.</param>
/// <param name="RowType">The row type: "heading", "accounts" or "subtotal".</param>
/// <param name="Sign">The sign (1 or -1), or <see langword="null"/> for 1.</param>
/// <param name="AccountPrefixes">The account prefixes of an "accounts" row.</param>
/// <param name="Formula">The operands of a "subtotal" row.</param>
public sealed record StatementSchemeRowInput(
    string? Code,
    string? Label,
    string? RowType,
    int? Sign,
    IReadOnlyList<string>? AccountPrefixes,
    IReadOnlyList<StatementFormulaOperandInput>? Formula);
