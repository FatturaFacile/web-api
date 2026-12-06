// <copyright file="StatementRowDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// What a statement scheme row says about itself, before it is placed in a scheme.
/// </summary>
/// <param name="Code">The code, unique in the scheme.</param>
/// <param name="Label">The label.</param>
/// <param name="RowType">The row type (see <see cref="StatementSchemeRules"/>).</param>
/// <param name="Sign">The sign (1 or -1), or <see langword="null"/> for the default.</param>
/// <param name="AccountPrefixes">The account prefixes of an "accounts" row.</param>
/// <param name="Formula">The operands of a "subtotal" row.</param>
public sealed record StatementRowDefinition(
    string Code,
    string Label,
    string RowType,
    int? Sign,
    IReadOnlyList<string> AccountPrefixes,
    IReadOnlyList<StatementFormulaOperand> Formula);
