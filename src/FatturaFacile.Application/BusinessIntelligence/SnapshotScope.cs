// <copyright file="SnapshotScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The companies the figures of the current scope cover.</summary>
public static class SnapshotScope
{
    /// <summary>The companies, or none when every company is covered.</summary>
    /// <param name="companies">The company scope.</param>
    /// <returns>The companies.</returns>
    public static IReadOnlyList<Guid>? Of(ICompanyBranchProvider companies)
    {
        ArgumentNullException.ThrowIfNull(companies);
        return companies.ActiveCompanyId is { } active ? [active] : companies.AllowedCompanyIds;
    }
}
