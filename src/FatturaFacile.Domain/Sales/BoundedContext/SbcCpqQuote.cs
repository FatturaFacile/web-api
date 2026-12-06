// <copyright file="SbcCpqQuote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

#pragma warning disable RCS1085 // The backing fields are assigned by the domain methods while the properties stay init-only.

/// <summary>
/// A CPQ quote of the sales bounded context (table "sbc_cpq_quotes").
/// </summary>
public sealed class SbcCpqQuote : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The quote status after the electronic signature.
    /// </summary>
    public const string StatusAccepted = "accepted";

    /// <summary>
    /// The quote status after the conversion to an order.
    /// </summary>
    public const string StatusConverted = "converted";

    /// <summary>
    /// The signature status of a signed quote.
    /// </summary>
    public const string SignatureSigned = "signed";

    private Guid? _convertedOrderId;
    private string? _signatureAuditTrail;
    private string _signatureStandard = string.Empty;
    private string _signatureStatus = string.Empty;
    private string _status = string.Empty;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the parent quote identifier.
    /// </summary>
    public Guid? ParentQuoteId { get; init; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the opportunity identifier.
    /// </summary>
    public Guid? OpportunityId { get; init; }

    /// <summary>
    /// Gets the quote number.
    /// </summary>
    public string QuoteNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets the version number.
    /// </summary>
    public int VersionNumber { get; init; }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Gets the valid until.
    /// </summary>
    public DateOnly? ValidUntil { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the payment terms code.
    /// </summary>
    public string PaymentTermsCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the lines.
    /// </summary>
    public string? Lines { get; init; }

    /// <summary>
    /// Gets the total net.
    /// </summary>
    public decimal TotalNet { get; init; }

    /// <summary>
    /// Gets the total tax.
    /// </summary>
    public decimal TotalTax { get; init; }

    /// <summary>
    /// Gets the total gross.
    /// </summary>
    public decimal TotalGross { get; init; }

    /// <summary>
    /// Gets the signature standard.
    /// </summary>
    public string SignatureStandard
    {
        get => _signatureStandard;
        init => _signatureStandard = value;
    }

    /// <summary>
    /// Gets the signature status.
    /// </summary>
    public string SignatureStatus
    {
        get => _signatureStatus;
        init => _signatureStatus = value;
    }

    /// <summary>
    /// Gets the signature audit trail.
    /// </summary>
    public string? SignatureAuditTrail
    {
        get => _signatureAuditTrail;
        init => _signatureAuditTrail = value;
    }

    /// <summary>
    /// Gets the converted order identifier.
    /// </summary>
    public Guid? ConvertedOrderId
    {
        get => _convertedOrderId;
        init => _convertedOrderId = value;
    }

    /// <summary>
    /// Gets the converted invoice identifier.
    /// </summary>
    public Guid? ConvertedInvoiceId { get; init; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status
    {
        get => _status;
        init => _status = value;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the electronic signature of the quote.
    /// </summary>
    /// <param name="standard">The signature standard.</param>
    /// <param name="auditTrail">The signature audit trail (JSON) including the new signature.</param>
    public void Sign(string standard, string auditTrail)
    {
        _signatureStandard = standard;
        _signatureStatus = SignatureSigned;
        _signatureAuditTrail = auditTrail;
        _status = StatusAccepted;
    }

    /// <summary>
    /// Records the sales order the signed quote was converted to.
    /// </summary>
    /// <param name="orderId">The sales order.</param>
    public void MarkConvertedToOrder(Guid orderId)
    {
        _convertedOrderId = orderId;
        _status = StatusConverted;
    }
}
