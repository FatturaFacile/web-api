// <copyright file="ITenantProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Abstractions;

/// <summary>
/// The active tenant of the current scope (Laravel "TenantContext"). It drives the tenant query filter and the tenant
/// stamping of new records.
/// </summary>
public interface ITenantProvider
{
    /// <summary>
    /// Gets the active tenant, or <see langword="null"/> when no tenant is active.
    /// </summary>
    public Guid? TenantId { get; }

    /// <summary>
    /// Gets a value indicating whether a tenant is active.
    /// </summary>
    public bool HasTenant { get; }

    /// <summary>
    /// Gets a value indicating whether the scope runs as global (system) code: global records may be written and
    /// no tenant is stamped on new records. It never changes what can be read.
    /// </summary>
    public bool IsGlobalScope { get; }

    /// <summary>
    /// Sets or clears the active tenant.
    /// </summary>
    /// <param name="tenantId">The tenant, or <see langword="null"/> to clear it.</param>
    public void SetTenant(Guid? tenantId);

    /// <summary>
    /// Runs the following code as global (system) code until the returned scope is disposed (Laravel
    /// "TenantContext::runAsGlobal"). This concerns writes only: the tenant query filter stays on. To read across
    /// tenants use <see cref="Domain.Repositories.ICrossTenantReader{TEntity}"/>.
    /// </summary>
    /// <returns>The scope; dispose it to restore the previous state.</returns>
    public IDisposable BeginGlobalScope();
}
