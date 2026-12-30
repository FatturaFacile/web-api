// <copyright file="BulkScopeGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Keeps the files and the changes of a company or branch inside that company or branch.</summary>
/// <param name="provider">The company and branch scope of the caller.</param>
public sealed class BulkScopeGuard(ICompanyBranchProvider provider)
{
    private static readonly string[] CompanyEntities = ["chart_of_accounts", "assets", "journal_entries"];

    /// <summary>Gets the scope of the caller that limits an entity.</summary>
    /// <param name="entity">The entity key.</param>
    /// <returns>The scope.</returns>
    public BulkScope Capture(string entity)
    {
        IReadOnlyList<Guid>? companies = null;
        if (CompanyEntities.Contains(entity, StringComparer.Ordinal))
        {
            companies = provider.ActiveCompanyId is { } active ? [active] : provider.AllowedCompanyIds;
        }

        var branches = string.Equals(entity, "invoices", StringComparison.Ordinal) ? provider.Branches.BranchIds : null;
        return new BulkScope(companies, branches);
    }

    /// <summary>Tells whether the caller sees everything an operation was run over.</summary>
    /// <param name="entity">The entity key.</param>
    /// <param name="stored">The scope of the operation.</param>
    /// <returns>The answer.</returns>
    public bool Covers(string entity, BulkScope? stored)
    {
        var current = Capture(entity);
        return Within(stored?.Companies, current.Companies) && Within(stored?.Branches, current.Branches);
    }

    private static bool Within(IReadOnlyList<Guid>? stored, IReadOnlyList<Guid>? current) =>
        current is null || stored?.All(current.Contains) == true;
}
