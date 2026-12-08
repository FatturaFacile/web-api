// <copyright file="EbillTransmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// An invoice handed to the eBill network ("ebill_transmissions"). Only the identifying columns are mapped so far (they
/// protect an issuer in use); the lifecycle columns arrive with slice B6d.
/// </summary>
public sealed class EbillTransmission : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbillTransmission"/> class.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="issuerSettingId">The issuer that sends it.</param>
    /// <param name="idempotencyKey">The unique key of the submission.</param>
    /// <param name="billerId">The Biller ID.</param>
    /// <param name="recipientId">The participant id of the recipient.</param>
    /// <param name="invoiceAmount">The amount of the invoice.</param>
    /// <param name="currency">The currency of the invoice.</param>
    public EbillTransmission(Guid invoiceId, Guid? issuerSettingId, string idempotencyKey, string billerId, string recipientId, decimal invoiceAmount, string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(idempotencyKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(billerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(recipientId);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        InvoiceId = invoiceId;
        IssuerSettingId = issuerSettingId;
        IdempotencyKey = idempotencyKey;
        BillerId = billerId;
        RecipientId = recipientId;
        InvoiceAmount = invoiceAmount;
        Currency = currency;
    }

    private EbillTransmission()
    {
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; }

    /// <summary>Gets the issuer that sends it.</summary>
    public Guid? IssuerSettingId { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; } = EbillTransmissionStatuses.Draft;

    /// <summary>Gets the unique key of the submission.</summary>
    public string IdempotencyKey { get; } = string.Empty;

    /// <summary>Gets the Biller ID.</summary>
    public string BillerId { get; } = string.Empty;

    /// <summary>Gets the participant id of the recipient.</summary>
    public string RecipientId { get; } = string.Empty;

    /// <summary>Gets the amount of the invoice.</summary>
    public decimal InvoiceAmount { get; }

    /// <summary>Gets the currency of the invoice.</summary>
    public string Currency { get; } = string.Empty;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
