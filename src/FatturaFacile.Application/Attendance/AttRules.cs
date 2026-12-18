// <copyright file="AttRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validation shared by the attendance commands.</summary>
public static class AttRules
{
    /// <summary>Checks that a whole number sent is inside a range.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="min">The smallest value.</param>
    /// <param name="max">The greatest value.</param>
    public static void Range(ICollection<ValidationFailure> failures, string field, Optional<int?> value, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Or(fallback: null) is { } number && (number < min || number > max))
        {
            ContractRules.Add(failures, field, string.Create(CultureInfo.InvariantCulture, $"The {ContractRules.Label(field)} field must be between {min} and {max}."));
        }
    }
}
