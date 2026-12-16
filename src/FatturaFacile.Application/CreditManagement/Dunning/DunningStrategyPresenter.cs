// <copyright file="DunningStrategyPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Builds the answers of the dunning strategies with their ordered steps.</summary>
/// <param name="steps">The steps.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DunningStrategyPresenter(IRepository<CreditDunningStep> steps, IMapper mapper)
{
    /// <summary>Builds the answers of strategies.</summary>
    /// <param name="items">The strategies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The strategies in the same order.</returns>
    public Task<IReadOnlyList<DunningStrategyDto>> PresentManyAsync(IReadOnlyCollection<CreditDunningStrategy> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return PresentManyCoreAsync(items, cancellationToken);
    }

    /// <summary>Builds the answer of a strategy.</summary>
    /// <param name="strategy">The strategy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The strategy with its steps.</returns>
    public async Task<DunningStrategyDto> PresentAsync(CreditDunningStrategy strategy, CancellationToken cancellationToken) =>
        (await PresentManyAsync([strategy], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<DunningStrategyDto>> PresentManyCoreAsync(IReadOnlyCollection<CreditDunningStrategy> items, CancellationToken cancellationToken)
    {
        if (items.Count == 0)
        {
            return [];
        }

        var ids = items.Select(s => s.Id).ToList();
        var rows = await steps.ListAsync(s => ids.Contains(s.StrategyId), cancellationToken).ConfigureAwait(false);
        var byStrategy = rows.OrderBy(s => s.StepOrder).GroupBy(s => s.StrategyId).ToDictionary(g => g.Key, g => mapper.Map<List<DunningStepDto>>(g.ToList()));
        return [.. items.Select(s => mapper.Map<DunningStrategyDto>(s) with { Steps = byStrategy.GetValueOrDefault(s.Id) ?? [] })];
    }
}
