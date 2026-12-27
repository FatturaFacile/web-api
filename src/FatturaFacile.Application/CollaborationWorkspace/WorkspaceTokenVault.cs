// <copyright file="WorkspaceTokenVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Turns a token set into its stored, protected form and back.</summary>
/// <param name="secrets">The secret protector.</param>
public sealed class WorkspaceTokenVault(ISecretProtector secrets)
{
    /// <summary>Protects a token set.</summary>
    /// <param name="tokens">The tokens.</param>
    /// <returns>The protected value, or null when there is nothing to keep.</returns>
    public string? Seal(IReadOnlyDictionary<string, string> tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        return tokens.Count == 0 ? null : secrets.Protect(JsonSerializer.Serialize(tokens));
    }

    /// <summary>Recovers a token set.</summary>
    /// <param name="value">The protected value.</param>
    /// <returns>The tokens; empty when nothing is stored.</returns>
    public IReadOnlyDictionary<string, string> Open(string? value) =>
        (string.IsNullOrEmpty(value) ? null : JsonSerializer.Deserialize<Dictionary<string, string>>(secrets.Unprotect(value))) ?? Empty();

    /// <summary>Lays new tokens over the stored ones, keeping those the provider did not send again.</summary>
    /// <param name="stored">The protected value.</param>
    /// <param name="fresh">The new tokens.</param>
    /// <returns>The protected merged set.</returns>
    public string? Merge(string? stored, IReadOnlyDictionary<string, string> fresh)
    {
        ArgumentNullException.ThrowIfNull(fresh);
        var merged = new Dictionary<string, string>(Open(stored), StringComparer.Ordinal);
        foreach (var (key, value) in fresh.Where(p => p.Value.Length > 0))
        {
            merged[key] = value;
        }

        return Seal(merged);
    }

    private static Dictionary<string, string> Empty() => [with(StringComparer.Ordinal)];
}
