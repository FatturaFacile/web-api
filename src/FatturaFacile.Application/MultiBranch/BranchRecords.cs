// <copyright file="BranchRecords.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Reads the branches the user may work on.</summary>
/// <param name="branches">The branches.</param>
/// <param name="scope">The company and branch scope.</param>
public sealed class BranchRecords(IRepository<Branch> branches, ICompanyBranchProvider scope)
{
    /// <summary>Gets a branch the user may work on.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The branch.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The branch does not exist or is out of scope.</exception>
    public async Task<Branch> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var branch = await branches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return branch is not null && scope.Branches.CanAccess(id) ? branch : throw MultiBranchErrors.BranchNotFound();
    }
}
