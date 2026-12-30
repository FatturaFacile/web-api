// <copyright file="OaiInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>An electronic invoice exchanged through OpenAPI.com ("oai_invoices").</summary>
public sealed class OaiInvoice : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the country, one of <see cref="OaiCountries"/>.</summary>
    public string Country { get; set; } = OaiCountries.Italy;

    /// <summary>Gets or sets the identifier at OpenAPI.com.</summary>
    public string? RemoteId { get; set; }

    /// <summary>Gets or sets the direction: incoming or outgoing.</summary>
    public string Direction { get; set; } = "outgoing";

    /// <summary>Gets or sets the state, one of <see cref="OaiInvoiceStates"/>.</summary>
    public string State { get; set; } = OaiInvoiceStates.Queued;

    /// <summary>Gets or sets the status told by the exchange (SDI or French platform).</summary>
    public string? ExternalStatus { get; set; }

    /// <summary>Gets or sets the fiscal identifier.</summary>
    public string? FiscalId { get; set; }

    /// <summary>Gets or sets the document type.</summary>
    public string? DocumentType { get; set; }

    /// <summary>Gets or sets the document number.</summary>
    public string? DocumentNumber { get; set; }

    /// <summary>Gets or sets the issue date.</summary>
    public DateOnly? IssueDate { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the total without tax.</summary>
    public decimal? TotalAmountExcludingTax { get; set; }

    /// <summary>Gets or sets the tax.</summary>
    public decimal? TotalTaxAmount { get; set; }

    /// <summary>Gets or sets the total with tax.</summary>
    public decimal? TotalAmountIncludingTax { get; set; }

    /// <summary>Gets or sets the transmission identifier.</summary>
    public string? TransmissionId { get; set; }

    /// <summary>Gets or sets the JSON of the sender.</summary>
    public string? SenderJson { get; set; }

    /// <summary>Gets or sets the JSON of the recipient.</summary>
    public string? RecipientJson { get; set; }

    /// <summary>Gets or sets the JSON of the details of the exchange.</summary>
    public string? DetailsJson { get; set; }

    /// <summary>Gets or sets the JSON of the attachments.</summary>
    public string? AttachmentsJson { get; set; }

    /// <summary>Gets or sets the JSON of a foreign invoice to transmit.</summary>
    public string? RequestPayloadJson { get; set; }

    /// <summary>Gets or sets the FatturaPA XML.</summary>
    public string? XmlPayload { get; set; }

    /// <summary>Gets or sets the reference to a document of this application.</summary>
    public string? LocalInvoiceId { get; set; }

    /// <summary>Gets or sets a value indicating whether it is a sandbox simulation.</summary>
    public bool Simulated { get; set; }

    /// <summary>Gets or sets the transmission attempts.</summary>
    public int Attempts { get; set; }

    /// <summary>Gets or sets the error code.</summary>
    public string? ErrorCode { get; set; }

    /// <summary>Gets or sets the error message.</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>Gets or sets when the service accepted the transmission.</summary>
    public DateTime? TransmittedAt { get; set; }

    /// <summary>Gets or sets when the row was last answered by the service.</summary>
    public DateTime? LastSyncedAt { get; set; }

    /// <summary>Gets or sets the earliest next attempt of a queued transmission.</summary>
    public DateTime? NextAttemptAt { get; set; }

    /// <summary>Gets or sets when a transmission in progress was claimed.</summary>
    public DateTime? ClaimedAt { get; set; }

    /// <summary>Gets or sets the concurrency token of the claim.</summary>
    public int LockVersion { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
