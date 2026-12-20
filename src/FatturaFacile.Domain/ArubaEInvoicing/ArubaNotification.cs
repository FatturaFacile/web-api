// <copyright file="ArubaNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>A notification of the SDI about an invoice.</summary>
public sealed class ArubaNotification : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the transmission the notification is about.</summary>
    public Guid? ArubaTransmissionId { get; set; }

    /// <summary>Gets or sets the direction of the invoice, see <see cref="ArubaDirections"/>.</summary>
    public string Direction { get; set; } = ArubaDirections.Out;

    /// <summary>Gets or sets the type of the notification (NS, RC, MC, NE, DT, AT or MT).</summary>
    public string NotifyType { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the notification file.</summary>
    public string Filename { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the invoice file the notification is about.</summary>
    public string? InvoiceFilename { get; set; }

    /// <summary>Gets or sets the identifier of the invoice at the SDI.</summary>
    public string? SdiId { get; set; }

    /// <summary>Gets or sets the result of the notification.</summary>
    public string? Result { get; set; }

    /// <summary>Gets or sets the outcome code of the notification.</summary>
    public string? OutcomeCode { get; set; }

    /// <summary>Gets or sets when the SDI sent the notification.</summary>
    public DateTime? NotifiedAt { get; set; }

    /// <summary>Gets or sets the XML of the notification.</summary>
    public string? XmlContent { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
