// <copyright file="PagoPaIntermediaryConfig.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>
/// The connection of a creditor to PagoPA through an intermediary ("pagopa_intermediary_configs"): who the creditor is, how its
/// payment notices are numbered, where the services are, and the accounts the payments go to.
/// </summary>
public sealed class PagoPaIntermediaryConfig : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the company the creditor is.</summary>
    public Guid? CompanyId { get; set; }

    /// <summary>Gets or sets the fiscal code of the creditor, 11 digits.</summary>
    public string CreditorFiscalCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the creditor.</summary>
    public string CreditorName { get; set; } = string.Empty;

    /// <summary>Gets or sets the station of the intermediary.</summary>
    public string StationId { get; set; } = string.Empty;

    /// <summary>Gets or sets the intermediary.</summary>
    public string IntermediaryId { get; set; } = string.Empty;

    /// <summary>Gets or sets the application code, two digits.</summary>
    public string ApplicationCode { get; set; } = "02";

    /// <summary>Gets or sets the aux digit, see <see cref="PagoPaAuxDigits"/>.</summary>
    public string AuxDigit { get; set; } = PagoPaAuxDigits.Aux3;

    /// <summary>Gets or sets the segregation code, two digits; the aux digit 3 needs it.</summary>
    public string? SegregationCode { get; set; }

    /// <summary>Gets or sets the CBILL code of the creditor.</summary>
    public string? CbillCode { get; set; }

    /// <summary>Gets or sets the transport, see <see cref="PagoPaTransports"/>.</summary>
    public string Transport { get; set; } = PagoPaTransports.Rest;

    /// <summary>Gets or sets the provider, see <see cref="PagoPaProviders"/>.</summary>
    public string Provider { get; set; } = PagoPaProviders.Sandbox;

    /// <summary>Gets or sets the address of the GPD services.</summary>
    public string? GpdBaseUrl { get; set; }

    /// <summary>Gets or sets the address of the ACA services.</summary>
    public string? AcaBaseUrl { get; set; }

    /// <summary>Gets or sets the address of the flows of the settlement (FdR).</summary>
    public string? FdrBaseUrl { get; set; }

    /// <summary>Gets or sets the protected key of the services.</summary>
    public string? ApiKey { get; set; }

    /// <summary>Gets or sets the protected client certificate.</summary>
    public string? MtlsCertificatePem { get; set; }

    /// <summary>Gets or sets the protected private key of the client certificate.</summary>
    public string? MtlsPrivateKeyPem { get; set; }

    /// <summary>Gets or sets the service of the creditor on the App IO.</summary>
    public string? AppIoServiceId { get; set; }

    /// <summary>Gets or sets the protected key of the service on the App IO.</summary>
    public string? AppIoApiKey { get; set; }

    /// <summary>Gets or sets the IBAN the payments go to.</summary>
    public string? DefaultIban { get; set; }

    /// <summary>Gets or sets the second IBAN.</summary>
    public string? SecondaryIban { get; set; }

    /// <summary>Gets or sets the rules that split a payment between beneficiaries, as JSON.</summary>
    public string? SplitRules { get; set; }

    /// <summary>Gets or sets the secret part of the address of the webhook of PagoPA.</summary>
    public string WebhookSlug { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected secret that signs the calls of PagoPA.</summary>
    public string? WebhookSecret { get; set; }

    /// <summary>Gets or sets a value indicating whether the configuration is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
