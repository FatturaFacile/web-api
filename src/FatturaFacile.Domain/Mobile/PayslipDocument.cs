// <copyright file="PayslipDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Mobile;

/// <summary>
/// A document published to the drawer of an employee: a payslip, a CU or a Lohnausweis (table "payslip_documents"), with the read
/// receipt of the first opening.
/// </summary>
public sealed class PayslipDocument : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest title.</summary>
    public const int TitleMaxLength = 191;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee the document belongs to.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the kind of the document, one of <see cref="PayslipDocumentTypes"/>.</summary>
    public string DocumentType { get; set; } = PayslipDocumentTypes.Payslip;

    /// <summary>Gets or sets the year of the period.</summary>
    public int PeriodYear { get; set; }

    /// <summary>Gets or sets the month of the period, empty for the annual documents.</summary>
    public int? PeriodMonth { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the path of the PDF in the file store; it is never shown by the API.</summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the country of the document, "IT" or "CH".</summary>
    public string? Country { get; set; }

    /// <summary>Gets or sets when the document was published to the employee.</summary>
    public DateTime? PublishedAt { get; set; }

    /// <summary>Gets or sets when the employee first opened the document.</summary>
    public DateTime? ReadAt { get; set; }

    /// <summary>Gets or sets the address the document was first opened from; it is never shown by the API.</summary>
    public string? ReadIp { get; set; }

    /// <summary>Gets or sets the device the document was first opened on.</summary>
    public string? ReadDeviceId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
