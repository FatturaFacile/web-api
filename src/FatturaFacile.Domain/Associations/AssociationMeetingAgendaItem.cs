// <copyright file="AssociationMeetingAgendaItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A point of the agenda; one linked to an enrolment application carries the decision of the board on it.</summary>
public sealed class AssociationMeetingAgendaItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the meeting.</summary>
    public Guid MeetingId { get; set; }

    /// <summary>Gets or sets the position on the agenda.</summary>
    public int Position { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the enrolment application the point is about.</summary>
    public Guid? ApplicationId { get; set; }

    /// <summary>Gets or sets the decision: approved or rejected.</summary>
    public string? Decision { get; set; }

    /// <summary>Gets or sets the notes of the decision.</summary>
    public string? DecisionNotes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
