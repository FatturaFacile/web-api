// <copyright file="CustomFieldListSearch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq.Expressions;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CustomFields;

/// <summary>
/// Filters and sorts a list by custom fields. Only the keys of active definitions are used, the operators come from a
/// closed list and every value is a query parameter: no text of the request reaches the SQL.
/// </summary>
/// <param name="layouts">The active definitions.</param>
/// <param name="values">The stored values.</param>
[SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL by EF Core.")]
[SuppressMessage("Globalization", "CA1307:Specify StringComparison for clarity", Justification = "The expression is translated to SQL by EF Core.")]
[SuppressMessage("Globalization", "CA1309:Use ordinal string comparison", Justification = "The expression is translated to SQL by EF Core.")]
[SuppressMessage("Globalization", "CA1310:Specify StringComparison for correctness", Justification = "The expression is translated to SQL by EF Core.")]
[SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL by EF Core.")]
[SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL by EF Core.")]
[SuppressMessage("Usage", "MA0006:Use string.Equals", Justification = "The expression is translated to SQL by EF Core.")]
[SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL by EF Core.")]
[SuppressMessage("Usage", "MA0074:Avoid implicit culture-sensitive methods", Justification = "The expression is translated to SQL by EF Core.")]
[SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
[SuppressMessage("Major Bug", "S1244:Floating point numbers should not be tested for equality", Justification = "A stored value is compared with the value the user typed.")]
public sealed class CustomFieldListSearch(CustomFieldLayouts layouts, IRepository<CustomFieldValue> values)
{
    private const int MaxConditions = 20;
    private const int MaxItems = 50;

    /// <summary>Applies the filters and the sort to a list.</summary>
    /// <typeparam name="T">The record type.</typeparam>
    /// <param name="entity">The entity of the list.</param>
    /// <param name="query">The list, in its default order.</param>
    /// <param name="cf">The parameters, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The same query without parameters.</returns>
    public Task<IQueryable<T>> ApplyAsync<T>(string entity, IQueryable<T> query, CustomFieldListQuery? cf, CancellationToken cancellationToken)
        where T : class, IEntity
    {
        ArgumentNullException.ThrowIfNull(query);
        return cf is { IsEmpty: false } ? ApplyCoreAsync(entity, query, cf, cancellationToken) : Task.FromResult(query);
    }

    private static bool IsNumeric(CustomFieldDefinition definition) =>
        string.Equals(definition.Type, CustomFieldTypes.Number, StringComparison.Ordinal)
        || string.Equals(definition.Type, CustomFieldTypes.Formula, StringComparison.Ordinal);

    private static bool TryNumber(string text, out double number) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number) && double.IsFinite(number);

    private static Expression<Func<CustomFieldValue, bool>> AnyOfItems(IReadOnlyList<string> items)
    {
        var row = Expression.Parameter(typeof(CustomFieldValue), "v");
        Expression body = Expression.Constant(value: false);
        foreach (var item in items)
        {
            var token = "\n" + item + "\n";
            Expression<Func<CustomFieldValue, bool>> one = v => v.TextValue!.Contains(token);
            body = Expression.OrElse(body, new ParameterReplacer(one.Parameters[0], row).Visit(one.Body));
        }

        return Expression.Lambda<Func<CustomFieldValue, bool>>(body, row);
    }

    private static Expression<Func<CustomFieldValue, bool>>? Predicate(CustomFieldDefinition definition, string op, string value)
    {
        var multiple = string.Equals(definition.Type, CustomFieldTypes.Multiselect, StringComparison.Ordinal);
        if (string.Equals(op, "in", StringComparison.Ordinal))
        {
            return InPredicate(definition, multiple, [.. value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Take(MaxItems)]);
        }

        if (multiple)
        {
            return AnyOfItems([value]);
        }

        if (string.Equals(op, "like", StringComparison.Ordinal) || string.Equals(op, "contains", StringComparison.Ordinal))
        {
            var needle = value.ToLowerInvariant();
            return v => v.TextValue!.ToLower().Contains(needle);
        }

        return string.Equals(definition.Type, CustomFieldTypes.Boolean, StringComparison.Ordinal)
            ? BooleanPredicate(op, value)
            : ScalarPredicate(definition, op, value);
    }

    private static Expression<Func<CustomFieldValue, bool>>? ScalarPredicate(CustomFieldDefinition definition, string op, string value) =>
        IsNumeric(definition) ? TypedNumberPredicate(op, value) : TextPredicate(op, value);

    private static Expression<Func<CustomFieldValue, bool>>? TypedNumberPredicate(string op, string value) =>
        TryNumber(value, out var number) ? NumberPredicate(op, number) : null;

    private static Expression<Func<CustomFieldValue, bool>>? InPredicate(CustomFieldDefinition definition, bool multiple, List<string> items)
    {
        if (items.Count == 0)
        {
            return null;
        }

        if (multiple)
        {
            return AnyOfItems(items);
        }

        if (IsNumeric(definition))
        {
            var numbers = items.Where(i => TryNumber(i, out _)).Select(i => (double?)double.Parse(i, CultureInfo.InvariantCulture)).ToList();
            return v => numbers.Contains(v.NumberValue);
        }

        return v => items.Contains(v.TextValue!);
    }

    private static Expression<Func<CustomFieldValue, bool>>? BooleanPredicate(string op, string value)
    {
        double? expected = value.ToUpperInvariant() switch
        {
            "1" or "TRUE" or "ON" or "YES" => 1d,
            "0" or "FALSE" or "OFF" or "NO" => 0d,
            _ => null,
        };
        var comparison = string.Equals(op, "neq", StringComparison.Ordinal) ? "neq" : "eq";
        return expected is { } flag ? NumberPredicate(comparison, flag) : null;
    }

    private static Expression<Func<CustomFieldValue, bool>> NumberPredicate(string op, double number) => op switch
    {
        "neq" => v => v.NumberValue != number,
        "gt" => v => v.NumberValue > number,
        "gte" => v => v.NumberValue >= number,
        "lt" => v => v.NumberValue < number,
        "lte" => v => v.NumberValue <= number,
        _ => v => v.NumberValue == number,
    };

    private static Expression<Func<CustomFieldValue, bool>> TextPredicate(string op, string value) => op switch
    {
        "neq" => v => v.TextValue != value,
        "gt" => v => string.Compare(v.TextValue, value) > 0,
        "gte" => v => string.Compare(v.TextValue, value) >= 0,
        "lt" => v => string.Compare(v.TextValue, value) < 0,
        "lte" => v => string.Compare(v.TextValue, value) <= 0,
        _ => v => v.TextValue == value,
    };

    private static IQueryable<T> Filter<T>(IQueryable<T> query, IQueryable<CustomFieldValue> rows, CustomFieldDefinition definition, CustomFieldListCondition condition)
        where T : class, IEntity
    {
        if (string.Equals(condition.Operator, "empty", StringComparison.Ordinal))
        {
            return query.Where(r => !rows.Any(v => v.RecordId == r.Id));
        }

        if (!string.Equals(condition.Operator, "not_empty", StringComparison.Ordinal))
        {
            if (Predicate(definition, condition.Operator, condition.Value) is not { } predicate)
            {
                return query;
            }

            rows = rows.Where(predicate);
        }

        return query.Where(r => rows.Any(v => v.RecordId == r.Id));
    }

    private static IQueryable<T> Order<T>(IQueryable<T> query, IQueryable<CustomFieldValue> rows, bool numeric, bool descending)
        where T : class, IEntity
    {
        // Records without a value come last on every database.
        var present = query.OrderBy(r => !rows.Any(v => v.RecordId == r.Id));
        if (numeric)
        {
            Expression<Func<T, double?>> number = r => rows.Where(v => v.RecordId == r.Id).Select(v => v.NumberValue).FirstOrDefault();
            return (descending ? present.ThenByDescending(number) : present.ThenBy(number)).ThenBy(r => r.Id);
        }

        Expression<Func<T, string?>> text = r => rows.Where(v => v.RecordId == r.Id).Select(v => v.TextValue).FirstOrDefault();
        return (descending ? present.ThenByDescending(text) : present.ThenBy(text)).ThenBy(r => r.Id);
    }

    private async Task<IQueryable<T>> ApplyCoreAsync<T>(string entity, IQueryable<T> query, CustomFieldListQuery cf, CancellationToken cancellationToken)
        where T : class, IEntity
    {
        var definitions = (await layouts.ActiveAsync(entity, cancellationToken).ConfigureAwait(false))
            .ToDictionary(d => d.Key, StringComparer.Ordinal);
        foreach (var condition in cf.Conditions.Take(MaxConditions))
        {
            if (definitions.TryGetValue(condition.Key, out var definition))
            {
                query = Filter(query, Rows(entity, definition.Key), definition, condition);
            }
        }

        return cf.Sort is { } sort && definitions.TryGetValue(sort.TrimStart('-'), out var sorted)
            ? Order(query, Rows(entity, sorted.Key), IsNumeric(sorted), sort.StartsWith('-'))
            : query;
    }

    private IQueryable<CustomFieldValue> Rows(string entity, string key) =>
        values.Query().Where(v => v.EntityType == entity && v.FieldKey == key);
}
