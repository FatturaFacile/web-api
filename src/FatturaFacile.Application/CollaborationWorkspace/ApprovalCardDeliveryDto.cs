// <copyright file="ApprovalCardDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>An approval card sent into a chat.</summary>
public sealed record ApprovalCardDeliveryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the approval.</summary>
    public Guid ApprovalInstanceId { get; init; }

    /// <summary>Gets the step.</summary>
    public Guid? ApprovalStepId { get; init; }

    /// <summary>Gets the recipient.</summary>
    public Guid RecipientUserId { get; init; }

    /// <summary>Gets the name of the recipient.</summary>
    public string? RecipientName { get; init; }

    /// <summary>Gets the platform.</summary>
    public string PlatformType { get; init; } = string.Empty;

    /// <summary>Gets the state.</summary>
    public string CardState { get; init; } = string.Empty;

    /// <summary>Gets the comment of the decision.</summary>
    public string? ActionComment { get; init; }

    /// <summary>Gets when it was decided.</summary>
    public DateTime? ActionedAt { get; init; }

    /// <summary>Gets until when it can be decided.</summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>Gets when it was sent.</summary>
    public DateTime? CreatedAt { get; init; }
}
