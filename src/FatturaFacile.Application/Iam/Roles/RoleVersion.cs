// <copyright file="RoleVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The entity tag of a role, derived from the time of its last change.</summary>
public static class RoleVersion
{
    /// <summary>
    /// Builds the tag; databases keep microseconds, so finer ticks are dropped.
    /// </summary>
    /// <param name="updatedAt">The time of the last change.</param>
    /// <returns>The tag.</returns>
    public static string Of(DateTime? updatedAt) =>
        ((updatedAt?.Ticks ?? 0) / TimeSpan.TicksPerMicrosecond).ToString(CultureInfo.InvariantCulture);
}
