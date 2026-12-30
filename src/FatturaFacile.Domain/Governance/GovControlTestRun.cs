// <copyright file="GovControlTestRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>One test of a control with its result and the evidence documents (table "gov_control_test_runs").</summary>
public sealed class GovControlTestRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the tested control.</summary>
    public Guid ControlId { get; set; }

    /// <summary>Gets or sets the day of the test.</summary>
    public DateOnly TestedOn { get; set; }

    /// <summary>Gets or sets who tested it.</summary>
    public Guid? TesterId { get; set; }

    /// <summary>Gets or sets the result.</summary>
    public string Result { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of items sampled.</summary>
    public int? SampleSize { get; set; }

    /// <summary>Gets or sets the number of exceptions.</summary>
    public int? ExceptionsFound { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the DMS documents used as evidence.</summary>
    public IList<Guid> EvidenceDocumentIds { get; set; } = [];

    /// <summary>Gets or sets the finding raised by the test.</summary>
    public Guid? FindingId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
