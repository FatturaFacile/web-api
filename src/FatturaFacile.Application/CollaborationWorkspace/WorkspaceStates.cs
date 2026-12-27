// <copyright file="WorkspaceStates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Issues and redeems the anti CSRF states of the consents.</summary>
/// <param name="store">The pending states.</param>
/// <param name="caller">The member and company of the request.</param>
/// <param name="options">The settings.</param>
public sealed class WorkspaceStates(IWorkspaceOAuthStateStore store, WorkspaceCaller caller, IOptions<CollaborationWorkspaceOptions> options)
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    /// <summary>Gets the member and company the states are bound to.</summary>
    public WorkspaceCaller Caller => caller;

    /// <summary>Issues a state bound to the member, the company, the platform and the purpose.</summary>
    /// <param name="platform">The platform.</param>
    /// <param name="purpose">The purpose.</param>
    /// <returns>The state and the nonce.</returns>
    public (string State, string Nonce) Issue(string platform, string purpose)
    {
        var state = RandomNumberGenerator.GetString(Alphabet, 48);
        var nonce = RandomNumberGenerator.GetString(Alphabet, 32);
        store.Put(
            state,
            new WorkspaceOAuthState(caller.GetTenantId(), caller.GetUserId(), platform, purpose, nonce),
            TimeSpan.FromMinutes(Math.Max(1, options.Value.StateTtlMinutes)));
        return (state, nonce);
    }

    /// <summary>Redeems a state; it is valid once.</summary>
    /// <param name="state">The state.</param>
    /// <param name="platform">The platform.</param>
    /// <param name="purpose">The purpose.</param>
    /// <returns>The nonce bound to it.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">Anything does not match.</exception>
    public string Redeem(string state, string platform, string purpose)
    {
        var binding = store.Take(state);
        var owned = binding is not null && binding.TenantId == caller.GetTenantId() && binding.UserId == caller.GetUserId();
        var matching = owned
            && string.Equals(binding!.Platform, platform, StringComparison.Ordinal)
            && string.Equals(binding.Purpose, purpose, StringComparison.Ordinal);
        return matching ? binding!.Nonce : throw CollaborationWorkspaceErrors.InvalidState();
    }
}
