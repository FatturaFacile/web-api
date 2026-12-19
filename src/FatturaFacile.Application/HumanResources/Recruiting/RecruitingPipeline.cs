// <copyright file="RecruitingPipeline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The hiring pipeline of the company: its stages (created on first use) and the date an ended application is erased by.</summary>
/// <param name="stages">The stages.</param>
/// <param name="settings">The retention settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class RecruitingPipeline(IRepository<PipelineStage> stages, IRepository<RecruitingSetting> settings, IUnitOfWork unitOfWork, TimeProvider clock)
{
    private const int StageStep = 10;

    private static readonly (string Name, string? Outcome)[] DefaultStages =
    [
        ("Ricevuta", null),
        ("Colloquio", null),
        ("Offerta", null),
        ("Assunta", PipelineOutcomes.Hired),
        ("Respinta", PipelineOutcomes.Rejected),
    ];

    /// <summary>Lists the stages in order; a company without stages gets the default ones.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stages.</returns>
    public Task<IReadOnlyList<PipelineStage>> StagesAsync(CancellationToken cancellationToken) => StagesCoreAsync(cancellationToken);

    /// <summary>Gets the day an application that ends today is erased by.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The day.</returns>
    public Task<DateOnly> RetentionDateAsync(CancellationToken cancellationToken) => RetentionDateCoreAsync(cancellationToken);

    private async Task<IReadOnlyList<PipelineStage>> StagesCoreAsync(CancellationToken cancellationToken)
    {
        var existing = await stages.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        if (existing.Count == 0)
        {
            var created = new List<PipelineStage>();
            for (var index = 0; index < DefaultStages.Length; index++)
            {
                var stage = new PipelineStage { Name = DefaultStages[index].Name, Outcome = DefaultStages[index].Outcome, SortOrder = (index + 1) * StageStep };
                await stages.AddAsync(stage, cancellationToken).ConfigureAwait(false);
                created.Add(stage);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return created;
        }

        return [.. existing.OrderBy(x => x.SortOrder).ThenBy(x => x.Id)];
    }

    private async Task<DateOnly> RetentionDateCoreAsync(CancellationToken cancellationToken)
    {
        var days = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.RetentionDays ?? RecruitingSetting.DefaultRetentionDays;
        return DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime).AddDays(days);
    }
}
