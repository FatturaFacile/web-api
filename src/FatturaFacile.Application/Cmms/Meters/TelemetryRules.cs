// <copyright file="TelemetryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Cmms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>The validation rules of a reading message.</summary>
public static class TelemetryRules
{
    /// <summary>Checks a message.</summary>
    /// <param name="failures">The collected failures.</param>
    /// <param name="message">The message.</param>
    /// <param name="prefix">The prefix of the field names.</param>
    public static void Check(ICollection<ValidationFailure> failures, TelemetryMessage message, string prefix)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (message.ReadingValue is null or < 0m or > 999_999_999_999m)
        {
            ContractRules.Add(failures, prefix + "reading_value", "The reading value field is required and must be a positive number.");
        }

        if (message.Source is { } source && !CmmsVocabulary.Sources.Contains(source, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, prefix + "source", "The selected source is invalid.");
        }

        Limit(failures, prefix + "asset_code", message.AssetCode, 60);
        Limit(failures, prefix + "barcode", message.Barcode, 100);
        Limit(failures, prefix + "external_ref", message.ExternalRef, 120);
        Limit(failures, prefix + "notes", message.Notes, 2000);
    }

    private static void Limit(ICollection<ValidationFailure> failures, string field, string? value, int length)
    {
        if (value?.Length > length)
        {
            ContractRules.Add(failures, field, string.Create(CultureInfo.InvariantCulture, $"The {field} field must not be greater than {length} characters."));
        }
    }
}
