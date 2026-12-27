// <copyright file="MemoryWorkspaceOAuthStateStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollaborationWorkspace;
using Microsoft.Extensions.Caching.Memory;

namespace FatturaFacile.Infrastructure.CollaborationWorkspace;

/// <summary>Keeps the pending consents in memory (Laravel keeps them in its cache): a restart or another instance forgets them.</summary>
/// <param name="cache">The cache.</param>
public sealed class MemoryWorkspaceOAuthStateStore(IMemoryCache cache) : IWorkspaceOAuthStateStore
{
    private const string Prefix = "collaboration:oauth-state:";

    private readonly Lock _gate = new();

    /// <inheritdoc/>
    public void Put(string state, WorkspaceOAuthState binding, TimeSpan lifetime)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(binding);
        _ = cache.Set(Prefix + state, binding, lifetime);
    }

    /// <inheritdoc/>
    public WorkspaceOAuthState? Take(string state)
    {
        ArgumentNullException.ThrowIfNull(state);
        lock (_gate)
        {
            if (!cache.TryGetValue(Prefix + state, out WorkspaceOAuthState? binding))
            {
                return null;
            }

            cache.Remove(Prefix + state);
            return binding;
        }
    }
}
