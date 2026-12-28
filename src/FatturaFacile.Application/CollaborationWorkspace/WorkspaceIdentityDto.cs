// <copyright file="WorkspaceIdentityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>A linked personal account.</summary>
public sealed record WorkspaceIdentityDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the platform.</summary>
    public string PlatformType { get; init; } = string.Empty;

    /// <summary>Gets the account on the platform.</summary>
    public string ExternalUserId { get; init; } = string.Empty;

    /// <summary>Gets the address of the account.</summary>
    public string? ExternalEmail { get; init; }

    /// <summary>Gets a value indicating whether the calendar can be reached.</summary>
    public bool HasCalendarAccess { get; init; }

    /// <summary>Gets when the account was verified.</summary>
    public DateTime? VerifiedAt { get; init; }
}
