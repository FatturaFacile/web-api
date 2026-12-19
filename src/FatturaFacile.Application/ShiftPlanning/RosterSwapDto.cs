// <copyright file="RosterSwapDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A swap request of a shift.</summary>
public sealed record RosterSwapDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee who offers the shift.</summary>
    public Guid RequesterEmployeeId { get; init; }

    /// <summary>Gets the colleague the shift is offered to, or null for a broadcast.</summary>
    public Guid? TargetPeerEmployeeId { get; init; }

    /// <summary>Gets a value indicating whether the offer goes to every qualified colleague.</summary>
    public bool IsBroadcast { get; init; }

    /// <summary>Gets the offered shift.</summary>
    public Guid ShiftAssignmentId { get; init; }

    /// <summary>Gets the shift received in exchange.</summary>
    public Guid? TargetShiftAssignmentId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the moment the colleague answered.</summary>
    public DateTime? PeerRespondedAt { get; init; }

    /// <summary>Gets the manager who decided.</summary>
    public Guid? ReviewedByUserId { get; init; }

    /// <summary>Gets the moment the manager decided.</summary>
    public DateTime? ReviewedAt { get; init; }

    /// <summary>Gets the reason of a rejection.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the offered shift.</summary>
    public RosterAssignmentDto? Assignment { get; init; }

    /// <summary>Gets the shift received in exchange.</summary>
    public RosterAssignmentDto? TargetAssignment { get; init; }

    /// <summary>Gets the moment the request was made.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets what the swap changes for the two employees; only the manager inbox shows it, for a swap waiting for the manager.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RosterSwapImpactDto? ComplianceImpact { get; init; }
}
