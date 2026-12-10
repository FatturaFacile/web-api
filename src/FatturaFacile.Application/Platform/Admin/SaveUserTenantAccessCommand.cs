// <copyright file="SaveUserTenantAccessCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Grants a user access to a company or changes it: the role and the per-module levels. Only the fields sent change.
/// </summary>
/// <param name="UserId">The user.</param>
/// <param name="TenantId">The company.</param>
public sealed record SaveUserTenantAccessCommand(Guid UserId, Guid TenantId) : ICommand<IReadOnlyList<UserTenantAccessDto>>, ITransactionalRequest
{
    /// <summary>
    /// Gets the role key; "member" for a new membership when absent.
    /// </summary>
    public Optional<string?> Role { get; init; }

    /// <summary>
    /// Gets the custom role; custom roles are not available yet, so only <see langword="null"/> (detach) is accepted.
    /// </summary>
    public Optional<Guid?> CustomRoleId { get; init; }

    /// <summary>
    /// Gets the level ("default", "blocked", "read" or "write") per module.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Modules { get; init; }
}
