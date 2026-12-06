// <copyright file="TenantProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Infrastructure.Tenancy;

/// <summary>
/// Scoped, mutable <see cref="ITenantProvider"/>: one instance per HTTP request (or per WPF unit of work).
/// </summary>
public sealed class TenantProvider : ITenantProvider
{
    private int _globalDepth;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public bool HasTenant => TenantId is not null;

    /// <inheritdoc/>
    public bool IsGlobalScope => _globalDepth > 0;

    /// <inheritdoc/>
    public void SetTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public IDisposable BeginGlobalScope()
    {
        _globalDepth++;
        return new GlobalScope(this);
    }

    private void EndGlobalScope() => _globalDepth = Math.Max(0, _globalDepth - 1);

    private sealed class GlobalScope(TenantProvider owner) : IDisposable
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
