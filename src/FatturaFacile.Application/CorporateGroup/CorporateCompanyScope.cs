// <copyright file="CorporateCompanyScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>
/// Runs work on the books of one company (or of every company) whatever company the request has active, and puts the scope
/// back afterwards. The caller has already checked the permissions on the companies it reads or books.
/// </summary>
/// <param name="scope">The company scope.</param>
public sealed class CorporateCompanyScope(ICompanyBranchProvider scope)
{
    /// <summary>Runs work in the scope of a company.</summary>
    /// <typeparam name="T">The result type.</typeparam>
    /// <param name="companyId">The company, or <see langword="null"/> for every company.</param>
    /// <param name="work">The work.</param>
    /// <returns>The result.</returns>
    public Task<T> RunAsync<T>(Guid? companyId, Func<Task<T>> work)
    {
        ArgumentNullException.ThrowIfNull(work);
        return RunCoreAsync(companyId, work);
    }

    private async Task<T> RunCoreAsync<T>(Guid? companyId, Func<Task<T>> work)
    {
        var active = scope.ActiveCompanyId;
        var allowed = scope.AllowedCompanyIds;
        scope.SetCompanyScope(companyId, allowedCompanyIds: null);
        try
        {
            return await work().ConfigureAwait(false);
        }
        finally
        {
            scope.SetCompanyScope(active, allowed);
        }
    }
}
