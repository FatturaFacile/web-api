// <copyright file="CreditCollectionAction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>
/// Something done on a collection case: a dunning step or a free action such as a call or a note; the Laravel table
/// "credit_collection_actions".
/// </summary>
public sealed class CreditCollectionAction : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the case.</summary>
    public Guid CaseId { get; set; }

    /// <summary>Gets or sets the step of the strategy, for a dunning step.</summary>
    public Guid? StepId { get; set; }

    /// <summary>Gets or sets the kind of action, one of <see cref="CreditActionTypes"/>.</summary>
    public string ActionType { get; set; } = CreditActionTypes.Note;

    /// <summary>Gets or sets the channel.</summary>
    public string? Channel { get; set; }

    /// <summary>Gets or sets the day the action was done.</summary>
    public DateOnly PerformedOn { get; set; }

    /// <summary>Gets or sets the user who did it.</summary>
    public Guid? PerformedBy { get; set; }

    /// <summary>Gets or sets the fee charged to the customer.</summary>
    public decimal FeeAmount { get; set; }

    /// <summary>Gets or sets the outcome.</summary>
    public string? Outcome { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
