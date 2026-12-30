// <copyright file="ParameterReplacer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Rebinds the parameter of an expression, to combine predicates.</summary>
/// <param name="from">The parameter replaced.</param>
/// <param name="to">The parameter used instead.</param>
internal sealed class ParameterReplacer(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
{
    /// <inheritdoc/>
    protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : node;
}
