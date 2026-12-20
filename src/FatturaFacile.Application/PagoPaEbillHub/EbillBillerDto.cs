// <copyright file="EbillBillerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>A biller profile; the secrets are never returned, only whether they are stored.</summary>
public sealed record EbillBillerDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company the biller issues the invoices for.</summary>
    public Guid? CompanyId { get; init; }

    /// <summary>Gets the name of that company.</summary>
    public string? CompanyName { get; init; }

    /// <summary>Gets the Biller ID at the network.</summary>
    public string BillerId { get; init; } = string.Empty;

    /// <summary>Gets the name of the biller.</summary>
    public string BillerName { get; init; } = string.Empty;

    /// <summary>Gets the UID of the biller.</summary>
    public string? UidChe { get; init; }

    /// <summary>Gets the VAT number of the biller.</summary>
    public string? VatNumberChe { get; init; }

    /// <summary>Gets the network.</summary>
    public string NetworkPartner { get; init; } = string.Empty;

    /// <summary>Gets the provider.</summary>
    public string Provider { get; init; } = string.Empty;

    /// <summary>Gets the address of the API of the provider.</summary>
    public string? ApiBaseUrl { get; init; }

    /// <summary>Gets a value indicating whether a signing certificate is stored.</summary>
    public bool HasCertificate { get; init; }

    /// <summary>Gets a value indicating whether a private key is stored.</summary>
    public bool HasPrivateKey { get; init; }

    /// <summary>Gets when the signing certificate expires.</summary>
    public DateTime? CertificateExpiresAt { get; init; }

    /// <summary>Gets the IBAN invoices are paid to.</summary>
    public string? DefaultIban { get; init; }

    /// <summary>Gets the QR-IBAN of the QR-bills.</summary>
    public string? DefaultQrIban { get; init; }

    /// <summary>Gets a value indicating whether standing approvals are enabled.</summary>
    public bool StandingApprovalEnabled { get; init; }

    /// <summary>Gets the fallback channel.</summary>
    public string FallbackChannel { get; init; } = string.Empty;

    /// <summary>Gets the hours before the fallback channel is used.</summary>
    public int FallbackDelayHours { get; init; }

    /// <summary>Gets a value indicating whether the courtesy PDF goes with the eBill.</summary>
    public bool AttachCourtesyPdf { get; init; }

    /// <summary>Gets the path of the webhook of the network.</summary>
    public string WebhookPath { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the biller is in use.</summary>
    public bool Active { get; init; }
}
