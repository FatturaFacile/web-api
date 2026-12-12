// <copyright file="InventoryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Linq.Expressions;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The validation rules the inventory requests share, with the messages of the legacy form requests.
/// </summary>
public static class InventoryRules
{
    /// <summary>
    /// Gets the label of a field as the legacy validation messages write it ("stock_item_id" becomes "stock item id").
    /// </summary>
    /// <param name="name">The field name.</param>
    /// <returns>The label.</returns>
    public static string Label(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return name.Replace('_', ' ');
    }

    /// <summary>
    /// The field must be present and not null.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="value">The value.</param>
    /// <param name="name">The field name.</param>
    public static void Required<T, TValue>(this AbstractValidator<T> validator, Expression<Func<T, TValue>> value, string name)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(value).NotNull().WithMessage($"The {Label(name)} field is required.").OverridePropertyName(name);
    }

    /// <summary>
    /// The field, when it is not null, must be a number between two limits.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="value">The value.</param>
    /// <param name="name">The field name.</param>
    /// <param name="min">The smallest value; the rule is exclusive when <paramref name="exclusiveMin"/> is set.</param>
    /// <param name="max">The largest value; the rule is exclusive when <paramref name="exclusiveMax"/> is set.</param>
    /// <param name="exclusiveMin">Whether the lower limit is excluded.</param>
    /// <param name="exclusiveMax">Whether the upper limit is excluded.</param>
    public static void Between<T>(this AbstractValidator<T> validator, Expression<Func<T, decimal?>> value, string name, decimal? min, decimal? max, bool exclusiveMin = false, bool exclusiveMax = false)
    {
        ArgumentNullException.ThrowIfNull(validator);
        var label = Label(name);
        _ = validator.RuleFor(value)
            .Must(v => v is null || min is null || (exclusiveMin ? v > min : v >= min))
            .WithMessage(exclusiveMin
                ? $"The {label} field must be greater than {min?.ToString(CultureInfo.InvariantCulture)}."
                : $"The {label} field must be at least {min?.ToString(CultureInfo.InvariantCulture)}.")
            .OverridePropertyName(name);
        _ = validator.RuleFor(value)
            .Must(v => v is null || max is null || (exclusiveMax ? v < max : v <= max))
            .WithMessage(exclusiveMax
                ? $"The {label} field must be less than {max?.ToString(CultureInfo.InvariantCulture)}."
                : $"The {label} field must not be greater than {max?.ToString(CultureInfo.InvariantCulture)}.")
            .OverridePropertyName(name);
    }

    /// <summary>
    /// The field, when it is not null, must be a whole number between two limits.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="value">The value.</param>
    /// <param name="name">The field name.</param>
    /// <param name="min">The smallest value.</param>
    /// <param name="max">The largest value.</param>
    public static void BetweenInt<T>(this AbstractValidator<T> validator, Expression<Func<T, int?>> value, string name, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(validator);
        var label = Label(name);
        _ = validator.RuleFor(value)
            .Must(v => v is null || v >= min)
            .WithMessage($"The {label} field must be at least {min.ToString(CultureInfo.InvariantCulture)}.")
            .OverridePropertyName(name);
        _ = validator.RuleFor(value)
            .Must(v => v is null || v <= max)
            .WithMessage($"The {label} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)}.")
            .OverridePropertyName(name);
    }

    /// <summary>
    /// The field must be missing or null (the legacy "prohibited" rule).
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="value">The value.</param>
    /// <param name="name">The field name.</param>
    public static void Prohibited<T, TValue>(this AbstractValidator<T> validator, Expression<Func<T, TValue>> value, string name)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(value).Null().WithMessage($"The {Label(name)} field is prohibited.").OverridePropertyName(name);
    }

    /// <summary>
    /// The field, when it is not null, must be at most a number of characters.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="value">The value.</param>
    /// <param name="name">The field name.</param>
    /// <param name="max">The longest value.</param>
    public static void MaxLength<T>(this AbstractValidator<T> validator, Expression<Func<T, string?>> value, string name, int max)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(value)
            .Must(v => v is null || v.Length <= max)
            .WithMessage($"The {Label(name)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName(name);
    }

    /// <summary>
    /// The field, when it is not null, must be at least a number of characters.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="value">The value.</param>
    /// <param name="name">The field name.</param>
    /// <param name="min">The shortest value.</param>
    public static void MinLength<T>(this AbstractValidator<T> validator, Expression<Func<T, string?>> value, string name, int min)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(value)
            .Must(v => v is null || v.Length >= min)
            .WithMessage($"The {Label(name)} field must be at least {min.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName(name);
    }

    /// <summary>
    /// The field, when it is not null, must be one of a list of values.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="value">The value.</param>
    /// <param name="name">The field name.</param>
    /// <param name="allowed">The allowed values.</param>
    public static void OneOf<T>(this AbstractValidator<T> validator, Expression<Func<T, string?>> value, string name, IReadOnlyCollection<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(allowed);
        _ = validator.RuleFor(value)
            .Must(v => v is null || allowed.Contains(v, StringComparer.Ordinal))
            .WithMessage($"The selected {Label(name)} is invalid.")
            .OverridePropertyName(name);
    }

    /// <summary>
    /// The field, when it is not null, must name a record of the repository (the legacy tenant-scoped "exists" rule; the
    /// repository only sees the records of the active tenant).
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="value">The identifier.</param>
    /// <param name="name">The field name.</param>
    /// <param name="repository">The repository.</param>
    public static void Exists<T, TEntity>(this AbstractValidator<T> validator, Expression<Func<T, Guid?>> value, string name, IRepository<TEntity> repository)
        where TEntity : class, FatturaFacile.Domain.Primitives.IEntity
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(repository);
        _ = validator.RuleFor(value)
            .MustAsync(async (id, ct) => id is null || await repository.AnyAsync(e => e.Id == id.Value, ct).ConfigureAwait(false))
            .WithMessage($"The selected {Label(name)} is invalid.")
            .OverridePropertyName(name);
    }
}
