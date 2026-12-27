// <copyright file="IWorkspaceOAuthStateStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Keeps the states of the pending consents; each is valid once.</summary>
public interface IWorkspaceOAuthStateStore
{
    /// <summary>Remembers a state.</summary>
    /// <param name="state">The unguessable value.</param>
    /// <param name="binding">What it is bound to.</param>
    /// <param name="lifetime">How long it stays valid.</param>
    public void Put(string state, WorkspaceOAuthState binding, TimeSpan lifetime);

    /// <summary>Takes a state away.</summary>
    /// <param name="state">The value.</param>
    /// <returns>What it was bound to, or null when unknown, expired or already used.</returns>
    public WorkspaceOAuthState? Take(string state);
}
