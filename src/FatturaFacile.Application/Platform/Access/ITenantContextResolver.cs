// <copyright file="ITenantContextResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Validates the tenant, company and branch context of a request and activates it on the tenant and company/branch
/// providers (Laravel "IdentifyTenant", "EnsureCompanyAccess" and "ResolveActiveBranch").
/// </summary>
public interface ITenantContextResolver
{
    /// <summary>
    /// Resolves and activates the context.
    /// </summary>
    /// <param name="request">The raw context of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated context.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.DomainException">The context is missing, invalid or not allowed.</exception>
    public Task<TenantContext> ResolveAsync(TenantContextRequest request, CancellationToken cancellationToken = default);
}
