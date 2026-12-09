// <copyright file="DesktopTenantProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Common;

namespace FatturaFacile.Infrastructure.Accounting;

/// <summary>
/// The tenant provider of the module ledger on the desktop: the active tenant is the one of the desktop session
/// (<see cref="ICurrentTenantService"/>), read live, so a tenant switch of the user is seen by the next query and the next posting.
/// </summary>
/// <param name="currentTenant">The desktop session tenant.</param>
public sealed class DesktopTenantProvider(ICurrentTenantService currentTenant) : ITenantProvider
{
    private int _globalDepth;

    /// <inheritdoc/>
    public Guid? TenantId => currentTenant.TenantId;

    /// <inheritdoc/>
    public bool HasTenant => currentTenant.TenantId != Guid.Empty;

    /// <inheritdoc/>
    public bool IsGlobalScope => _globalDepth > 0;

    /// <inheritdoc/>
    /// <exception cref="NotSupportedException">The desktop switches tenants through <see cref="ICurrentTenantService"/>.</exception>
    public void SetTenant(Guid? tenantId) =>
        throw new NotSupportedException("The desktop switches the active tenant through ICurrentTenantService.SetCurrentTenant.");

    /// <inheritdoc/>
    public IDisposable BeginGlobalScope()
    {
        _globalDepth++;
        return new GlobalScope(this);
    }

    private void EndGlobalScope() => _globalDepth = Math.Max(0, _globalDepth - 1);

    private sealed class GlobalScope(DesktopTenantProvider owner) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                owner.EndGlobalScope();
            }
        }
    }
}
