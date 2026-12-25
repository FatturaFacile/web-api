// <copyright file="FormulaNodeKind.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>The kinds of the nodes of a formula.</summary>
public enum FormulaNodeKind
{
    /// <summary>A number.</summary>
    Number = 0,

    /// <summary>A measure.</summary>
    Reference = 1,

    /// <summary>A change of sign.</summary>
    Negate = 2,

    /// <summary>An operation between two values.</summary>
    Binary = 3,

    /// <summary>A function.</summary>
    Call = 4,
}
