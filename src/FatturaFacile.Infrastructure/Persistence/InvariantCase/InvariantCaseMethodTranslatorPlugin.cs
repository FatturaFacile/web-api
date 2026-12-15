// <copyright file="InvariantCaseMethodTranslatorPlugin.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.EntityFrameworkCore.Query;

namespace FatturaFacile.Infrastructure.Persistence.InvariantCase;

/// <summary>
/// Plugs <see cref="InvariantCaseMethodTranslator"/> into the query pipeline.
/// </summary>
/// <param name="sqlExpressionFactory">The SQL expression factory.</param>
internal sealed class InvariantCaseMethodTranslatorPlugin(ISqlExpressionFactory sqlExpressionFactory) : IMethodCallTranslatorPlugin
{
    /// <inheritdoc />
    public IEnumerable<IMethodCallTranslator> Translators { get; } = [new InvariantCaseMethodTranslator(sqlExpressionFactory)];
}
