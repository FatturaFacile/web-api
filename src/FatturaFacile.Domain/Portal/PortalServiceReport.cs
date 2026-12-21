// <copyright file="PortalServiceReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Portal;

/// <summary>
/// A customer service report visible in the customer portal (table "portal_service_reports").
/// </summary>
public sealed class PortalServiceReport : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of text fields.</summary>
    public const int TextMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="PortalServiceReport"/> class.
    /// </summary>
    /// <param name="contactId">The customer contact identifier.</param>
    /// <param name="reportNumber">The service report number.</param>
    /// <param name="status">The report status.</param>
    public PortalServiceReport(Guid contactId, string reportNumber, string status = "completed")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reportNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        ContactId = contactId;
        ReportNumber = reportNumber;
        Status = status;
    }

    /// <summary>Initializes a new instance of the <see cref="PortalServiceReport"/> class for the persistence layer.</summary>
    private PortalServiceReport()
    {
        ReportNumber = string.Empty;
        Status = "completed";
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the customer contact identifier.</summary>
    public Guid ContactId { get; }

    /// <summary>Gets the service report number.</summary>
    public string ReportNumber { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; }

    /// <summary>Gets the report date, if any.</summary>
    public DateOnly? ReportDate { get; private set; }

    /// <summary>Gets the site address, if any.</summary>
    public string? SiteAddress { get; private set; }

    /// <summary>Gets the customer-visible notes, if any.</summary>
    public string? CustomerNotes { get; private set; }

    /// <summary>Gets the total hours recorded on the service report.</summary>
    public decimal TotalHours { get; private set; }

    /// <summary>Gets when the service report was signed, if any.</summary>
    public DateTime? SignedAt { get; private set; }

    /// <summary>Gets a value indicating whether the service report is visible on the portal.</summary>
    public bool IsPortalVisible { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Configures service report details.</summary>
    /// <param name="reportDate">The report date.</param>
    /// <param name="siteAddress">The site address.</param>
    /// <param name="customerNotes">The customer-visible notes.</param>
    /// <param name="totalHours">The total hours.</param>
    public void SetDetails(DateOnly? reportDate, string? siteAddress, string? customerNotes, decimal totalHours)
    {
        ReportDate = reportDate;
        SiteAddress = siteAddress;
        CustomerNotes = customerNotes;
        TotalHours = totalHours;
    }

    /// <summary>Marks the service report as signed.</summary>
    /// <param name="signedAt">The signing timestamp.</param>
    public void Sign(DateTime signedAt) => SignedAt = signedAt;

    /// <summary>Sets whether the service report is visible on the customer portal.</summary>
    /// <param name="visible">Whether the report is visible.</param>
    public void SetPortalVisibility(bool visible) => IsPortalVisible = visible;
}
