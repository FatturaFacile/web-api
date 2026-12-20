// <copyright file="SelfInvoiceSdiLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Esterometro;

/// <summary>An event of the life of a self-invoice, table "self_invoice_sdi_logs" (Laravel "SelfInvoiceSdiLog").</summary>
public sealed class SelfInvoiceSdiLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the self-invoice.</summary>
    public Guid SelfInvoiceId { get; set; }

    /// <summary>Gets or sets the kind of event.</summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>Gets or sets the status before the event.</summary>
    public string? FromStatus { get; set; }

    /// <summary>Gets or sets the status after the event.</summary>
    public string? ToStatus { get; set; }

    /// <summary>Gets or sets the identifier SDI gave to the transmission.</summary>
    public string? SdiIdentificativo { get; set; }

    /// <summary>Gets or sets the name of the file.</summary>
    public string? SdiFilename { get; set; }

    /// <summary>Gets or sets the error code.</summary>
    public string? ErrorCode { get; set; }

    /// <summary>Gets or sets the error description.</summary>
    public string? ErrorDescription { get; set; }

    /// <summary>Gets or sets the raw payload of the event.</summary>
    public string? RawPayload { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
