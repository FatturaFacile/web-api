// <copyright file="SdiReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Xml;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// What an SDI receipt says.
/// </summary>
/// <param name="SdiIdentifier">The identifier of the file.</param>
/// <param name="MessageId">The identifier of the message.</param>
/// <param name="Outcome">The outcome code.</param>
/// <param name="Errors">The errors.</param>
public sealed record SdiReceipt(string? SdiIdentifier, string? MessageId, string? Outcome, IReadOnlyList<SdiReceiptError> Errors)
{
    /// <summary>
    /// Reads a receipt. A text that is not XML yields an empty receipt.
    /// </summary>
    /// <param name="xml">The receipt.</param>
    /// <returns>The content.</returns>
    public static SdiReceipt Parse(string xml)
    {
        if (FatturaPaDocumentLoader.TryLoad(xml) is not { } document)
        {
            return new SdiReceipt(SdiIdentifier: null, MessageId: null, Outcome: null, []);
        }

        var errors = document.Descendants()
            .Where(e => string.Equals(e.Name.LocalName, "Errore", StringComparison.Ordinal))
            .Select(e => new SdiReceiptError(
                FatturaPaDocumentLoader.Text(e, "Codice") ?? string.Empty,
                FatturaPaDocumentLoader.Text(e, "Descrizione") ?? string.Empty,
                FatturaPaDocumentLoader.Text(e, "Suggerimento")))
            .ToList();
        return new SdiReceipt(
            FatturaPaDocumentLoader.Text(document, "IdentificativoSdI"),
            FatturaPaDocumentLoader.Text(document, "MessageId"),
            FatturaPaDocumentLoader.Text(document, "Esito"),
            errors);
    }
}
