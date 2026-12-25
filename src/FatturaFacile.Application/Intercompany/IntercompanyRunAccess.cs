// <copyright file="IntercompanyRunAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads a consolidation run of the active tenant with its group, and checks that the user can reach every entity of the group.
/// </summary>
/// <param name="runs">The runs.</param>
/// <param name="scope">The group access.</param>
public sealed class IntercompanyRunAccess(IRepository<ConsolidationRun> runs, IntercompanyGroupScope scope)
{
    /// <summary>Reads a readable run.</summary>
    /// <param name="runId">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run and its group.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the run or its group is missing.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">When an entity of the group is out of reach.</exception>
    public async Task<(ConsolidationRun Run, ConsolidationGroup Group)> GetAsync(Guid runId, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(runId, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        return (run, await scope.GetAsync(run.GroupId, cancellationToken).ConfigureAwait(false));
    }
}
