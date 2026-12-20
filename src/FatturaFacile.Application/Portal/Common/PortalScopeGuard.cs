// <copyright file="PortalScopeGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Enforces record-level scope restrictions on <see cref="PortalAccessToken"/> links.
/// </summary>
public static class PortalScopeGuard
{
    /// <summary>
    /// Returns the scoped record identifier if the token is scoped to <paramref name="allowedScopeNames"/>,
    /// <see langword="null"/> if the token is unscoped, or throws 403 if scoped to another record type.
    /// </summary>
    /// <param name="token">The resolved portal access token.</param>
    /// <param name="allowedScopeNames">Accepted scope type names.</param>
    /// <returns>The scoped record identifier, or <see langword="null"/>.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The token is scoped to a different record type.</exception>
    public static Guid? GetScopedRecordId(PortalAccessToken token, params string[] allowedScopeNames)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(allowedScopeNames);

        return token switch
        {
            { ScopeType: null } => null,
            { ScopeType: var scopeType, ScopeId: { } scopeId } when Matches(scopeType, allowedScopeNames) => scopeId,
            _ => throw PortalErrors.Forbidden(),
        };
    }

    /// <summary>
    /// Checks whether a token's scope covers the specified target record.
    /// </summary>
    /// <param name="token">The resolved portal access token.</param>
    /// <param name="targetId">The target record identifier.</param>
    /// <param name="allowedScopeNames">Accepted scope type names for the target record.</param>
    /// <returns><see langword="true"/> when unscoped or matching the target record.</returns>
    public static bool Covers(PortalAccessToken token, Guid targetId, params string[] allowedScopeNames)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(allowedScopeNames);

        return token.ScopeType is null
            || (token.ScopeId == targetId && Matches(token.ScopeType, allowedScopeNames));
    }

    private static bool Matches(string scopeType, string[] allowedScopeNames)
    {
        foreach (var candidate in allowedScopeNames)
        {
            if (string.Equals(scopeType, candidate, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
