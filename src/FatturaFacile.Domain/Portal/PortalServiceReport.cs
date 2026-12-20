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

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
