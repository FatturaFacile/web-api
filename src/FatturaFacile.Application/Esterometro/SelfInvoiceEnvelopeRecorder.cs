// <copyright file="SelfInvoiceEnvelopeRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Documents;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Keeps an electronic envelope for every file of a self-invoice that was handed to SDI (Laravel "SelfInvoiceEnvelopeRecorder"), so
/// the receipts of the poll and of the webhook can be found by the identifier SDI returned. A transmission after a rejection opens a
/// new envelope that points to the previous one.
/// </summary>
/// <param name="documents">The envelopes.</param>
/// <param name="files">The file store.</param>
/// <param name="clock">The clock.</param>
public sealed class SelfInvoiceEnvelopeRecorder(IRepository<FpaDocument> documents, ISdiFileStore files, IDateTimeProvider clock)
{
    private const string Format = "FPR12";
    private const int ErrorMaxLength = 500;

    /// <summary>Records the envelope of a transmission attempt and links it to the self-invoice.</summary>
    /// <param name="invoice">The self-invoice.</param>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="xml">The file.</param>
    /// <param name="result">The answer of the channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The envelope.</returns>
    public Task<FpaDocument> RecordAsync(SelfInvoice invoice, string fileName, string xml, SdiSendResult result, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(fileName);
        ArgumentNullException.ThrowIfNull(xml);
        ArgumentNullException.ThrowIfNull(result);
        return RecordCoreAsync(invoice, fileName, xml, result, cancellationToken);
    }

    private async Task<FpaDocument> RecordCoreAsync(SelfInvoice invoice, string fileName, string xml, SdiSendResult result, CancellationToken cancellationToken)
    {
        var document = new FpaDocument(FpaDirections.Outbound, Format, invoice.DocumentType);
        document.AssignTenant(invoice.TenantId);
        document.Describe(Format, invoice.DocumentType, invoice.DocumentNumber.Length <= FpaDocument.NumberMaxLength ? invoice.DocumentNumber : invoice.DocumentNumber[..FpaDocument.NumberMaxLength], invoice.IntegrationDate);
        document.NameFile(fileName, invoice.SdiProgressive);
        document.SetRecipient(invoice.RecipientCode, pec: null);
        var path = $"sdi/{invoice.TenantId}/self-invoices/{invoice.Id}/{fileName}";
        await files.SaveAsync(path, xml, cancellationToken).ConfigureAwait(false);
        document.AttachXml(path, Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(xml))));
        if (result.Identifier is { } identifier)
        {
            document.Record(FpaStatuses.Transmitted, validationErrors: null);
            document.MarkTransmitted(identifier, clock.UtcNow);
        }
        else
        {
            var error = result.Error ?? string.Empty;
            document.Record(FpaStatuses.ValidationFailed, SdiReceiptError.ToJson([new SdiReceiptError("SEND_FAILED", error.Length > ErrorMaxLength ? error[..ErrorMaxLength] : error)]));
        }

        if (invoice.LinkedFpaDocumentId is { } previous)
        {
            document.LinkParent(previous);
        }

        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        invoice.LinkedFpaDocumentId = document.Id;
        return document;
    }
}
