// <copyright file="CreateDelegationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Delegates the approvals of a user to a substitute for a period.</summary>
public sealed record CreateDelegationCommand : ICommand<LmDelegationDto>, ITransactionalRequest
{
    /// <summary>Gets the user who hands over the approvals; the current user when not sent (another user needs the configuration rights).</summary>
    public Guid? DelegatorUserId { get; init; }

    /// <summary>Gets the substitute.</summary>
    public Guid? DelegateUserId { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? ValidTo { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }
}
