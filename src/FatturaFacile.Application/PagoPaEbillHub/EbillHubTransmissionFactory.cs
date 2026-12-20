// <copyright file="EbillHubTransmissionFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Prepares the transmission of an invoice: loads the invoice and builds the transmission for the eBill network or for the fallback channel.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="loader">The invoice loader.</param>
/// <param name="builder">The payload builder.</param>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="clock">The clock.</param>
public sealed class EbillHubTransmissionFactory(
    IRepository<Invoice> invoices,
    EbillInvoiceLoader loader,
    EbillPayloadBuilder builder,
    IRepository<EbillRecipientSubscription> subscriptions,
    IDateTimeProvider clock)
{
    private const string NoRecipient = "none";

    /// <summary>Builds the transmission of an invoice that goes through the fallback channel.</summary>
    /// <param name="data">The invoice.</param>
    /// <param name="billerId">The Biller ID, without separators.</param>
    /// <param name="key">The unique key of the transmission.</param>
    /// <returns>The new transmission.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The invoice is not issued.</exception>
    public static EbillTransmission BuildFallback(EbillInvoiceData data, string billerId, string key)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (!IsIssued(data.Invoice))
        {
            throw HubErrors.InvoiceNotIssued();
        }

        var transmission = new EbillTransmission(data.Invoice.Id, issuerSettingId: null, key, billerId, NoRecipient, data.Invoice.TotalGross, data.Invoice.Currency);
        var channel = data.Contact?.EbillChannelType is { } stored && EbillChannelTypes.All.Contains(stored, StringComparer.Ordinal) ? stored : EbillChannelTypes.B2cPrivate;
        transmission.Address(data.Invoice.ContactId, channel, supersedesId: null);
        return transmission;
    }

    /// <summary>Tells whether the customer of a subscription can receive eBills.</summary>
    /// <param name="subscription">The subscription, if any.</param>
    /// <returns><see langword="true"/> when the customer is subscribed with an account.</returns>
    public static bool CanReceive(EbillRecipientSubscription? subscription) =>
        subscription is not null
        && string.Equals(subscription.SubscriptionStatus, EbillSubscriptionStatuses.Active, StringComparison.Ordinal)
        && !string.IsNullOrEmpty(subscription.EbillAccountId);

    /// <summary>Loads an invoice with the data of the payload.</summary>
    /// <param name="invoiceId">The identifier of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice with its lines, company, customer and address.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The invoice does not exist.</exception>
    public Task<EbillInvoiceData> LoadAsync(Guid invoiceId, CancellationToken cancellationToken) => LoadCoreAsync(invoiceId, cancellationToken);

    /// <summary>Finds what the network said about a customer of a biller.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="profileId">The biller profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The latest subscription, or <see langword="null"/> when there is none.</returns>
    public async Task<EbillRecipientSubscription?> FindSubscriptionAsync(Guid customerId, Guid profileId, CancellationToken cancellationToken)
    {
        var rows = await subscriptions.ListAsync(s => s.CustomerId == customerId && s.BillerProfileId == profileId, cancellationToken).ConfigureAwait(false);
        return rows.OrderByDescending(s => s.LastVerifiedAt).ThenBy(s => s.Id).FirstOrDefault();
    }

    /// <summary>Builds the transmission of an invoice that goes through the eBill network, with its payload.</summary>
    /// <param name="data">The invoice.</param>
    /// <param name="profile">The biller profile.</param>
    /// <param name="subscription">The subscription of the customer.</param>
    /// <param name="key">The unique key of the transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new transmission.</returns>
    public Task<EbillTransmission> BuildNetworkAsync(EbillInvoiceData data, EbillBillerProfile profile, EbillRecipientSubscription subscription, string key, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(subscription);
        return BuildNetworkCoreAsync(data, profile, subscription, key, cancellationToken);
    }

    private static bool IsIssued(Invoice invoice) =>
        string.Equals(invoice.Status, InvoiceStatuses.Posted, StringComparison.Ordinal)
        && !string.Equals(invoice.InvoiceType, InvoiceTypes.Proforma, StringComparison.Ordinal);

    private async Task<EbillInvoiceData> LoadCoreAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        return invoice is { IsDeleted: false }
            ? await loader.LoadAsync(invoiceId, cancellationToken).ConfigureAwait(false)
            : throw HubErrors.InvalidInvoice();
    }

    private async Task<EbillTransmission> BuildNetworkCoreAsync(EbillInvoiceData data, EbillBillerProfile profile, EbillRecipientSubscription subscription, string key, CancellationToken cancellationToken)
    {
        // The payload builder reads the eBill directory of the customer, which the look-up of the hub keeps in step with the subscription.
        data.Contact?.RecordEbillDirectory(subscription.EbillAccountId, EbillParticipantStatuses.Enrolled, data.Contact.EbillChannelType, clock.UtcNow);
        var payload = await builder.BuildAsync(data, EbillBillerConnection.Issuer(profile), key, cancellationToken).ConfigureAwait(false);
        var transmission = new EbillTransmission(data.Invoice.Id, issuerSettingId: null, key, payload.BillerId, payload.RecipientId, data.Invoice.TotalGross, data.Invoice.Currency);
        transmission.Address(data.Invoice.ContactId, payload.ChannelType, supersedesId: null);
        transmission.AttachPayload(payload.Version, payload.Xml, payload.XmlSha256, payload.PdfSha256, payload.PdfSizeBytes);
        return transmission;
    }
}
