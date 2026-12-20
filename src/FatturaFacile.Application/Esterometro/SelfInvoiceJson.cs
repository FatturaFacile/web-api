// <copyright file="SelfInvoiceJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Reads and writes the JSON columns of a self-invoice: the compliance warnings and the address of the supplier.</summary>
public static class SelfInvoiceJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Writes the warnings.</summary>
    /// <param name="warnings">The warnings.</param>
    /// <returns>The JSON array.</returns>
    public static string WriteWarnings(IReadOnlyList<ComplianceWarningDto> warnings) => JsonSerializer.Serialize(warnings, Options);

    /// <summary>Reads the warnings.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The warnings, empty when none is stored or the JSON cannot be read.</returns>
    public static IReadOnlyList<ComplianceWarningDto> ReadWarnings(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<ComplianceWarningDto>>(json, Options) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Writes an address.</summary>
    /// <param name="address">The address.</param>
    /// <returns>The JSON object, or <see langword="null"/> when there is none.</returns>
    public static string? WriteAddress(SupplierAddressDto? address) => address is null ? null : JsonSerializer.Serialize(address, Options);

    /// <summary>Reads an address.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The address, or <see langword="null"/> when none is stored or the JSON cannot be read.</returns>
    public static SupplierAddressDto? ReadAddress(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<SupplierAddressDto>(json, Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
