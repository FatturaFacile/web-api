// <copyright file="ProjectAuditEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>An entry of the audit trail of a project.</summary>
public sealed record ProjectAuditEntryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets who acted.</summary>
    public Guid? ActorUserId { get; init; }

    /// <summary>Gets the event.</summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the state before.</summary>
    public JsonElement? BeforeState { get; init; }

    /// <summary>Gets the state after.</summary>
    public JsonElement? AfterState { get; init; }

    /// <summary>Gets when it happened.</summary>
    public DateTime? CreatedAt { get; init; }
}
