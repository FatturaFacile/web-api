// <copyright file="RagAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// What the caller of a RAG search may read, as the filter of the query (Laravel "RagAccess"): everything of the company, or the
/// chunks without a required permission plus those whose permission the caller holds, exactly or through a "module.*" grant.
/// </summary>
/// <param name="Unrestricted">Whether the caller reads everything of the company.</param>
/// <param name="Permissions">The exact permissions of the caller, for example "invoices.view".</param>
/// <param name="Prefixes">The prefixes of the wildcard grants, for example "invoices." for "invoices.*".</param>
public sealed record RagAccess(bool Unrestricted, IReadOnlyList<string> Permissions, IReadOnlyList<string> Prefixes)
{
    private const string Wildcard = "*";
    private const string ModuleWildcard = ".*";

    /// <summary>Gets the access that reads everything of the company.</summary>
    /// <returns>The access.</returns>
    public static RagAccess Everything() => new(Unrestricted: true, [], []);

    /// <summary>Builds the access of a caller from the permissions granted.</summary>
    /// <param name="permissions">The permissions: exact keys, "module.*" or "*".</param>
    /// <returns>The access.</returns>
    public static RagAccess Granted(IEnumerable<string> permissions)
    {
        ArgumentNullException.ThrowIfNull(permissions);
        var exact = new List<string>();
        var prefixes = new List<string>();
        foreach (var permission in permissions)
        {
            if (string.Equals(permission, Wildcard, StringComparison.Ordinal))
            {
                return Everything();
            }

            if (permission.EndsWith(ModuleWildcard, StringComparison.Ordinal))
            {
                prefixes.Add(permission[..^1]);
            }
            else
            {
                exact.Add(permission);
            }
        }

        return new RagAccess(Unrestricted: false, [.. exact.Distinct(StringComparer.Ordinal)], [.. prefixes.Distinct(StringComparer.Ordinal)]);
    }
}
