// <copyright file="PagoPaIngestRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PagoPa;

/// <summary>The rules the payloads of receipts and flows of the settlement have to meet.</summary>
public static class PagoPaIngestRules
{
    /// <summary>The longest payload, in characters: a file of 5120 kilobytes.</summary>
    public const int PayloadMaxLength = 5 * 1024 * 1024;

    /// <summary>Checks the fields every payload has.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="configId">The configuration.</param>
    /// <param name="format">The format.</param>
    /// <param name="payload">The payload.</param>
    public static void Check<T>(ValidationContext<T> context, Guid? configId, string? format, string? payload)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (configId is null)
        {
            context.AddFailure("config_id", "The config id field is required.");
        }

        if (format is not null && !string.Equals(format, PagoPaPayloadReader.Xml, StringComparison.Ordinal) && !string.Equals(format, PagoPaPayloadReader.Json, StringComparison.Ordinal))
        {
            context.AddFailure("format", "The selected format is invalid.");
        }

        if (string.IsNullOrWhiteSpace(payload))
        {
            context.AddFailure("payload", "The payload field is required when file is not present.");
        }
        else if (payload.Length > PayloadMaxLength)
        {
            context.AddFailure("payload", "The payload field is too large.");
        }
    }
}
