// <copyright file="MultiBranchChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Enums;
using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Field rules of the validators of the module; the failures use the request field names.</summary>
public static class MultiBranchChecks
{
    /// <summary>Gets the branch type codes.</summary>
    public static IReadOnlyList<string> BranchTypes { get; } = [.. Enum.GetValues<BranchType>().Select(BranchTypeCodes.ToCode)];

    /// <summary>Checks a text: present when the record is created, never null when sent, and not too long.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The value.</param>
    /// <param name="maximum">The maximum length.</param>
    /// <param name="creating">Whether the record is created.</param>
    public static void Required<T>(ValidationContext<T> context, string field, Optional<string?> value, int maximum, bool creating)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if ((creating || value.HasValue) && !value.IsFilled())
        {
            context.AddFailure(field, $"The {Label(field)} field is required.");
            return;
        }

        Length(context, field, value.Value, maximum);
    }

    /// <summary>Checks the length of an optional text.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The value.</param>
    /// <param name="maximum">The maximum length.</param>
    public static void Length<T>(ValidationContext<T> context, string field, string? value, int maximum)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value?.Length > maximum)
        {
            context.AddFailure(field, $"The {Label(field)} field must not be greater than {maximum.ToString(System.Globalization.CultureInfo.InvariantCulture)} characters.");
        }
    }

    /// <summary>Checks that an optional text is one of the accepted values.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The value.</param>
    /// <param name="accepted">The accepted values.</param>
    public static void OneOf<T>(ValidationContext<T> context, string field, string? value, IReadOnlyList<string> accepted)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value is not null && !accepted.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(field, $"The selected {Label(field)} is invalid.");
        }
    }

    /// <summary>Checks that a code holds only letters, digits, dots, underscores and hyphens.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The value.</param>
    public static void Code<T>(ValidationContext<T> context, string field, string? value)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (!string.IsNullOrEmpty(value) && !value.All(static c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-'))
        {
            context.AddFailure(field, $"The {Label(field)} field format is invalid.");
        }
    }

    private static string Label(string field) => field.Replace('_', ' ');
}
