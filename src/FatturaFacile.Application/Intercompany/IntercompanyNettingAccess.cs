// <copyright file="IntercompanyNettingAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads a netting run the user may work on.
/// </summary>
/// <param name="runs">The runs.</param>
/// <param name="scope">The group access.</param>
public sealed class IntercompanyNettingAccess(IRepository<IntercompanyNettingRun> runs, IntercompanyGroupScope scope)
{
    /// <summary>Reads a tracked run.</summary>
    /// <param name="id">The identifier of the run.</param>
    /// <param name="expectedVersion">The version the change is based on, when stated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the record is missing.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">When the version is old.</exception>
    public async Task<IntercompanyNettingRun> GetAsync(Guid id, int? expectedVersion, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        _ = await scope.GetAsync(run.GroupId, cancellationToken).ConfigureAwait(false);
        return expectedVersion is { } expected && run.Version != expected ? throw IntercompanyErrors.StaleVersion() : run;
    }
}
