// <copyright file="DossierBundleBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.DebtCollection;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>
/// Builds the ZIP bundle of an enforcement dossier: the request form, the PDF of every dunning notice sent for the claim and a manifest
/// that lists the invoices of the claim. The invoice PDFs and their QR-bill slips are not rendered by this host, so the manifest marks them
/// "not_available" (a recorded gap; the legacy bundle included them).
/// </summary>
public static class DossierBundleBuilder
{
    /// <summary>The marker the manifest gives to an attachment this host cannot render.</summary>
    public const string NotAvailable = "not_available";

    private static readonly JsonSerializerOptions ManifestOptions = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Builds the zip.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="snapshot">Its frozen content.</param>
    /// <param name="requestPdf">The request form.</param>
    /// <param name="noticePdfs">The PDF of every notice, by notice number.</param>
    /// <returns>The zip bytes.</returns>
    public static byte[] Build(DunningDossier dossier, DossierSnapshot snapshot, byte[] requestPdf, IReadOnlyDictionary<string, byte[]> noticePdfs)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(requestPdf);
        ArgumentNullException.ThrowIfNull(noticePdfs);
        var attachments = new JsonArray([.. snapshot.Claims.Select(c => (JsonNode?)new JsonObject { ["document"] = c.DocumentNumber, ["invoice"] = NotAvailable, ["qr_bill"] = NotAvailable })]);
        var manifest = new JsonObject { ["number"] = dossier.Number, ["attachments"] = attachments };
        using var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            Add(zip, "01-betreibungsbegehren-" + dossier.Number + ".pdf", requestPdf);
            foreach (var (number, pdf) in noticePdfs.OrderBy(n => n.Key, StringComparer.Ordinal))
            {
                Add(zip, "notices/" + number + ".pdf", pdf);
            }

            Add(zip, "manifest.json", Encoding.UTF8.GetBytes(manifest.ToJsonString(ManifestOptions)));
        }

        return stream.ToArray();
    }

    private static void Add(ZipArchive zip, string name, byte[] content)
    {
        var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        using var target = entry.Open();
        target.Write(content);
    }
}
