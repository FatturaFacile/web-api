// <copyright file="InvariantCaseMethodTranslator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace FatturaFacile.Infrastructure.Persistence.InvariantCase;

/// <summary>
/// Translates <see cref="string.ToUpperInvariant"/> and <see cref="string.ToLowerInvariant"/> to the SQL "UPPER" and "LOWER"
/// functions, so the case-insensitive searches of the handlers run in the database on SQLite and PostgreSQL.
/// </summary>
/// <param name="sqlExpressionFactory">The SQL expression factory.</param>
internal sealed class InvariantCaseMethodTranslator(ISqlExpressionFactory sqlExpressionFactory) : IMethodCallTranslator
{
    private static readonly MethodInfo ToUpperMethod = typeof(string).GetMethod(nameof(string.ToUpperInvariant), Type.EmptyTypes)!;
    private static readonly MethodInfo ToUpperCultureMethod = typeof(string).GetMethod(nameof(string.ToUpper), [typeof(CultureInfo)])!;
    private static readonly MethodInfo ToLowerCultureMethod = typeof(string).GetMethod(nameof(string.ToLower), [typeof(CultureInfo)])!;
    private static readonly MethodInfo ToLowerMethod = typeof(string).GetMethod(nameof(string.ToLowerInvariant), Type.EmptyTypes)!;
    private static readonly MethodInfo ContainsMethod = typeof(string).GetMethod(nameof(string.Contains), [typeof(string), typeof(StringComparison)])!;
    private static readonly MethodInfo StartsWithMethod = typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string), typeof(StringComparison)])!;

    /// <inheritdoc />
    public SqlExpression? Translate(SqlExpression? instance, MethodInfo method, IReadOnlyList<SqlExpression> arguments, IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        ArgumentNullException.ThrowIfNull(method);
        if (instance is null)
        {
            return null;
        }

        if (method == ContainsMethod || method == StartsWithMethod)
        {
            return TranslateSearch(instance, arguments, prefixOnly: method == StartsWithMethod);
        }

        string? function = null;
        if (method == ToUpperMethod || method == ToUpperCultureMethod)
        {
            function = "UPPER";
        }
        else if (method == ToLowerMethod || method == ToLowerCultureMethod)
        {
            function = "LOWER";
        }

        return function is null
            ? null
            : sqlExpressionFactory.Function(function, [instance], nullable: true, argumentsPropagateNullability: [true], method.ReturnType, instance.TypeMapping);
    }

    private SqlExpression? TranslateSearch(SqlExpression instance, IReadOnlyList<SqlExpression> arguments, bool prefixOnly)
    {
        if (arguments[1] is not SqlConstantExpression { Value: StringComparison comparison }
            || comparison is not (StringComparison.Ordinal or StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var mapping = instance.TypeMapping;
        var text = instance;
        var term = arguments[0];
        if (comparison == StringComparison.OrdinalIgnoreCase)
        {
            text = Lower(text);
            term = Lower(term);
        }

        var escaped = Escape(Escape(Escape(term, "\\"), "%"), "_");
        var pattern = sqlExpressionFactory.Add(escaped, sqlExpressionFactory.Constant("%", mapping));
        if (!prefixOnly)
        {
            pattern = sqlExpressionFactory.Add(sqlExpressionFactory.Constant("%", mapping), pattern);
        }

        return sqlExpressionFactory.Like(text, pattern, sqlExpressionFactory.Constant("\\", mapping));
    }

    private SqlExpression Lower(SqlExpression value) =>
        sqlExpressionFactory.Function("LOWER", [value], nullable: true, argumentsPropagateNullability: [true], typeof(string), value.TypeMapping);

    private SqlExpression Escape(SqlExpression value, string character) =>
        sqlExpressionFactory.Function(
            "REPLACE",
            [value, sqlExpressionFactory.Constant(character, value.TypeMapping), sqlExpressionFactory.Constant("\\" + character, value.TypeMapping)],
            nullable: true,
            argumentsPropagateNullability: [true, false, false],
            typeof(string),
            value.TypeMapping);
}
