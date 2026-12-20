// <copyright file="ArubaWebhookApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Applies what a call of the webhook announces to the company of the call: a received invoice, a notification, a new state or the used space.</summary>
/// <param name="transmissions">The transmissions.</param>
/// <param name="configurations">The configurations.</param>
/// <param name="recorder">Stores the notifications.</param>
/// <param name="storage">The file storage.</param>
/// <param name="envelope">Opens signed files.</param>
/// <param name="clock">The clock.</param>
public sealed class ArubaWebhookApplier(
    IRepository<ArubaTransmission> transmissions,
    IRepository<ArubaConfiguration> configurations,
    ArubaNotificationRecorder recorder,
    ArubaFileStorage storage,
    IP7mReader envelope,
    IDateTimeProvider clock)
{
    private const int MaxErrorLength = 500;

    /// <summary>Applies a call whose fields were validated; the caller saves.</summary>
    /// <param name="endpoint">The endpoint, see <see cref="ArubaWebhookEndpoints"/>.</param>
    /// <param name="fields">The fields of the call.</param>
    /// <param name="configuration">The configuration of the company, tracked.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the call is applied.</returns>
    /// <exception cref="EntityNotFoundException">The invoice the call is about is not known.</exception>
    public Task ApplyAsync(string endpoint, IReadOnlyDictionary<string, string?> fields, ArubaConfiguration configuration, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(configuration);
        return endpoint switch
        {
            ArubaWebhookEndpoints.CreateInvoice => CreateInvoiceAsync(fields, cancellationToken),
            ArubaWebhookEndpoints.CreateNotification => CreateNotificationAsync(fields, cancellationToken),
            ArubaWebhookEndpoints.UpdateInvoiceStatus => UpdateInvoiceStatusAsync(fields, cancellationToken),
            _ => UpdateUsageAsync(fields, configuration),
        };
    }

    private static string Field(IReadOnlyDictionary<string, string?> fields, string key) => fields[key]!;

    private static string? Optional(IReadOnlyDictionary<string, string?> fields, string key) =>
        fields.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value : null;

    private static string Decode(string base64) => Encoding.UTF8.GetString(Convert.FromBase64String(base64));

    private static string Limit(string text) => text.Length > MaxErrorLength ? text[..MaxErrorLength] : text;

    private static DateTime? When(IReadOnlyDictionary<string, string?> fields, string key) =>
        Optional(fields, key) is { } text && DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed) ? parsed.UtcDateTime : null;

    private async Task CreateInvoiceAsync(IReadOnlyDictionary<string, string?> fields, CancellationToken cancellationToken)
    {
        var fileName = Path.GetFileName(Field(fields, "sdiInvoiceFileName"));
        var sdiId = Field(fields, "sdiIdentification");
        var known = await transmissions
            .AnyAsync(t => t.Direction == ArubaDirections.In && (t.Filename == fileName || t.SdiId == sdiId), cancellationToken)
            .ConfigureAwait(false);
        if (known)
        {
            return;
        }

        var now = clock.UtcNow;
        var content = Convert.FromBase64String(Field(fields, "invoiceXmlBase64"));
        var transmission = new ArubaTransmission
        {
            Direction = ArubaDirections.In,
            ArubaId = fileName,
            Filename = fileName,
            SdiId = sdiId,
            Status = ArubaInvoiceStatuses.Received,
            IsSigned = fileName.EndsWith(".p7m", StringComparison.OrdinalIgnoreCase),
            Source = ArubaTransmissionSources.Webhook,
            ReceiverVatCode = Optional(fields, "vatCode"),
            ReceiverFiscalCode = Optional(fields, "fiscalCode"),
            ArubaCreatedAt = now,
            ArubaUpdatedAt = now,
            LastSyncedAt = now,
        };
        Describe(transmission, content);
        transmission.XmlPath = await storage.SaveAsync("invoices", $"{transmission.Id:N}.xml", content, cancellationToken).ConfigureAwait(false);
        await transmissions.AddAsync(transmission, cancellationToken).ConfigureAwait(false);
        var metadata = new ArubaNotificationFile(
            Path.GetFileName(Field(fields, "sdiMetadataFileName")),
            ArubaNotificationTypes.Metadata,
            fileName,
            sdiId,
            Result: null,
            OutcomeCode: null,
            now,
            Decode(Field(fields, "metadataXmlBase64")));
        _ = await recorder.RecordAsync(transmission, [metadata], cancellationToken).ConfigureAwait(false);
    }

    private void Describe(ArubaTransmission transmission, byte[] content)
    {
        try
        {
            var file = FatturaPaReader.Parse(envelope.Open(content).Xml);
            var document = file.Documents.FirstOrDefault();
            transmission.SenderDescription = file.Supplier.Name;
            transmission.SenderVatCode = file.Supplier.Vat;
            transmission.SenderFiscalCode = file.Supplier.FiscalCode;
            transmission.ReceiverVatCode = file.RecipientVat ?? transmission.ReceiverVatCode;
            transmission.ReceiverFiscalCode = file.RecipientFiscalCode ?? transmission.ReceiverFiscalCode;
            transmission.InvoiceType = document?.DocumentType;
            transmission.InvoiceNumber = document?.Number;
            transmission.InvoiceDate = document?.Date;
            transmission.TotalDocument = document?.Total;
        }
        catch (BusinessRuleViolationException exception)
        {
            transmission.SyncErrorCode = "invalid_invoice_file";
            transmission.SyncErrorDescription = Limit(exception.Message);
        }
    }

    private async Task CreateNotificationAsync(IReadOnlyDictionary<string, string?> fields, CancellationToken cancellationToken)
    {
        var direction = Field(fields, "inOut").ToLowerInvariant();
        var sdiId = Field(fields, "sdiIdentification");
        var transmission = (await transmissions.ListAsync(t => t.Direction == direction && t.SdiId == sdiId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw ArubaErrors.TransmissionNotFound();
        var notification = new ArubaNotificationFile(
            Path.GetFileName(Field(fields, "notifyFileName")),
            Field(fields, "notifyType").ToUpperInvariant(),
            transmission.Filename,
            sdiId,
            Result: null,
            OutcomeCode: null,
            When(fields, "notificationDate") ?? clock.UtcNow,
            Decode(Field(fields, "notifyXmlBase64")));
        _ = await recorder.RecordAsync(transmission, [notification], cancellationToken).ConfigureAwait(false);
        transmissions.Update(transmission);
    }

    private async Task UpdateInvoiceStatusAsync(IReadOnlyDictionary<string, string?> fields, CancellationToken cancellationToken)
    {
        var fileName = Field(fields, "invoiceFileName");
        var transmission = (await transmissions.ListAsync(t => t.Direction == ArubaDirections.Out && t.Filename == fileName, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw ArubaErrors.TransmissionNotFound();
        var now = clock.UtcNow;
        if (string.Equals(Field(fields, "status"), ArubaWebhookPayloadValidator.StatusSent, StringComparison.Ordinal))
        {
            transmission.Status = string.Equals(transmission.Status, ArubaInvoiceStatuses.Processing, StringComparison.Ordinal) ? ArubaInvoiceStatuses.Sent : transmission.Status;
            transmission.SdiId = Optional(fields, "sdiIdentification") ?? transmission.SdiId;
        }
        else
        {
            transmission.Status = ArubaInvoiceStatuses.ProcessingError;
            transmission.StatusDescription = Limit(Field(fields, "errorDescription"));
        }

        transmission.ArubaUpdatedAt = When(fields, "updateDate") ?? now;
        transmission.LastSyncedAt = now;
        transmissions.Update(transmission);
    }

    private Task UpdateUsageAsync(IReadOnlyDictionary<string, string?> fields, ArubaConfiguration configuration)
    {
        configuration.MaxSpaceKb = (int)Math.Round(decimal.Parse(Field(fields, "maxSpaceKB"), NumberStyles.Float, CultureInfo.InvariantCulture), MidpointRounding.AwayFromZero);
        configuration.UsedSpaceKb = (int)Math.Round(decimal.Parse(Field(fields, "usedSpaceKB"), NumberStyles.Float, CultureInfo.InvariantCulture), MidpointRounding.AwayFromZero);
        configuration.LastUsageUpdateAt = clock.UtcNow;
        configurations.Update(configuration);
        return Task.CompletedTask;
    }
}
