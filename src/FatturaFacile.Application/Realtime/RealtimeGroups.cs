// <copyright file="RealtimeGroups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Realtime;

/// <summary>
/// The names of the realtime groups. Every connection joins exactly one tenant group and one user group.
/// </summary>
public static class RealtimeGroups
{
    /// <summary>
    /// Gets the group of all the connections of a tenant.
    /// </summary>
    /// <param name="tenantId">The tenant identifier.</param>
    /// <returns>The group name.</returns>
    public static string Tenant(Guid tenantId) => $"tenant:{tenantId:D}";

    /// <summary>
    /// Gets the group of all the connections of a user.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <returns>The group name.</returns>
    public static string User(Guid userId) => $"user:{userId:D}";
}
