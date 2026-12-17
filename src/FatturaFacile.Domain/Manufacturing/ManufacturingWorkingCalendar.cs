// <copyright file="ManufacturingWorkingCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A shop floor calendar: weekly shifts, planned shutdowns and the public holidays of a country and region.</summary>
public sealed class ManufacturingWorkingCalendar : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the IANA time zone of the shift times.</summary>
    public string Timezone { get; set; } = "Europe/Zurich";

    /// <summary>Gets or sets the country, CH or IT.</summary>
    public string CountryCode { get; set; } = "CH";

    /// <summary>Gets or sets the Swiss canton or Italian province.</summary>
    public string? RegionCode { get; set; }

    /// <summary>Gets or sets a value indicating whether this is the default calendar.</summary>
    public bool IsDefault { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
