// <copyright file="VlmCallbackPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// What a lift gateway reports in a callback: the request, its new status and, optionally, the quantity handled and the error (the
/// Laravel "VlmCallbackRequest" rules). The body is read after its signature was checked.
/// </summary>
/// <param name="CorrelationId">The id of the request.</param>
/// <param name="Status">The new status.</param>
/// <param name="Quantity">The quantity handled at the bay.</param>
/// <param name="Error">What went wrong.</param>
/// <param name="RawJson">The body, kept as the last answer of the gateway.</param>
public sealed record VlmCallbackPayload(string CorrelationId, string Status, decimal? Quantity, string? Error, string RawJson)
{
    private const int ErrorMaxLength = 1000;

    /// <summary>Reads and checks a callback body.</summary>
    /// <param name="body">The raw body.</param>
    /// <param name="failures">Where the failures are added.</param>
    /// <returns>The payload, or null when the body is not valid.</returns>
    public static VlmCallbackPayload? Read(string body, ICollection<ValidationFailure> failures)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(failures);
        JsonElement root;
        try
        {
            using var document = JsonDocument.Parse(body);
            root = document.RootElement.Clone();
        }
        catch (JsonException)
        {
            return Invalid(failures);
        }

        if (root.ValueKind != JsonValueKind.Object)
        {
            return Invalid(failures);
        }

        var correlation = Text(failures, root, "correlation_id", required: true, VlmRequest.CorrelationIdMaxLength);
        var status = Text(failures, root, "status", required: true, maxLength: 20);
        if (status is not null && !WmsVlmRequestStatuses.Reportable.Contains(status, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, "status", "The selected status is invalid.");
        }

        var error = Text(failures, root, "error", required: false, ErrorMaxLength);
        var quantity = ReadQuantity(failures, root);
        return failures.Count == 0 ? new VlmCallbackPayload(correlation!, status!, quantity, error, root.GetRawText()) : null;
    }

    private static VlmCallbackPayload? Invalid(ICollection<ValidationFailure> failures)
    {
        ContractRules.Add(failures, "correlation_id", "The correlation id field is required.");
        ContractRules.Add(failures, "status", "The status field is required.");
        return null;
    }

    private static string? Text(ICollection<ValidationFailure> failures, JsonElement root, string field, bool required, int maxLength)
    {
        if (!root.TryGetProperty(field, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            if (required)
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
            }

            return null;
        }

        if (value.ValueKind != JsonValueKind.String)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a string.");
            return null;
        }

        var text = value.GetString()!;
        if (required && text.Length == 0)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
            return null;
        }

        if (text.Length > maxLength)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {maxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            return null;
        }

        return text;
    }

    private static decimal? ReadQuantity(ICollection<ValidationFailure> failures, JsonElement root)
    {
        if (!root.TryGetProperty("quantity", out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Number || !value.TryGetDecimal(out var quantity))
        {
            ContractRules.Add(failures, "quantity", "The quantity field must be a number.");
            return null;
        }

        if (quantity < 0)
        {
            ContractRules.Add(failures, "quantity", "The quantity field must be at least 0.");
            return null;
        }

        return quantity;
    }
}
