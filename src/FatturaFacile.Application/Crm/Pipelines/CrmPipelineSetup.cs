// <copyright file="CrmPipelineSetup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Creates the default pipeline and installs the standard sales catalog. Changes are saved by the caller unless said otherwise.</summary>
/// <param name="pipelines">The pipelines.</param>
/// <param name="stages">The stages.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="lossReasons">The loss reasons.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CrmPipelineSetup(
    IRepository<CrmPipeline> pipelines,
    IRepository<CrmPipelineStage> stages,
    IRepository<CrmOpportunity> opportunities,
    IRepository<CrmLossReason> lossReasons,
    IUnitOfWork unitOfWork)
{
    /// <summary>Returns the default pipeline, creating it and adopting the stages and deals without one; saves.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The default pipeline.</returns>
    public async Task<CrmPipeline> EnsureDefaultAsync(CancellationToken cancellationToken)
    {
        var all = await pipelines.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var pipeline = all.FirstOrDefault(p => p.IsDefault);
        if (pipeline is null)
        {
            pipeline = all.OrderBy(p => p.Sequence).FirstOrDefault();
            if (pipeline is null)
            {
                pipeline = FromCatalog(CrmSalesCatalog.Pipelines[0]);
                pipeline.IsDefault = true;
                await pipelines.AddAsync(pipeline, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                pipeline.IsDefault = true;
                pipeline.IsActive = true;
                pipelines.Update(pipeline);
            }
        }

        foreach (var stage in await stages.ListAsync(s => s.PipelineId == null, cancellationToken).ConfigureAwait(false))
        {
            stage.PipelineId = pipeline.Id;
            stages.Update(stage);
        }

        foreach (var deal in await opportunities.ListAsync(o => o.PipelineId == null, cancellationToken).ConfigureAwait(false))
        {
            deal.PipelineId = pipeline.Id;
            opportunities.Update(deal);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return pipeline;
    }

    /// <summary>Installs the standard pipelines, stages and loss reasons the tenant lacks; saves.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was created.</returns>
    public async Task<CrmCatalogCounts> InstallCatalogAsync(CancellationToken cancellationToken)
    {
        var counts = new CrmCatalogCounts();
        var fallback = await EnsureDefaultAsync(cancellationToken).ConfigureAwait(false);
        foreach (var definition in CrmSalesCatalog.Pipelines)
        {
            var isDefault = definition.StagePrefix.Length == 0;
            var pipeline = fallback;
            if (!isDefault)
            {
                var found = await pipelines.ListAsync(p => p.Code == definition.Code, cancellationToken).ConfigureAwait(false);
                if (found.Count == 0)
                {
                    pipeline = FromCatalog(definition);
                    await pipelines.AddAsync(pipeline, cancellationToken).ConfigureAwait(false);
                    counts.Pipelines++;
                }
                else
                {
                    pipeline = found[0];
                }
            }

            pipeline.Translations ??= definition.Translations;
            pipelines.Update(pipeline);

            counts.Stages += await InstallStagesAsync(pipeline.Id, definition.StagePrefix, cancellationToken).ConfigureAwait(false);
        }

        var existing = await lossReasons.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        foreach (var reason in CrmSalesCatalog.LossReasons)
        {
            var current = existing.FirstOrDefault(r => string.Equals(r.Code, reason.Code, StringComparison.Ordinal));
            if (current is null)
            {
                await lossReasons.AddAsync(
                    new CrmLossReason
                    {
                        Code = reason.Code,
                        Name = reason.Name,
                        Sequence = reason.Sequence,
                        RequiresCompetitor = reason.RequiresCompetitor,
                        Translations = reason.Translations,
                    },
                    cancellationToken).ConfigureAwait(false);
                counts.LossReasons++;
            }
            else if (current.Translations is null)
            {
                current.Translations = reason.Translations;
                lossReasons.Update(current);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return counts;
    }

    /// <summary>Installs the standard stages of a pipeline the tenant lacks.</summary>
    /// <param name="pipelineId">The pipeline.</param>
    /// <param name="prefix">The prefix of the stage codes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of stages created.</returns>
    public async Task<int> InstallStagesAsync(Guid pipelineId, string prefix, CancellationToken cancellationToken)
    {
        var existing = await stages.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var created = 0;
        foreach (var definition in CrmSalesCatalog.Stages)
        {
            var code = prefix + definition.Code;
            var current = existing.FirstOrDefault(s => string.Equals(s.Code, code, StringComparison.Ordinal));
            if (current is null)
            {
                await stages.AddAsync(
                    new CrmPipelineStage
                    {
                        PipelineId = pipelineId,
                        Code = code,
                        Name = definition.Name,
                        Translations = definition.Translations,
                        Sequence = definition.Sequence,
                        DefaultProbability = definition.Probability,
                        ForecastCategory = definition.ForecastCategory,
                        IsWon = definition.IsWon,
                        IsLost = definition.IsLost,
                        StaleDays = definition.StaleDays,
                    },
                    cancellationToken).ConfigureAwait(false);
                created++;
            }
            else if (current.Translations is null || current.PipelineId is null)
            {
                current.Translations ??= definition.Translations;
                current.PipelineId ??= pipelineId;
                stages.Update(current);
            }
        }

        return created;
    }

    private static CrmPipeline FromCatalog(CrmCatalogPipeline definition) => new()
    {
        Code = definition.Code,
        Name = definition.Name,
        BusinessLine = "core",
        Market = definition.Market,
        Translations = definition.Translations,
        Sequence = definition.Sequence,
    };
}
