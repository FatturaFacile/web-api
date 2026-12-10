// <copyright file="ClmValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// Helpers of the CLM validators: the form rules of the recurring contracts (worded like Laravel) plus the checks the CLM
/// forms need on top.
/// </summary>
public static class ClmValidation
{
    /// <summary>Runs a synchronous check that collects its failures.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="rules">The rules.</param>
    public static void Check<T>(this AbstractValidator<T> validator, Action<T, ICollection<ValidationFailure>> rules)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(rules);
        _ = validator.RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            rules(command, failures);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    /// <summary>Runs an asynchronous check that collects its failures.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="lookups">The check.</param>
    public static void CheckLookups<T>(this AbstractValidator<T> validator, Func<T, ICollection<ValidationFailure>, CancellationToken, Task> lookups)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(lookups);
        _ = validator.RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            await lookups(command, failures, cancellationToken).ConfigureAwait(false);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    /// <summary>Checks an optional date of a form against another one.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="earliest">The date the value must not precede.</param>
    /// <param name="earliestField">The name of that date's field.</param>
    public static void NotBefore(ICollection<ValidationFailure> failures, string field, DateOnly? value, DateOnly? earliest, string earliestField)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(earliestField);
        if (value is { } date && earliest is { } floor && date < floor)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a date after or equal to {ContractRules.Label(earliestField)}.");
        }
    }

    /// <summary>Checks a whole number against a range.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the field must be sent and filled.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value.</param>
    public static void Whole(ICollection<ValidationFailure> failures, string field, Optional<int?> value, Presence presence, int min, int max)
    {
        ContractRules.WholeNumber(failures, field, value, presence, min);
        if (value.Value is { } number && number > max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    /// <summary>Checks a text that must have an exact length.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the field must be sent and filled.</param>
    /// <param name="length">The length.</param>
    public static void ExactLength(ICollection<ValidationFailure> failures, string field, Optional<string?> value, Presence presence, int length)
    {
        ContractRules.Text(failures, field, value, presence, int.MaxValue);
        if (value.Value is { } text && text.Length != length)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be {length.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    /// <summary>Checks a list of identifiers sent as strings.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="values">The values.</param>
    public static void Uuids(ICollection<ValidationFailure> failures, string field, Optional<IReadOnlyList<string>?> values)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (values.Value is not { } list)
        {
            return;
        }

        for (var index = 0; index < list.Count; index++)
        {
            if (!Guid.TryParseExact(list[index], "D", out _))
            {
                var key = field + "." + index.ToString(CultureInfo.InvariantCulture);
                ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field must be a valid UUID.");
            }
        }
    }

    /// <summary>Parses identifiers that were validated as UUIDs.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The identifiers.</returns>
    public static IReadOnlyList<Guid> ParseUuids(IReadOnlyList<string>? values) =>
        values is null ? [] : [.. values.Select(Guid.Parse)];
}
