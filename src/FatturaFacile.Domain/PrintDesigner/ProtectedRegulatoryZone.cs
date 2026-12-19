// <copyright file="ProtectedRegulatoryZone.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>A regulatory area of the page of a template that the designer locks.</summary>
public sealed class ProtectedRegulatoryZone : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the template.</summary>
    public Guid TemplateId { get; set; }

    /// <summary>Gets or sets the zone type, see <see cref="PrintZoneTypes"/>.</summary>
    public string ZoneType { get; set; } = PrintZoneTypes.SwissQrBill;

    /// <summary>Gets or sets the JSON object with the locked width, height and anchor.</summary>
    public string LockedDimensionsMm { get; set; } = "{}";

    /// <summary>Gets or sets the font the zone enforces.</summary>
    public string EnforcedFontFamily { get; set; } = PrintZoneTypes.DefaultFont;

    /// <summary>Gets or sets a value indicating whether the scissors line of the perforation is printed.</summary>
    public bool PerforationScissorsLineEnabled { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the zone is locked.</summary>
    public bool IsLocked { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
