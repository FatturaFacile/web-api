// <copyright file="FormulaTokenKind.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Formula;

/// <summary>The kinds of formula tokens.</summary>
public enum FormulaTokenKind
{
    /// <summary>A number literal.</summary>
    Number = 0,

    /// <summary>A quoted text.</summary>
    Text = 1,

    /// <summary>true, false or null.</summary>
    Literal = 2,

    /// <summary>A variable or function name.</summary>
    Identifier = 3,

    /// <summary>An operator or punctuation.</summary>
    Operator = 4,
}
