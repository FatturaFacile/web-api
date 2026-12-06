// <copyright file="OptionalFieldValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Crm;

/// <summary>
/// Base class of the validators of commands whose fields are <see cref="Optional{T}"/> values: the rules of a field
/// run only when the field is present (partial update), the error key is the snake_case request field and the
/// messages follow the Laravel wording.
/// </summary>
/// <typeparam name="T">The command type.</typeparam>
public abstract class OptionalFieldValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Gets the display label of a request field ("company_name" becomes "company name").
    /// </summary>
    /// <param name="field">The request field.</param>
    /// <returns>The label.</returns>
    protected static string Label(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return field.Replace('_', ' ');
    }

    /// <summary>
    /// Limits the length of an optional text.
    /// </summary>
    /// <param name="get">The field accessor.</param>
    /// <param name="field">The request field.</param>
    /// <param name="max">The maximum length.</param>
    protected void Text(Func<T, Optional<string?>> get, string field, int max)
    {
        ArgumentNullException.ThrowIfNull(get);
        _ = RuleFor(c => get(c).Value)
            .MaximumLength(max)
            .WithMessage($"The {Label(field)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.")
            .When(c => get(c).HasValue)
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Requires a text when a condition holds and limits its length.
    /// </summary>
    /// <param name="get">The field accessor.</param>
    /// <param name="field">The request field.</param>
    /// <param name="max">The maximum length.</param>
    /// <param name="required">The condition that makes the field mandatory.</param>
    /// <param name="requiredMessage">The message of a missing value; the default is "The field is required.".</param>
    protected void RequiredText(Func<T, Optional<string?>> get, string field, int max, Func<T, bool> required, string? requiredMessage = null)
    {
        ArgumentNullException.ThrowIfNull(required);
        _ = RuleFor(c => get(c).Value)
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .WithMessage(requiredMessage ?? $"The {Label(field)} field is required.")
            .When(c => required(c))
            .OverridePropertyName(field);
        Text(get, field, max);
    }

    /// <summary>
    /// Restricts an optional text to a closed list; a null value is accepted.
    /// </summary>
    /// <param name="get">The field accessor.</param>
    /// <param name="field">The request field.</param>
    /// <param name="allowed">The accepted values (case-sensitive).</param>
    protected void Choice(Func<T, Optional<string?>> get, string field, IReadOnlyList<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(get);
        ArgumentNullException.ThrowIfNull(allowed);
        _ = RuleFor(c => get(c).Value)
            .Must(value => value is null || allowed.Contains(value, StringComparer.Ordinal))
            .WithMessage($"The selected {Label(field)} is invalid.")
            .When(c => get(c).HasValue)
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Restricts a mandatory text to a closed list: it is required on creation and, when supplied on update, cannot be null.
    /// </summary>
    /// <param name="get">The field accessor.</param>
    /// <param name="field">The request field.</param>
    /// <param name="allowed">The accepted values (case-sensitive).</param>
    /// <param name="isCreate">Whether the command creates the entity.</param>
    protected void RequiredChoice(Func<T, Optional<string?>> get, string field, IReadOnlyList<string> allowed, Func<T, bool> isCreate)
    {
        ArgumentNullException.ThrowIfNull(get);
        ArgumentNullException.ThrowIfNull(isCreate);
        _ = RuleFor(c => get(c).Value)
            .NotNull()
            .WithMessage($"The {Label(field)} field is required.")
            .When(c => isCreate(c) || get(c).HasValue)
            .OverridePropertyName(field);
        Choice(get, field, allowed);
    }

    /// <summary>
    /// Requires a valid e-mail address when a value is supplied.
    /// </summary>
    /// <param name="get">The field accessor.</param>
    /// <param name="field">The request field.</param>
    /// <param name="max">The maximum length.</param>
    protected void Email(Func<T, Optional<string?>> get, string field, int max)
    {
        ArgumentNullException.ThrowIfNull(get);
        _ = RuleFor(c => get(c).Value)
            .EmailAddress()
            .WithMessage($"The {Label(field)} field must be a valid email address.")
            .When(c => get(c).HasValue && get(c).Value is not null)
            .OverridePropertyName(field);
        Text(get, field, max);
    }

    /// <summary>
    /// Requires a number of at least a minimum when a value is supplied.
    /// </summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="get">The field accessor.</param>
    /// <param name="field">The request field.</param>
    /// <param name="minimum">The smallest accepted value.</param>
    protected void AtLeast<TNumber>(Func<T, Optional<TNumber?>> get, string field, TNumber minimum)
        where TNumber : struct, IComparable<TNumber>
    {
        ArgumentNullException.ThrowIfNull(get);
        _ = RuleFor(c => get(c).Value)
            .Must(value => value is null || value.Value.CompareTo(minimum) >= 0)
            .WithMessage($"The {Label(field)} field must be at least {Convert.ToString(minimum, CultureInfo.InvariantCulture)}.")
            .When(c => get(c).HasValue)
            .OverridePropertyName(field);
    }
}
