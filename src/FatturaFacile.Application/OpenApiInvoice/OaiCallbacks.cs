// <copyright file="OaiCallbacks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Applies a stored callback to the invoices, receipts and configurations; nothing is sent to the service.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceRows">The invoice repository.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="receiptRows">The receipt repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The options.</param>
public sealed class OaiCallbacks(
    OaiStore store,
    OaiInvoices invoices,
    IRepository<OaiInvoice> invoiceRows,
    OaiReceipts receipts,
    IRepository<OaiReceipt> receiptRows,
    IDateTimeProvider clock,
    IOptions<OpenApiInvoiceOptions> options)
{
    private const string SupplierInvoice = "supplier-invoice";

    /// <summary>Applies a callback and sets its outcome; saved with the unit of work.</summary>
    /// <param name="row">The tracked callback.</param>
    /// <param name="force">Whether to apply at once a document this application does not know yet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// <see langword="false"/> when the callback has to wait: it names a document of ours that the call creating it may not
    /// have saved yet.
    /// </returns>
    public Task<bool> ApplyAsync(OaiWebhookEvent row, bool force, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        return ApplyCoreAsync(row, force, cancellationToken);
    }

    private static OaiWebhookDelivery Delivery(OaiWebhookEvent row) =>
        OaiWebhookDelivery.Parse(OaiWebhookDelivery.Read(System.Text.Encoding.UTF8.GetBytes(row.PayloadJson ?? "{}")) ?? [], row.Event);

    private static string Country(OaiWebhookDelivery delivery, OaiInvoice? known) =>
        delivery.Country is { } told && OaiCountries.All.Contains(told, StringComparer.Ordinal)
            ? told
            : known?.Country ?? OaiCountries.Italy;

    private static string KindOf(JsonObject answer)
    {
        string[] electronic = ["cr_id", "store_id", "is_voidable"];
        return Array.Exists(electronic, answer.ContainsKey) ? OaiReceiptKinds.EReceipt : OaiReceiptKinds.Receipt;
    }

    private async Task<bool> ApplyCoreAsync(OaiWebhookEvent row, bool force, CancellationToken cancellationToken)
    {
        var delivery = Delivery(row);
        var applied = row.Resource switch
        {
            OaiWebhookDelivery.InvoiceResource => await InvoiceAsync(row, delivery, force, cancellationToken).ConfigureAwait(false),
            OaiWebhookDelivery.ReceiptResource => await ReceiptAsync(row, delivery, force, cancellationToken).ConfigureAwait(false),
            OaiWebhookDelivery.ConfigurationResource => await ConfigurationAsync(delivery, cancellationToken).ConfigureAwait(false),
            _ => OaiWebhookStatuses.Ignored,
        };
        if (applied is null)
        {
            return false;
        }

        row.Status = applied;
        row.ProcessedAt = clock.UtcNow;
        row.ErrorMessage = null;
        return true;
    }

    private bool Waits(OaiWebhookEvent row, bool force) =>
        !force && !string.Equals(row.Event, SupplierInvoice, StringComparison.Ordinal)
        && row.ReceivedAt > clock.UtcNow.AddSeconds(-options.Value.CallbackGraceSeconds);

    private async Task<string?> InvoiceAsync(OaiWebhookEvent row, OaiWebhookDelivery delivery, bool force, CancellationToken cancellationToken)
    {
        if (row.RemoteId is not { Length: > 0 } identifier || OaiText.Cut(identifier, 80) is not { } remoteId)
        {
            return OaiWebhookStatuses.Ignored;
        }

        var company = store.CompanyId;
        var known = await invoiceRows.ListAsync(i => i.CompanyId == company && i.RemoteId == remoteId, cancellationToken).ConfigureAwait(false);
        if (known.Count == 0 && Waits(row, force))
        {
            return null;
        }

        var country = Country(delivery, known.Count > 0 ? known[0] : null);
        var answer = (JsonObject)delivery.Data.DeepClone();
        answer["id"] = remoteId;
        answer["direction"] ??= string.Equals(row.Event, SupplierInvoice, StringComparison.Ordinal) ? "incoming" : "outgoing";
        _ = await invoices.UpsertAsync(country, answer, OaiInvoiceEventSources.Webhook, cancellationToken).ConfigureAwait(false);
        return OaiWebhookStatuses.Processed;
    }

    private async Task<string?> ReceiptAsync(OaiWebhookEvent row, OaiWebhookDelivery delivery, bool force, CancellationToken cancellationToken)
    {
        if (row.RemoteId is not { Length: > 0 } identifier || OaiText.Cut(identifier, 80) is not { } remoteId)
        {
            return OaiWebhookStatuses.Ignored;
        }

        var company = store.CompanyId;
        var known = await receiptRows.ListAsync(r => r.CompanyId == company && r.RemoteId == remoteId, cancellationToken).ConfigureAwait(false);
        if (known.Count == 0 && Waits(row, force))
        {
            return null;
        }

        JsonObject answer = [.. delivery.Data.Where(p => p.Value is not null).Select(p => KeyValuePair.Create(p.Key, p.Value?.DeepClone()))];
        answer["id"] = remoteId;
        var kind = known.Count > 0 ? known[0].Kind : KindOf(answer);

        // The error and retry callbacks tell the state by their name when the body names none.
        if (string.IsNullOrEmpty(OaiText.Read(answer, "status")))
        {
            if (string.Equals(row.Event, "receipt-error", StringComparison.Ordinal))
            {
                answer["status"] = "failed";
            }
            else if (string.Equals(row.Event, "receipt-retry", StringComparison.Ordinal))
            {
                answer["status"] = "retry";
            }
        }

        _ = await receipts.UpsertAsync(kind, answer, cancellationToken).ConfigureAwait(false);
        return OaiWebhookStatuses.Processed;
    }

    private async Task<string> ConfigurationAsync(OaiWebhookDelivery delivery, CancellationToken cancellationToken)
    {
        if (OaiText.Read(delivery.Data, "fiscal_id") is not { Length: > 0 } fiscalId)
        {
            return OaiWebhookStatuses.Ignored;
        }

        var french = await store.ConfigurationsAsync(OaiCountries.France, cancellationToken).ConfigureAwait(false);
        if (french.FirstOrDefault(c => string.Equals(c.FiscalId, fiscalId, StringComparison.Ordinal)) is not { } configuration)
        {
            return OaiWebhookStatuses.Ignored;
        }

        configuration.AnnuaireJson = delivery.MergeFormalAgreement(configuration.AnnuaireJson);
        configuration.LastSyncedAt = clock.UtcNow;
        return OaiWebhookStatuses.Processed;
    }
}
