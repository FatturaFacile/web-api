// <copyright file="SbcRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Linq.Expressions;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext;

/// <summary>
/// The Laravel validation rules that the sales bounded context form requests use (required, max, size, in, email, min and max
/// on numbers, rules on list items), written once with the Laravel messages and the snake_case field keys.
/// </summary>
public static class SbcRules
{
    /// <summary>
    /// Requires a text of at most <paramref name="max"/> characters.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The text of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="max">The maximum length.</param>
    public static void RequiredText<T>(this AbstractValidator<T> validator, Expression<Func<T, string?>> selector, string field, int max)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(selector)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(Required(field))
            .MaximumLength(max)
            .WithMessage(TooLong(field, max))
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Accepts an absent text of at most <paramref name="max"/> characters.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The text of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="max">The maximum length.</param>
    public static void OptionalText<T>(this AbstractValidator<T> validator, Expression<Func<T, string?>> selector, string field, int max)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(selector)
            .MaximumLength(max)
            .WithMessage(TooLong(field, max))
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Requires a text of exactly <paramref name="size"/> characters.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The text of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="size">The length.</param>
    public static void RequiredExactText<T>(this AbstractValidator<T> validator, Expression<Func<T, string?>> selector, string field, int size)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(selector)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(Required(field))
            .Length(size)
            .WithMessage(ExactSize(field, size))
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Accepts an absent text of exactly <paramref name="size"/> characters.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The text of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="size">The length.</param>
    public static void OptionalExactText<T>(this AbstractValidator<T> validator, Expression<Func<T, string?>> selector, string field, int size)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(selector)
            .Length(size)
            .WithMessage(ExactSize(field, size))
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Requires one of the accepted codes.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The code of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="accepted">The accepted codes.</param>
    public static void RequiredChoice<T>(this AbstractValidator<T> validator, Expression<Func<T, string?>> selector, string field, IReadOnlyCollection<string> accepted)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(accepted);
        _ = validator.RuleFor(selector)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(Required(field))
            .Must(value => value is not null && accepted.Contains(value, StringComparer.Ordinal))
            .WithMessage(Selected(field))
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Accepts an absent code or one of the accepted codes.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The code of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="accepted">The accepted codes.</param>
    public static void OptionalChoice<T>(this AbstractValidator<T> validator, Expression<Func<T, string?>> selector, string field, IReadOnlyCollection<string> accepted)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(accepted);
        _ = validator.RuleFor(selector)
            .Must(value => value is null || accepted.Contains(value, StringComparer.Ordinal))
            .WithMessage(Selected(field))
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Requires an e-mail address of at most <paramref name="max"/> characters.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The address of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="max">The maximum length.</param>
    public static void RequiredEmail<T>(this AbstractValidator<T> validator, Expression<Func<T, string?>> selector, string field, int max)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(selector)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(Required(field))
            .EmailAddress()
            .WithMessage(Email(field))
            .MaximumLength(max)
            .WithMessage(TooLong(field, max))
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Accepts an absent e-mail address of at most <paramref name="max"/> characters.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The address of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="max">The maximum length.</param>
    public static void OptionalEmail<T>(this AbstractValidator<T> validator, Expression<Func<T, string?>> selector, string field, int max)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(selector)
            .Cascade(CascadeMode.Stop)
            .EmailAddress()
            .WithMessage(Email(field))
            .MaximumLength(max)
            .WithMessage(TooLong(field, max))
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Requires a number, optionally bounded.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The number of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="min">The smallest accepted value, if any.</param>
    /// <param name="max">The largest accepted value, if any.</param>
    public static void RequiredNumber<T>(this AbstractValidator<T> validator, Expression<Func<T, decimal?>> selector, string field, decimal? min, decimal? max)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(selector)
            .NotNull()
            .WithMessage(Required(field))
            .OverridePropertyName(field);
        OptionalNumber(validator, selector, field, min, max);
    }

    /// <summary>
    /// Accepts an absent number, optionally bounded.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The number of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="min">The smallest accepted value, if any.</param>
    /// <param name="max">The largest accepted value, if any.</param>
    public static void OptionalNumber<T>(this AbstractValidator<T> validator, Expression<Func<T, decimal?>> selector, string field, decimal? min, decimal? max)
    {
        ArgumentNullException.ThrowIfNull(validator);
        if (min is { } lowest)
        {
            _ = validator.RuleFor(selector)
                .GreaterThanOrEqualTo(lowest)
                .WithMessage(AtLeast(field, lowest.ToString(CultureInfo.InvariantCulture)))
                .OverridePropertyName(field);
        }

        if (max is { } highest)
        {
            _ = validator.RuleFor(selector)
                .LessThanOrEqualTo(highest)
                .WithMessage(AtMost(field, highest.ToString(CultureInfo.InvariantCulture)))
                .OverridePropertyName(field);
        }
    }

    /// <summary>
    /// Requires a whole number, optionally bounded.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The number of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="min">The smallest accepted value, if any.</param>
    /// <param name="max">The largest accepted value, if any.</param>
    public static void RequiredInteger<T>(this AbstractValidator<T> validator, Expression<Func<T, int?>> selector, string field, int? min, int? max)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(selector)
            .NotNull()
            .WithMessage(Required(field))
            .OverridePropertyName(field);
        OptionalInteger(validator, selector, field, min, max);
    }

    /// <summary>
    /// Accepts an absent whole number, optionally bounded.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The number of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="min">The smallest accepted value, if any.</param>
    /// <param name="max">The largest accepted value, if any.</param>
    public static void OptionalInteger<T>(this AbstractValidator<T> validator, Expression<Func<T, int?>> selector, string field, int? min, int? max)
    {
        ArgumentNullException.ThrowIfNull(validator);
        if (min is { } lowest)
        {
            _ = validator.RuleFor(selector)
                .GreaterThanOrEqualTo(lowest)
                .WithMessage(AtLeast(field, lowest.ToString(CultureInfo.InvariantCulture)))
                .OverridePropertyName(field);
        }

        if (max is { } highest)
        {
            _ = validator.RuleFor(selector)
                .LessThanOrEqualTo(highest)
                .WithMessage(AtMost(field, highest.ToString(CultureInfo.InvariantCulture)))
                .OverridePropertyName(field);
        }
    }

    /// <summary>
    /// Limits the length of every text of a list.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The texts of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="max">The maximum length of an item.</param>
    public static void TextItems<T>(this AbstractValidator<T> validator, Expression<Func<T, IReadOnlyList<string>?>> selector, string field, int max)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(selector).Custom((items, context) =>
        {
            for (var index = 0; index < (items?.Count ?? 0); index++)
            {
                if (items![index].Length > max)
                {
                    var key = Indexed(field, index);
                    context.AddFailure(key, TooLong(key, max));
                }
            }
        });
    }

    /// <summary>
    /// Bounds every number of a list.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The numbers of the command.</param>
    /// <param name="field">The request field.</param>
    /// <param name="min">The smallest accepted value.</param>
    /// <param name="max">The largest accepted value.</param>
    public static void NumberItems<T>(this AbstractValidator<T> validator, Expression<Func<T, IReadOnlyList<decimal>?>> selector, string field, decimal min, decimal max)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(selector).Custom((items, context) =>
        {
            for (var index = 0; index < (items?.Count ?? 0); index++)
            {
                var key = Indexed(field, index);
                if (items![index] < min)
                {
                    context.AddFailure(key, AtLeast(key, min.ToString(CultureInfo.InvariantCulture)));
                }
                else if (items[index] > max)
                {
                    context.AddFailure(key, AtMost(key, max.ToString(CultureInfo.InvariantCulture)));
                }
            }
        });
    }

    /// <summary>
    /// Builds the message of a missing field.
    /// </summary>
    /// <param name="field">The request field.</param>
    /// <returns>The message.</returns>
    public static string Required(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return $"The {Label(field)} field is required.";
    }

    /// <summary>
    /// Builds the message of a number below its minimum.
    /// </summary>
    /// <param name="field">The request field.</param>
    /// <param name="min">The minimum.</param>
    /// <returns>The message.</returns>
    public static string AtLeast(string field, string min)
    {
        ArgumentNullException.ThrowIfNull(field);
        return $"The {Label(field)} field must be at least {min}.";
    }

    /// <summary>
    /// Builds the message of a number above its maximum.
    /// </summary>
    /// <param name="field">The request field.</param>
    /// <param name="max">The maximum.</param>
    /// <returns>The message.</returns>
    public static string AtMost(string field, string max)
    {
        ArgumentNullException.ThrowIfNull(field);
        return $"The {Label(field)} field must not be greater than {max}.";
    }

    /// <summary>
    /// Builds the message of a text longer than its maximum.
    /// </summary>
    /// <param name="field">The request field.</param>
    /// <param name="max">The maximum length.</param>
    /// <returns>The message.</returns>
    public static string TooLong(string field, int max)
    {
        ArgumentNullException.ThrowIfNull(field);
        return $"The {Label(field)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.";
    }

    /// <summary>
    /// Builds the message of a text that is not of the exact length.
    /// </summary>
    /// <param name="field">The request field.</param>
    /// <param name="size">The length.</param>
    /// <returns>The message.</returns>
    public static string ExactSize(string field, int size)
    {
        ArgumentNullException.ThrowIfNull(field);
        return $"The {Label(field)} field must be {size.ToString(CultureInfo.InvariantCulture)} characters.";
    }

    /// <summary>
    /// Builds the message of a code that is not accepted.
    /// </summary>
    /// <param name="field">The request field.</param>
    /// <returns>The message.</returns>
    public static string Selected(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return $"The selected {Label(field)} is invalid.";
    }

    /// <summary>
    /// Builds the message of an invalid e-mail address.
    /// </summary>
    /// <param name="field">The request field.</param>
    /// <returns>The message.</returns>
    public static string Email(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return $"The {Label(field)} field must be a valid email address.";
    }

    /// <summary>
    /// Builds the key of an item of a list field, such as "lines.0".
    /// </summary>
    /// <param name="field">The request field.</param>
    /// <param name="index">The zero-based index of the item.</param>
    /// <returns>The key.</returns>
    public static string Indexed(string field, int index) => field + "." + index.ToString(CultureInfo.InvariantCulture);

    private static string Label(string field) => field.Replace('_', ' ');
}
