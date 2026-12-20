// <copyright file="DocumentTrustSettingsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.DocumentTrust;

/// <summary>Reads the bodies of the requests that save the settings of the preservation archive and the signing settings.</summary>
public static class DocumentTrustSettingsPayload
{
    /// <summary>Reads the body of <see cref="SavePreservationSettingsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePreservationSettingsCommand> PreservationAsync(JsonElement body, IValidator<SavePreservationSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePreservationSettingsCommand
        {
            RetentionYears = ReadYears(reader, body),
            ConfirmedByAccountant = reader.ReadBoolean(body, "confirmed_by_accountant"),
            Notes = reader.ReadString(body, "notes"),
            Timestamp = ReadTimestamp(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveDocumentSigningSettingsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveDocumentSigningSettingsCommand> SigningAsync(JsonElement body, IValidator<SaveDocumentSigningSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveDocumentSigningSettingsCommand(
            reader.ReadString(body, "driver").Value,
            reader.ReadString(body, "certificate").Value,
            reader.ReadString(body, "private_key").Value,
            reader.ReadString(body, "passphrase").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static int? YearOf(JsonElement value)
    {
        var text = value.ValueKind is JsonValueKind.Number or JsonValueKind.String ? value.ToString() : null;
        return int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var year) ? year : null;
    }

    private static Optional<IReadOnlyDictionary<string, int?>?> ReadYears(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadStructure(body, "retention_years");
        if (!raw.HasValue)
        {
            return default;
        }

        if (raw.Value is not { } element)
        {
            return new Optional<IReadOnlyDictionary<string, int?>?>(value: null);
        }

        var years = new Dictionary<string, int?>(StringComparer.Ordinal);
        if (element.ValueKind == JsonValueKind.Object)
        {
            if (element.Deserialize<Dictionary<string, JsonElement>>() is { } properties)
            {
                foreach (var (name, value) in properties)
                {
                    years[name] = YearOf(value);
                }
            }
        }
        else
        {
            for (var index = 0; index < element.GetArrayLength(); index++)
            {
                years[index.ToString(CultureInfo.InvariantCulture)] = YearOf(element[index]);
            }
        }

        return new Optional<IReadOnlyDictionary<string, int?>?>(years);
    }

    private static Optional<PreservationTimestampInput?> ReadTimestamp(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadStructure(body, "timestamp");
        return raw.HasValue ? PresentTimestamp(reader, raw.Value) : default;
    }

    private static Optional<PreservationTimestampInput?> PresentTimestamp(JsonFieldReader reader, JsonElement? element) =>
        new(element is { } value ? ReadTimestampFields(reader, value) : null);

    private static PreservationTimestampInput ReadTimestampFields(JsonFieldReader reader, JsonElement element) =>
        element.ValueKind == JsonValueKind.Object
            ? new PreservationTimestampInput
            {
                TsaUrl = reader.ReadString(element, "tsa_url", "timestamp.tsa_url"),
                TsaUsername = reader.ReadString(element, "tsa_username", "timestamp.tsa_username"),
                TsaPassword = reader.ReadString(element, "tsa_password", "timestamp.tsa_password"),
                TsaProviderName = reader.ReadString(element, "tsa_provider_name", "timestamp.tsa_provider_name"),
                TsaDeclaredQualified = reader.ReadBoolean(element, "tsa_declared_qualified", "timestamp.tsa_declared_qualified"),
            }
            : new PreservationTimestampInput();
}
