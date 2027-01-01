// <copyright file="CrmPipelinePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Builds the pipeline, stage and loss reason answers with the labels of the request locale.</summary>
public static class CrmPipelinePresenter
{
    /// <summary>Presents a stage.</summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="stage">The stage.</param>
    /// <returns>The answer.</returns>
    public static CrmStageDto Stage(IMapper mapper, CrmPipelineStage stage)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(stage);
        var dto = mapper.Map<CrmStageDto>(stage);
        dto.Name = CrmText.Label(stage.Translations, stage.Name);
        dto.Translations = CrmText.Map(stage.Translations);
        return dto;
    }

    /// <summary>Presents a pipeline.</summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="pipeline">The pipeline.</param>
    /// <param name="stages">The stages, or null to omit them.</param>
    /// <param name="opportunities">The number of opportunities.</param>
    /// <returns>The answer.</returns>
    public static CrmPipelineDto Pipeline(IMapper mapper, CrmPipeline pipeline, IEnumerable<CrmPipelineStage>? stages, int opportunities)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(pipeline);
        var dto = mapper.Map<CrmPipelineDto>(pipeline);
        dto.Name = CrmText.Label(pipeline.Translations, pipeline.Name);
        dto.Translations = CrmText.Map(pipeline.Translations);
        dto.OpportunitiesCount = opportunities;
        dto.Stages = stages?.OrderBy(s => s.Sequence).ThenBy(s => s.Code, StringComparer.Ordinal).Select(s => Stage(mapper, s)).ToList();
        return dto;
    }

    /// <summary>Presents a loss reason.</summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="reason">The reason.</param>
    /// <returns>The answer.</returns>
    public static CrmLossReasonDto LossReason(IMapper mapper, CrmLossReason reason)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(reason);
        var dto = mapper.Map<CrmLossReasonDto>(reason);
        dto.Name = CrmText.Label(reason.Translations, reason.Name);
        dto.Translations = CrmText.Map(reason.Translations);
        return dto;
    }
}
