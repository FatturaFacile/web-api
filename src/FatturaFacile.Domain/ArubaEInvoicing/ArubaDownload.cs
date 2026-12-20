// <copyright file="ArubaDownload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>A request to download documents of several invoices as one archive.</summary>
public sealed class ArubaDownload : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the direction of the invoices, see <see cref="ArubaDirections"/>.</summary>
    public string Direction { get; set; } = ArubaDirections.Out;

    /// <summary>Gets or sets the transmissions to download.</summary>
    public IReadOnlyList<Guid> InvoiceIds { get; set; } = [];

    /// <summary>Gets or sets the documents to download, see <see cref="ArubaDownloadTypes"/>.</summary>
    public IReadOnlyList<string> Types { get; set; } = [];

    /// <summary>Gets or sets the job of Aruba that prepares the archive.</summary>
    public string? JobId { get; set; }

    /// <summary>Gets or sets the state, see <see cref="ArubaDownloadStatuses"/>.</summary>
    public string Status { get; set; } = ArubaDownloadStatuses.Requested;

    /// <summary>Gets or sets the stored path of the archive.</summary>
    public string? StoragePath { get; set; }

    /// <summary>Gets or sets why the archive could not be prepared.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets when the archive was requested.</summary>
    public DateTime? RequestedAt { get; set; }

    /// <summary>Gets or sets when the archive was stored.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
