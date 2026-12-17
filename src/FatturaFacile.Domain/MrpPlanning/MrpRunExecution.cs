// <copyright file="MrpRunExecution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MrpPlanning;

/// <summary>An execution of the material and capacity requirements planning.</summary>
public sealed class MrpRunExecution : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run code.</summary>
    public string RunCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = MrpVocabulary.Running;

    /// <summary>Gets or sets the run mode.</summary>
    public string RunMode { get; set; } = MrpVocabulary.Regenerative;

    /// <summary>Gets or sets the planning horizon in days.</summary>
    public int PlanningHorizonDays { get; set; }

    /// <summary>Gets or sets the capacity scheduling mode.</summary>
    public string CapacitySchedulingMode { get; set; } = MrpVocabulary.Infinite;

    /// <summary>Gets or sets the scheduling direction.</summary>
    public string SchedulingDirection { get; set; } = MrpVocabulary.Backward;

    /// <summary>Gets or sets a value indicating whether customs days are added across the Swiss border.</summary>
    public bool IncludeCrossBorderCustomsLeadTime { get; set; }

    /// <summary>Gets or sets a value indicating whether supplier shutdowns are skipped.</summary>
    public bool ApplySupplierShutdownCalendars { get; set; }

    /// <summary>Gets or sets the start time.</summary>
    public DateTime StartedAt { get; set; }

    /// <summary>Gets or sets the end time.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets the duration in milliseconds.</summary>
    public int? ExecutionDurationMs { get; set; }

    /// <summary>Gets or sets the figures of the run.</summary>
    public MrpRunMetrics SummaryMetrics { get; set; } = new();

    /// <summary>Gets or sets the planning input signature of each item, used by net change runs.</summary>
    public IDictionary<string, string> ItemSignatures { get; set; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets or sets the failure message.</summary>
    public string? ErrorMessage { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
