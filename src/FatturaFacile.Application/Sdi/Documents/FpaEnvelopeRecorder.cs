// <copyright file="FpaEnvelopeRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Keeps the envelopes in step with the transmission and reception of the files.
/// </summary>
/// <param name="documents">The envelopes.</param>
/// <param name="files">The file store.</param>
/// <param name="clock">The clock.</param>
public sealed class FpaEnvelopeRecorder(IRepository<FpaDocument> documents, ISdiFileStore files, IDateTimeProvider clock)
{
    private const int ErrorMaxLength = 500;
    private const int NameMaxLength = 150;
    private static readonly string[] Formats = ["FPR12", "FPA12", "FSM10"];

    /// <summary>
    /// Records the envelope of a transmission attempt.
    /// </summary>
    /// <param name="source">The invoice.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="xml">The file.</param>
    /// <param name="result">The answer of the channel.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The envelope.</returns>
    public Task<FpaDocument> RecordTransmissionAsync(FatturaPaSource source, string fileName, string xml, SdiSendResult result, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(fileName);
        ArgumentNullException.ThrowIfNull(xml);
        ArgumentNullException.ThrowIfNull(result);
        return RecordTransmissionCoreAsync(source, fileName, xml, result, cancellationToken);
    }

    /// <summary>
    /// Records the envelope of a received file, keeping the original and linking the supplier invoice read from it.
    /// </summary>
    /// <param name="invoice">The supplier invoice.</param>
    /// <param name="fileName">The file name, if known.</param>
    /// <param name="xml">The file.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task completing when the envelope is added.</returns>
    public Task RecordInboundAsync(PassiveInvoice invoice, string? fileName, string xml, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(xml);
        return RecordInboundCoreAsync(invoice, fileName, xml, cancellationToken);
    }

    private static string Hash(string xml) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(xml)));

    /// <summary>
    /// The name comes from the uploader: only its safe characters take part in the storage path.
    /// </summary>
    /// <param name="fileName">The uploaded name.</param>
    /// <param name="hash">The hash of the content.</param>
    /// <returns>The safe name.</returns>
    private static string SafeName(string? fileName, string hash)
    {
        var name = fileName is null ? string.Empty : fileName[(fileName.LastIndexOfAny(['/', '\\']) + 1)..];
        var safe = string.Concat(name.Select(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-' ? c : '_')).Trim('.');
        var bounded = safe.Length > NameMaxLength ? safe[^NameMaxLength..] : safe;
        return bounded.Length == 0 ? $"inbound_{hash[..12]}.xml" : bounded;
    }

    private async Task<FpaDocument> RecordTransmissionCoreAsync(FatturaPaSource source, string fileName, string xml, SdiSendResult result, CancellationToken cancellationToken)
    {
        var invoice = source.Invoice;
        var existing = await documents.ListAsync(d => d.InvoiceId == invoice.Id && d.FileName == fileName, cancellationToken).ConfigureAwait(false);
        var document = existing.Count > 0
            ? await documents.GetByIdAsync(existing[0].Id, cancellationToken).ConfigureAwait(false)
            : null;
        var created = document is null;
        document ??= new FpaDocument(FpaDirections.Outbound, source.TransmissionFormat, source.DocumentType);
        document.AssignTenant(invoice.TenantId);
        document.LinkSources(invoice.Id, passiveInvoiceId: null);
        document.Describe(source.TransmissionFormat, source.DocumentType, invoice.InvoiceNumber, invoice.Date);
        document.NameFile(fileName, SdiFileNames.ProgressiveOf(fileName));
        document.SetRecipient(source.Contact.SdiCode, source.Contact.Pec);

        var path = $"sdi/{invoice.TenantId}/{invoice.Id}/{fileName}";
        await files.SaveAsync(path, xml, cancellationToken).ConfigureAwait(false);
        document.AttachXml(path, Hash(xml));

        if (result.Identifier is { } identifier)
        {
            document.Record(FpaStatuses.Transmitted, validationErrors: null);
            document.MarkTransmitted(identifier, clock.UtcNow);
        }
        else
        {
            var error = result.Error ?? string.Empty;
            document.Record(
                FpaStatuses.ValidationFailed,
                SdiReceiptError.ToJson([new SdiReceiptError("SEND_FAILED", error.Length > ErrorMaxLength ? error[..ErrorMaxLength] : error)]));
        }

        if (created)
        {
            await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        }

        return document;
    }

    private async Task RecordInboundCoreAsync(PassiveInvoice invoice, string? fileName, string xml, CancellationToken cancellationToken)
    {
        var hash = Hash(xml);
        var name = SafeName(fileName, hash);
        var path = $"sdi/{invoice.TenantId}/inbound/{invoice.Id}/{name}";
        await files.SaveAsync(path, xml, cancellationToken).ConfigureAwait(false);

        var version = (string?)FatturaPaDocumentLoader.TryLoad(xml)?.Root?.Attribute("versione");
        var format = version is not null && Formats.Contains(version, StringComparer.Ordinal) ? version : Formats[0];
        var document = new FpaDocument(FpaDirections.Inbound, format, invoice.DocumentType);
        document.AssignTenant(invoice.TenantId);
        document.LinkSources(invoiceId: null, invoice.Id);
        document.Describe(format, invoice.DocumentType, invoice.InvoiceNumber, invoice.Date);
        document.NameFile(name, progressive: null);
        document.AttachXml(path, hash);
        document.Record(FpaStatuses.InboundProcessed, validationErrors: null);
        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
