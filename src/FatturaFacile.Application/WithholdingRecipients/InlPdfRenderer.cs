// <copyright file="InlPdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Renders an INL communication as a plain text PDF in the language of the request.</summary>
/// <param name="translator">The translator of the labels.</param>
public sealed class InlPdfRenderer(ITranslator translator)
{
    private const int LineWidth = 85;

    private static readonly (string Label, string English, string? Group, string Field)[] Fields =
    [
        ("client", "Client", "committente", "denominazione"),
        ("client_tax_id", "Client tax code", "committente", "codice_fiscale"),
        ("worker", "Worker", "prestatore", "nominativo"),
        ("worker_tax_id", "Worker tax code", "prestatore", "codice_fiscale"),
        ("activity", "Activity", "prestazione", "descrizione"),
        ("place", "Place of work", "prestazione", "luogo"),
        ("start", "Start date", "prestazione", "data_inizio"),
        ("end", "End date", "prestazione", "data_fine"),
        ("compensation", "Expected compensation", "prestazione", "compenso_presunto"),
        ("recipient", "Addressee", null, "destinatario"),
    ];

    /// <summary>Breaks a text into lines that fit the page.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<string> Wrap(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var lines = new List<string>();
        var line = string.Empty;
        foreach (var word in text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).SelectMany(w => w.Chunk(LineWidth).Select(c => new string(c))))
        {
            if (line.Length > 0 && line.Length + 1 + word.Length > LineWidth)
            {
                lines.Add(line);
                line = word;
            }
            else
            {
                line = line.Length == 0 ? word : line + " " + word;
            }
        }

        lines.Add(line);
        return lines;
    }

    /// <summary>Renders a payload.</summary>
    /// <param name="payload">The payload of the communication.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public Task<byte[]> RenderAsync(JsonObject payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return RenderCoreAsync(payload, cancellationToken);
    }

    private async Task<string> LabelAsync(string key, string english, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("withholding_recipients.inl." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? english;

    private async Task<byte[]> RenderCoreAsync(JsonObject payload, CancellationToken cancellationToken)
    {
        var lines = new List<string>();
        lines.AddRange(Wrap(await LabelAsync("legal_basis", "Art. 14 D.Lgs. 81/2008 - to be sent to the labour inspectorate before the work starts.", cancellationToken).ConfigureAwait(false)));
        lines.Add(string.Empty);
        foreach (var (label, english, group, field) in Fields)
        {
            var node = group is null ? payload[field] : payload[group]?[field];
            lines.AddRange(Wrap($"{await LabelAsync(label, english, cancellationToken).ConfigureAwait(false)}: {node}"));
        }

        var title = await LabelAsync("title", "Preventive communication of occasional self-employed work", cancellationToken).ConfigureAwait(false);
        return SimplePdfWriter.Write(title, lines);
    }
}
