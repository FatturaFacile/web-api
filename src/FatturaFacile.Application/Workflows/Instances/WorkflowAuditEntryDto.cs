// <copyright file="WorkflowAuditEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>A link of the audit chain.</summary>
public sealed record WorkflowAuditEntryDto
{
    /// <summary>Gets the entry id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position in the chain.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the instance.</summary>
    public Guid WorkflowInstanceId { get; init; }

    /// <summary>Gets the step.</summary>
    public Guid? WorkflowInstanceStepId { get; init; }

    /// <summary>Gets the event.</summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>Gets the event data.</summary>
    public JsonElement EventPayload { get; init; }

    /// <summary>Gets the event data (the name the application uses).</summary>
    public JsonElement Payload { get; init; }

    /// <summary>Gets the acting user.</summary>
    public Guid? ActorUserId { get; init; }

    /// <summary>Gets the acting user (the name the application uses).</summary>
    public Guid? ActorId { get; init; }

    /// <summary>Gets the name of the acting user.</summary>
    public string? ActorName { get; init; }

    /// <summary>Gets the hash of the previous link.</summary>
    public string PreviousHash { get; init; } = string.Empty;

    /// <summary>Gets the keyed hash.</summary>
    public string HmacSignature { get; init; } = string.Empty;

    /// <summary>Gets the keyed hash (the name the application uses).</summary>
    public string Hash { get; init; } = string.Empty;

    /// <summary>Gets the event time.</summary>
    public DateTime? CreatedAt { get; init; }
}
