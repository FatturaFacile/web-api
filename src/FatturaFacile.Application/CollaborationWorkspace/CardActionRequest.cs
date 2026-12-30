// <copyright file="CardActionRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>A click on an approval card, as a verified callback reports it.</summary>
public sealed record CardActionRequest
{
    /// <summary>Gets the platform.</summary>
    public required string Platform { get; init; }

    /// <summary>Gets the card.</summary>
    public required Guid DeliveryId { get; init; }

    /// <summary>Gets the action: approve or reject.</summary>
    public required string Action { get; init; }

    /// <summary>Gets the comment.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets the person on the platform.</summary>
    public required string ExternalUserId { get; init; }

    /// <summary>Gets the workspace of the callback.</summary>
    public required string WorkspaceId { get; init; }

    /// <summary>Gets the address of the caller.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the agent of the caller.</summary>
    public string? UserAgent { get; init; }
}
