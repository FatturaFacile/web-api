// <copyright file="FormulaNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>A node of a parsed formula.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="Text">The number, the reference, the operator or the function.</param>
/// <param name="Arguments">The operands.</param>
public sealed record FormulaNode(FormulaNodeKind Kind, string Text, IReadOnlyList<FormulaNode> Arguments);
