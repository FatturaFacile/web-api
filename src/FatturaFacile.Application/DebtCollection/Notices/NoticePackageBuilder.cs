// <copyright file="NoticePackageBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>
/// Builds the export package of a notice for archiving or for posting by registered mail: the notice PDF, the text sent, and a manifest
/// with the PEC Message-ID, the receipts recorded and the calculation lines (Laravel "NoticeExportService").
/// </summary>
public static class NoticePackageBuilder
{
    private static readonly JsonSerializerOptions ManifestOptions = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Builds the zip.</summary>
    /// <param name="notice">The notice.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="receipts">Its receipts.</param>
    /// <param name="customer">The customer, if still there.</param>
    /// <param name="pdf">The PDF of the notice.</param>
    /// <returns>The zip bytes.</returns>
    public static byte[] Build(DunningNotice notice, IReadOnlyList<DunningNoticeLine> lines, IReadOnlyList<DunningPecReceipt> receipts, Contact? customer, byte[] pdf)
    {
        ArgumentNullException.ThrowIfNull(notice);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(receipts);
        ArgumentNullException.ThrowIfNull(pdf);
        var manifest = new JsonObject
        {
            ["number"] = notice.Number,
            ["kind"] = notice.Kind,
            ["level"] = notice.Level,
            ["channel"] = notice.Channel,
            ["status"] = notice.Status,
            ["issued_on"] = FormatDay(notice.IssuedOn),
            ["sent_at"] = notice.SentAt?.ToString("O", CultureInfo.InvariantCulture),
            ["recipient"] = new JsonObject { ["pec"] = customer?.Pec, ["email"] = customer?.Email },
            ["pec_message_id"] = notice.PecMessageId,
            ["amounts"] = Amounts(notice),
            ["lines"] = new JsonArray([.. lines.Select(Line)]),
            ["receipts"] = new JsonArray([.. receipts.Select(Receipt)]),
        };
        using var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            Add(zip, notice.Number + ".pdf", pdf);
            Add(zip, "message.txt", Encoding.UTF8.GetBytes(notice.Subject + "\n\n" + notice.Body));
            Add(zip, "manifest.json", Encoding.UTF8.GetBytes(manifest.ToJsonString(ManifestOptions)));
        }

        return stream.ToArray();
    }

    private static string FormatDay(DateOnly value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static JsonObject Amounts(DunningNotice notice) => new()
    {
        ["currency"] = notice.Currency,
        ["principal"] = notice.Principal,
        ["interest"] = notice.Interest,
        ["fee"] = notice.Fee,
        ["total"] = notice.Total,
    };

    private static JsonNode? Line(DunningNoticeLine row) => new JsonObject
    {
        ["document"] = row.DocumentNumber,
        ["due_date"] = FormatDay(row.DueDate),
        ["principal"] = row.Principal,
        ["interest"] = row.Interest,
        ["days"] = row.InterestDays,
        ["rate_percent"] = row.RatePercent,
    };

    private static JsonNode? Receipt(DunningPecReceipt row) => new JsonObject
    {
        ["kind"] = row.Kind,
        ["message_id"] = row.MessageId,
        ["received_at"] = row.ReceivedAt.ToString("O", CultureInfo.InvariantCulture),
    };

    private static void Add(ZipArchive zip, string name, byte[] content)
    {
        var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        using var target = entry.Open();
        target.Write(content);
    }
}
