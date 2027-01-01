// <copyright file="CrmOpportunityPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Builds deal answers with their account, stage and owner.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="stages">The stages.</param>
/// <param name="people">The people.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CrmOpportunityPresenter(
    IRepository<CrmAccount> accounts,
    IRepository<CrmPipelineStage> stages,
    IWorkflowPeopleDirectory people,
    IMapper mapper)
{
    /// <summary>Presents deals.</summary>
    /// <param name="deals">The deals.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers in the same order.</returns>
    public Task<IReadOnlyList<CrmOpportunityDto>> PresentAsync(IReadOnlyList<CrmOpportunity> deals, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deals);
        return PresentCoreAsync(deals, cancellationToken);
    }

    /// <summary>Presents one deal.</summary>
    /// <param name="deal">The deal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public async Task<CrmOpportunityDto> PresentAsync(CrmOpportunity deal, CancellationToken cancellationToken) =>
        (await PresentAsync([deal], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<CrmOpportunityDto>> PresentCoreAsync(IReadOnlyList<CrmOpportunity> deals, CancellationToken cancellationToken)
    {
        var accountIds = deals.Select(d => d.AccountId).Distinct().ToList();
        var stageIds = deals.Select(d => d.StageId).Distinct().ToList();
        var ownerIds = deals.Where(d => d.OwnerUserId is not null).Select(d => d.OwnerUserId!.Value).Distinct().ToList();
        var accountRows = await accounts.ListAsync(a => accountIds.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var stageRows = await stages.ListAsync(s => stageIds.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        var names = await people.NamesAsync(ownerIds, cancellationToken).ConfigureAwait(false);
        var accountById = accountRows.ToDictionary(a => a.Id);
        var stageById = stageRows.ToDictionary(s => s.Id);
        var result = new List<CrmOpportunityDto>();
        foreach (var deal in deals)
        {
            var dto = mapper.Map<CrmOpportunityDto>(deal);
            dto.WeightedAmount = CrmText.Weighted(deal.Amount, deal.Probability);
            dto.Tags = CrmText.ReadTags(deal.Tags);
            dto.Account = accountById.TryGetValue(deal.AccountId, out var account)
                ? new CrmAccountRef { Id = account.Id, Name = account.Name, Tier = account.Tier }
                : null;
            dto.Stage = stageById.TryGetValue(deal.StageId, out var stage)
                ? new CrmStageRef
                {
                    Id = stage.Id,
                    Code = stage.Code,
                    Name = CrmText.Label(stage.Translations, stage.Name),
                    IsWon = stage.IsWon,
                    IsLost = stage.IsLost,
                    DefaultProbability = stage.DefaultProbability,
                }
                : null;
            dto.Owner = deal.OwnerUserId is { } owner && names.TryGetValue(owner, out var name)
                ? new CrmNamedRef { Id = owner, Name = name }
                : null;
            result.Add(dto);
        }

        return result;
    }
}
