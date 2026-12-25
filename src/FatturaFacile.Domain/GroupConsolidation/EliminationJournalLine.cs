// <copyright file="EliminationJournalLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>A line of a consolidation journal.</summary>
public sealed class EliminationJournalLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the perimeter.</summary>
    public Guid PerimeterId { get; set; }

    /// <summary>Gets or sets the journal.</summary>
    public Guid JournalId { get; set; }

    /// <summary>Gets or sets the line number.</summary>
    public int LineNo { get; set; }

    /// <summary>Gets or sets the group account.</summary>
    public string AccountCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the account name.</summary>
    public string AccountName { get; set; } = string.Empty;

    /// <summary>Gets or sets the entity.</summary>
    public Guid? NodeId { get; set; }

    /// <summary>Gets or sets the counterparty entity.</summary>
    public Guid? CounterpartyNodeId { get; set; }

    /// <summary>Gets or sets the debit.</summary>
    public decimal Debit { get; set; }

    /// <summary>Gets or sets the credit.</summary>
    public decimal Credit { get; set; }

    /// <summary>Gets or sets the rate applied.</summary>
    public decimal? FxRate { get; set; }

    /// <summary>Gets or sets the calculation.</summary>
    public string? Formula { get; set; }

    /// <summary>Gets or sets the source reference.</summary>
    public string? SourceRef { get; set; }

    /// <summary>Gets or sets a value indicating whether it books an unresolved difference.</summary>
    public bool IsVariance { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
