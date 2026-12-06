// <copyright file="CreateDelegationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Delegations;

/// <summary>
/// Lends the permissions of a user to another member for a period.
/// </summary>
public sealed record CreateDelegationCommand : ICommand<DelegationDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the member that receives the permissions.
    /// </summary>
    public Guid? DelegateId { get; init; }

    /// <summary>
    /// Gets the user whose permissions are lent; the current user when omitted. Only owners and administrators can
    /// delegate on behalf of somebody else.
    /// </summary>
    public Guid? DelegatorId { get; init; }

    /// <summary>
    /// Gets the start of the period (UTC).
    /// </summary>
    public DateTime? StartsAt { get; init; }

    /// <summary>
    /// Gets the end of the period (UTC).
    /// </summary>
    public DateTime? EndsAt { get; init; }

    /// <summary>
    /// Gets the modules the delegation is limited to; absent or empty means every module.
    /// </summary>
    public IReadOnlyList<string>? Modules { get; init; }

    /// <summary>
    /// Gets the reason.
    /// </summary>
    public string? Reason { get; init; }
}
