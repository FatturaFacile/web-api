// <copyright file="PortalServiceReportLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Portal;

/// <summary>
/// A line item belonging to a <see cref="PortalServiceReport"/> (table "portal_service_report_lines").
/// </summary>
public sealed class PortalServiceReportLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of text fields.</summary>
    public const int TextMaxLength = 255;

    /// <summary>The maximum length of the unit of measure.</summary>
    public const int UnitMaxLength = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="PortalServiceReportLine"/> class.
    /// </summary>
    /// <param name="serviceReportId">The parent service report identifier.</param>
    /// <param name="description">The line description.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="unitOfMeasure">The optional unit of measure.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <param name="lineTotal">The line total.</param>
    /// <param name="position">The display order position.</param>
    public PortalServiceReportLine(
        Guid serviceReportId,
        string description,
        decimal quantity,
        string? unitOfMeasure,
        decimal unitPrice,
        decimal lineTotal,
        int position = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ServiceReportId = serviceReportId;
        Description = description;
        Quantity = quantity;
        UnitOfMeasure = unitOfMeasure;
        UnitPrice = unitPrice;
        LineTotal = lineTotal;
        Position = position;
    }

    /// <summary>Initializes a new instance of the <see cref="PortalServiceReportLine"/> class for the persistence layer.</summary>
    private PortalServiceReportLine()
    {
        Description = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the parent service report identifier.</summary>
    public Guid ServiceReportId { get; }

    /// <summary>Gets the line description.</summary>
    public string Description { get; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; }

    /// <summary>Gets the unit of measure, if any.</summary>
    public string? UnitOfMeasure { get; }

    /// <summary>Gets the unit price.</summary>
    public decimal UnitPrice { get; }

    /// <summary>Gets the line total.</summary>
    public decimal LineTotal { get; }

    /// <summary>Gets the display order position.</summary>
    public int Position { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
