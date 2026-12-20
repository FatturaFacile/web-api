// <copyright file="EbillBillerProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>
/// A biller of the eBill hub ("ebill_biller_profiles"): the identity of the company at the network, the way it connects, its
/// payment accounts and what happens to an invoice whose debtor cannot receive an eBill.
/// </summary>
public sealed class EbillBillerProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the company the biller issues the invoices for.</summary>
    public Guid? CompanyId { get; set; }

    /// <summary>Gets or sets the Biller ID at the network.</summary>
    public string BillerId { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the biller.</summary>
    public string BillerName { get; set; } = string.Empty;

    /// <summary>Gets or sets the UID (CHE number) of the biller.</summary>
    public string? UidChe { get; set; }

    /// <summary>Gets or sets the VAT number of the biller.</summary>
    public string? VatNumberChe { get; set; }

    /// <summary>Gets or sets the network, see <see cref="EbillNetworks"/>.</summary>
    public string NetworkPartner { get; set; } = EbillNetworks.SixPaynet;

    /// <summary>Gets or sets the connection provider, see <see cref="EbillProviders"/>.</summary>
    public string Provider { get; set; } = EbillProviders.SandboxSimulator;

    /// <summary>Gets or sets the address of the API of the provider.</summary>
    public string? ApiBaseUrl { get; set; }

    /// <summary>Gets or sets the client identifier at the provider.</summary>
    public string? ClientId { get; set; }

    /// <summary>Gets or sets the protected client secret.</summary>
    public string? ClientSecret { get; set; }

    /// <summary>Gets or sets the protected signing certificate.</summary>
    public string? SigningCertificatePem { get; set; }

    /// <summary>Gets or sets the protected private key.</summary>
    public string? PrivateKeyPem { get; set; }

    /// <summary>Gets or sets when the signing certificate expires.</summary>
    public DateTime? CertificateExpiresAt { get; set; }

    /// <summary>Gets or sets the IBAN invoices are paid to.</summary>
    public string? DefaultIban { get; set; }

    /// <summary>Gets or sets the QR-IBAN of the QR-bills.</summary>
    public string? DefaultQrIban { get; set; }

    /// <summary>Gets or sets a value indicating whether debtors can approve the invoices of the biller once and for all.</summary>
    public bool StandingApprovalEnabled { get; set; }

    /// <summary>Gets or sets the channel of the invoices that cannot be sent as eBills, see <see cref="EbillFallbackChannels"/>.</summary>
    public string FallbackChannel { get; set; } = EbillFallbackChannels.EmailQrBill;

    /// <summary>Gets or sets how many hours the hub waits before the fallback channel is used.</summary>
    public int FallbackDelayHours { get; set; }

    /// <summary>Gets or sets a value indicating whether the courtesy PDF goes with the eBill.</summary>
    public bool AttachCourtesyPdf { get; set; } = true;

    /// <summary>Gets or sets the secret part of the address of the webhook of the network.</summary>
    public string WebhookSlug { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected secret that signs the calls of the network.</summary>
    public string? WebhookSecret { get; set; }

    /// <summary>Gets or sets a value indicating whether the biller is in use.</summary>
    public bool Active { get; set; } = true;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
