// <copyright file="ApprovalCardFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The filters of the delivery log; an unreadable value is ignored.</summary>
public sealed record ApprovalCardFilter
{
    /// <summary>Gets the platform value.</summary>
    public string? PlatformType { get; init; }

    /// <summary>Gets the card state.</summary>
    public string? CardState { get; init; }

    /// <summary>Gets the recipient.</summary>
    public Guid? RecipientUserId { get; init; }

    /// <summary>Gets the first day sent.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last day sent.</summary>
    public DateOnly? To { get; init; }
}
