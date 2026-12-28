// <copyright file="ConfirmWorkflowRemoteApprovalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Remote;

/// <summary>Takes the decision of a link after the approver confirmed it.</summary>
public sealed record ConfirmWorkflowRemoteApprovalCommand : ICommand<WorkflowRemoteDecisionDto>
{
    /// <summary>Gets the secret.</summary>
    public string? Token { get; init; }

    /// <summary>Gets a value indicating whether the secret came in the body (the legacy signed link entry point).</summary>
    public bool TokenInBody { get; init; }

    /// <summary>Gets the action.</summary>
    public Optional<string?> Action { get; init; }

    /// <summary>Gets the confirmation.</summary>
    public Optional<bool?> Confirm { get; init; }

    /// <summary>Gets the comment.</summary>
    public Optional<string?> Comment { get; init; }

    /// <summary>Gets the password, for large amounts.</summary>
    public Optional<string?> Password { get; init; }

    /// <summary>Gets the verification code, for large amounts.</summary>
    public Optional<string?> Otp { get; init; }

    /// <summary>Gets the client address.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the client agent.</summary>
    public string? UserAgent { get; init; }
}
