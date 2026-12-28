// <copyright file="PaymentTerminalTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalPrinters;

/// <summary>A payment on an EFT/POS terminal or TWINT (table "payment_terminal_transactions").</summary>
public sealed class PaymentTerminalTransaction : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the till order.</summary>
    public Guid? PosOrderId { get; set; }

    /// <summary>Gets or sets the device.</summary>
    public Guid FiscalDeviceId { get; set; }

    /// <summary>Gets or sets the terminal provider.</summary>
    public string Provider { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the state; "Approved" settles a receipt.</summary>
    public string Status { get; set; } = "Initiated";

    /// <summary>Gets or sets the reference of the terminal.</summary>
    public string? TerminalReferenceId { get; set; }

    /// <summary>Gets or sets the authorisation code.</summary>
    public string? AuthorizationCode { get; set; }

    /// <summary>Gets or sets the masked card number.</summary>
    public string? MaskedPan { get; set; }

    /// <summary>Gets or sets the card brand.</summary>
    public string? CardBrand { get; set; }

    /// <summary>Gets or sets the TWINT QR payload.</summary>
    public string? QrPayload { get; set; }

    /// <summary>Gets or sets the raw request.</summary>
    public string? RawRequest { get; set; }

    /// <summary>Gets or sets the raw answer.</summary>
    public string? RawResponse { get; set; }

    /// <summary>Gets or sets when the payment ended.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
