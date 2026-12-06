// <copyright file="ICompanyScopeGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Validates the company named by a request against the company-scoped role assignments of the member (Laravel
/// "EnsureCompanyAccess") and computes the company scope.
/// </summary>
public interface ICompanyScopeGuard
{
    /// <summary>
    /// Validates the requested company.
    /// </summary>
    /// <param name="userId">The member.</param>
    /// <param name="tenantId">The active tenant.</param>
    /// <param name="requestedCompanyId">The raw "X-Company-Id" value.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active company and the companies the member is limited to (<see langword="null"/> when not limited).</returns>
    public Task<(Guid? ActiveCompanyId, IReadOnlyList<Guid>? AllowedCompanyIds)> EvaluateAsync(
        Guid userId,
        Guid tenantId,
        string? requestedCompanyId,
        CancellationToken cancellationToken = default);
}
