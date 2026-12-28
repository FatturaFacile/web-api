// <copyright file="PosZReportRows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Writes, seals and reads the content of the Z reports.</summary>
public static class PosZReportRows
{
    private static readonly JsonSerializerOptions Storage = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>Writes the figures.</summary>
    /// <param name="payload">The figures.</param>
    /// <returns>The JSON.</returns>
    public static string Serialize(PosZPayloadDto payload) => JsonSerializer.Serialize(payload, Storage);

    /// <summary>Computes the hash that seals a report and chains it to the previous one.</summary>
    /// <param name="previousHash">The hash of the previous report of the till.</param>
    /// <param name="reportNumber">The number.</param>
    /// <param name="payloadJson">The figures.</param>
    /// <returns>The SHA-256 in hexadecimal.</returns>
    public static string Hash(string? previousHash, string reportNumber, string payloadJson) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{previousHash}|{reportNumber}|{payloadJson}")));

    /// <summary>Builds the API shape.</summary>
    /// <param name="report">The report.</param>
    /// <returns>The shape.</returns>
    public static PosZReportDto From(PosZReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        using var document = JsonDocument.Parse(report.PayloadJson);
        return new PosZReportDto(
            report.Id,
            report.ReportNumber,
            report.SequenceNumber,
            report.PosSessionId,
            report.PosTerminalId,
            report.GeneratedAt,
            document.RootElement.Clone(),
            report.ContentHash,
            report.PreviousHash,
            report.JournalEntryId);
    }
}
