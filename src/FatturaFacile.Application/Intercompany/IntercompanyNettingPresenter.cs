// <copyright file="IntercompanyNettingPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Turns netting runs into their DTOs.
/// </summary>
/// <param name="items">The items.</param>
/// <param name="mapper">The mapper.</param>
public sealed class IntercompanyNettingPresenter(IRepository<IntercompanyNettingItem> items, IMapper mapper)
{
    /// <summary>Presents runs with their items.</summary>
    /// <param name="runs">The runs.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<IntercompanyNettingRunDto>> RunsAsync(IReadOnlyList<IntercompanyNettingRun> runs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(runs);
        return RunsCoreAsync(runs, cancellationToken);
    }

    /// <summary>Presents one run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public async Task<IntercompanyNettingRunDto> RunAsync(IntercompanyNettingRun run, CancellationToken cancellationToken) =>
        (await RunsAsync([run], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<IntercompanyNettingRunDto>> RunsCoreAsync(IReadOnlyList<IntercompanyNettingRun> runs, CancellationToken cancellationToken)
    {
        var ids = runs.Select(r => r.Id).ToArray();
        var rows = ids.Length == 0
            ? []
            : await items.ListAsync(i => ids.Contains(i.NettingRunId), cancellationToken).ConfigureAwait(false);
        var byRun = rows.ToLookup(i => i.NettingRunId);
        return
        [
            .. runs.Select(run => mapper.Map<IntercompanyNettingRunDto>(run) with
            {
                Items = [.. byRun[run.Id].OrderBy(i => i.Side, StringComparer.Ordinal).ThenBy(i => i.Position).Select(mapper.Map<IntercompanyNettingItemDto>)],
            }),
        ];
    }
}
