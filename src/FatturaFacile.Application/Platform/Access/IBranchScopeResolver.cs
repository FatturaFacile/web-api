// <copyright file="IBranchScopeResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Resolves the branches a request works on (Laravel "ActiveBranchContext" and "ResolveActiveBranch").
/// </summary>
public interface IBranchScopeResolver
{
    /// <summary>
    /// Resolves the branch scope of a member of the active tenant.
    /// </summary>
    /// <param name="userId">The member.</param>
    /// <param name="role">The role of the member.</param>
    /// <param name="requestedBranchId">The raw "X-Active-Branch-Id" value ("all" or empty for the consolidated view).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The branch scope.</returns>
    public Task<BranchScope> ResolveAsync(Guid userId, string role, string? requestedBranchId, CancellationToken cancellationToken = default);
}
