// <copyright file="AttCorrectionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation.Results;

namespace FatturaFacile.Application.Attendance;

/// <summary>The shared rules of the correction requests and the manual entries.</summary>
public static class AttCorrectionRules
{
    /// <summary>Gets the events a correction can ask for: a punch or the daily duration.</summary>
    public static IReadOnlyList<string> EventTypes { get; } = [.. AttPunchKinds.All, AttCorrection.SimplifiedDailyEntry];

    /// <summary>Checks an instant sent as text.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="required">Whether the field must be sent.</param>
    public static void CheckInstant(ICollection<ValidationFailure> failures, string field, Optional<string?> value, bool required)
    {
        ArgumentNullException.ThrowIfNull(failures);
        var text = value.Or(fallback: null);
        if (string.IsNullOrWhiteSpace(text))
        {
            if (required)
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
            }

            return;
        }

        if (!TimeClock.TryParse(text, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid date.");
        }
    }
}
