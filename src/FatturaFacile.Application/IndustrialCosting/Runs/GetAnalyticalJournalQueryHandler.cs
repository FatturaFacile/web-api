// <copyright file="GetAnalyticalJournalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Handles <see cref="GetAnalyticalJournalQuery"/>.</summary>
/// <param name="runs">The runs.</param>
public sealed class GetAnalyticalJournalQueryHandler(IRepository<IndustrialAllocationRun> runs)
    : IRequestHandler<GetAnalyticalJournalQuery, IReadOnlyList<AnalyticalPostingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AnalyticalPostingDto>> Handle(GetAnalyticalJournalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AnalyticalPostingDto>> HandleCoreAsync(GetAnalyticalJournalQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw IndustrialCostingErrors.RunNotFound();
        return RunJson.ReadList<AnalyticalPostingDto>(run.JournalEntriesJson);
    }
}
