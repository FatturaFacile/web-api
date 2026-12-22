// <copyright file="PortalPaymentLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Portal;

/// <summary>
/// A hosted payment page link created for an open invoice from the customer portal (table "payment_links").
/// </summary>
public sealed class PortalPaymentLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Status of an open payment link.</summary>
    public const string OpenStatus = "open";

    /// <summary>Status of a cancelled payment link.</summary>
    public const string CancelledStatus = "cancelled";

    /// <summary>The maximum length of short text fields.</summary>
    public const int ShortTextMaxLength = 100;

    /// <summary>The maximum length of the hosted payment URL.</summary>
    public const int UrlMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="PortalPaymentLink"/> class.
    /// </summary>
    /// <param name="invoiceId">The invoice identifier.</param>
    /// <param name="provider">The gateway provider name.</param>
    /// <param name="paymentMethod">The selected payment method, if any.</param>
    /// <param name="amount">The amount to collect.</param>
    /// <param name="currency">The ISO 4217 currency code.</param>
    public PortalPaymentLink(Guid invoiceId, string provider, string? paymentMethod, decimal amount, string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        InvoiceId = invoiceId;
        Provider = provider;
        PaymentMethod = paymentMethod;
        Amount = amount;
        Currency = currency;
        Status = OpenStatus;
    }

    /// <summary>Initializes a new instance of the <see cref="PortalPaymentLink"/> class for the persistence layer.</summary>
    private PortalPaymentLink()
    {
        Provider = "local";
        Currency = "EUR";
        Status = OpenStatus;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the invoice identifier.</summary>
    public Guid InvoiceId { get; }

    /// <summary>Gets the payment gateway provider name.</summary>
    public string Provider { get; }

    /// <summary>Gets the selected payment method, if any.</summary>
    public string? PaymentMethod { get; }

    /// <summary>Gets the provider reference.</summary>
    public string? ProviderReference { get; private set; }

    /// <summary>Gets the hosted payment page URL.</summary>
    public string? Url { get; private set; }

    /// <summary>Gets the amount to collect.</summary>
    public decimal Amount { get; }

    /// <summary>Gets the ISO 4217 currency code.</summary>
    public string Currency { get; }

    /// <summary>Gets the link status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets when the link was paid, if any.</summary>
    public DateTime? PaidAt { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Marks the link as open with its provider reference and URL.</summary>
    /// <param name="providerReference">The provider reference.</param>
    /// <param name="url">The hosted payment URL.</param>
    public void Open(string providerReference, string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(providerReference);
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        ProviderReference = providerReference;
        Url = url;
        Status = OpenStatus;
    }

    /// <summary>Cancels an open payment link.</summary>
    public void Cancel() => Status = CancelledStatus;
}
