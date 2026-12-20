// <copyright file="ArubaTransmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>An invoice that was sent or received through Aruba, with its state at the SDI.</summary>
public sealed class ArubaTransmission : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the direction, see <see cref="ArubaDirections"/>.</summary>
    public string Direction { get; set; } = ArubaDirections.Out;

    /// <summary>Gets or sets the identifier of the file at Aruba.</summary>
    public string? ArubaId { get; set; }

    /// <summary>Gets or sets the name of the invoice file.</summary>
    public string Filename { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the invoice at the SDI.</summary>
    public string? SdiId { get; set; }

    /// <summary>Gets or sets the numeric state code of Aruba.</summary>
    public int? StatusCode { get; set; }

    /// <summary>Gets or sets the state, see <see cref="ArubaInvoiceStatuses"/>.</summary>
    public string Status { get; set; } = ArubaInvoiceStatuses.Processing;

    /// <summary>Gets or sets the description of the state.</summary>
    public string? StatusDescription { get; set; }

    /// <summary>Gets or sets the type of the document.</summary>
    public string? DocType { get; set; }

    /// <summary>Gets or sets the type of the invoice.</summary>
    public string? InvoiceType { get; set; }

    /// <summary>Gets or sets the name of the sender.</summary>
    public string? SenderDescription { get; set; }

    /// <summary>Gets or sets the VAT number of the sender.</summary>
    public string? SenderVatCode { get; set; }

    /// <summary>Gets or sets the fiscal code of the sender.</summary>
    public string? SenderFiscalCode { get; set; }

    /// <summary>Gets or sets the name of the receiver.</summary>
    public string? ReceiverDescription { get; set; }

    /// <summary>Gets or sets the VAT number of the receiver.</summary>
    public string? ReceiverVatCode { get; set; }

    /// <summary>Gets or sets the fiscal code of the receiver.</summary>
    public string? ReceiverFiscalCode { get; set; }

    /// <summary>Gets or sets the number of the invoice.</summary>
    public string? InvoiceNumber { get; set; }

    /// <summary>Gets or sets the date of the invoice.</summary>
    public DateOnly? InvoiceDate { get; set; }

    /// <summary>Gets or sets the total of the invoice.</summary>
    public decimal? TotalDocument { get; set; }

    /// <summary>Gets or sets a value indicating whether the file is signed.</summary>
    public bool IsSigned { get; set; }

    /// <summary>Gets or sets a value indicating whether Aruba keeps the proof of preservation.</summary>
    public bool PddAvailable { get; set; }

    /// <summary>Gets or sets where the row came from, see <see cref="ArubaTransmissionSources"/>.</summary>
    public string Source { get; set; } = ArubaTransmissionSources.Sync;

    /// <summary>Gets or sets the code of the error found while reading the archive.</summary>
    public string? SyncErrorCode { get; set; }

    /// <summary>Gets or sets the description of the error found while reading the archive.</summary>
    public string? SyncErrorDescription { get; set; }

    /// <summary>Gets or sets the errors Aruba reported after it accepted the file.</summary>
    public IReadOnlyList<ArubaAsyncError> AsyncErrors { get; set; } = [];

    /// <summary>Gets or sets the issued invoice that was sent.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the received invoice that was imported.</summary>
    public Guid? PassiveInvoiceId { get; set; }

    /// <summary>Gets or sets why the import of the received invoice failed.</summary>
    public string? ImportError { get; set; }

    /// <summary>Gets or sets the stored path of the XML file.</summary>
    public string? XmlPath { get; set; }

    /// <summary>Gets or sets the stored path of the ZIP file.</summary>
    public string? ZipPath { get; set; }

    /// <summary>Gets or sets the stored path of the proof of preservation.</summary>
    public string? PddPath { get; set; }

    /// <summary>Gets or sets when Aruba created the file.</summary>
    public DateTime? ArubaCreatedAt { get; set; }

    /// <summary>Gets or sets when Aruba last changed the file.</summary>
    public DateTime? ArubaUpdatedAt { get; set; }

    /// <summary>Gets or sets when the received invoice was imported.</summary>
    public DateTime? ImportedAt { get; set; }

    /// <summary>Gets or sets when the row was last aligned with Aruba.</summary>
    public DateTime? LastSyncedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
