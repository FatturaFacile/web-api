// <copyright file="RosterShiftTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ShiftPlanning;

/// <summary>A reusable shift of the roster scheduler: a code, a localized name, the local start and end and the surcharge flags.</summary>
public sealed class RosterShiftTemplate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name per language, as a JSON object (it, de, fr, en).</summary>
    public string NameJson { get; set; } = "{}";

    /// <summary>Gets or sets the local start of the shift.</summary>
    public TimeOnly StartTime { get; set; }

    /// <summary>Gets or sets the local end; at or before the start it falls on the next day.</summary>
    public TimeOnly EndTime { get; set; }

    /// <summary>Gets or sets the unpaid break in minutes.</summary>
    public int BreakMinutes { get; set; }

    /// <summary>Gets or sets the display color (#RRGGBB).</summary>
    public string ColorHex { get; set; } = "#1890FF";

    /// <summary>Gets or sets a value indicating whether the night surcharge applies.</summary>
    public bool NightSurchargeApplicable { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the shift is an on-call duty.</summary>
    public bool IsOnCall { get; set; }

    /// <summary>Gets or sets a value indicating whether the template can be used for new shifts.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
