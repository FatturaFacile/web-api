// <copyright file="CreateWorkflowDelegationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Delegations;

/// <summary>Delegates the approvals of the caller.</summary>
public sealed record CreateWorkflowDelegationCommand : ICommand<WorkflowDelegationDto>
{
    /// <summary>Gets the delegate.</summary>
    public Optional<Guid?> DelegateUserId { get; init; }

    /// <summary>Gets the scope.</summary>
    public Optional<string?> Scope { get; init; }

    /// <summary>Gets the start.</summary>
    public Optional<DateTime?> StartsAt { get; init; }

    /// <summary>Gets the end.</summary>
    public Optional<DateTime?> EndsAt { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the subject types.</summary>
    public Optional<IReadOnlyList<string>?> DocumentTypes { get; init; }

    /// <summary>Gets the amount cap.</summary>
    public Optional<decimal?> AmountCap { get; init; }
}
