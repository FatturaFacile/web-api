// <copyright file="PayrollFrontierNotice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>A notice to a frontier worker about the teleworking threshold. The notice is recorded here; the delivery channels are not part of the module yet.</summary>
public sealed class PayrollFrontierNotice : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the calendar year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the level of the threshold when the notice was sent: warning, critical or breach.</summary>
    public string Level { get; set; } = string.Empty;

    /// <summary>Gets or sets the projected teleworking ratio in percent.</summary>
    public decimal RatioPercent { get; set; }

    /// <summary>Gets or sets the message of the sender.</summary>
    public string? Message { get; set; }

    /// <summary>Gets or sets the user who sent the notice.</summary>
    public Guid? SentBy { get; set; }

    /// <summary>Gets or sets the moment the notice was sent.</summary>
    public DateTime SentAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
