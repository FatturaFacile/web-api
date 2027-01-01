// <copyright file="ListCrmStagesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Lists the stages, optionally of one pipeline.</summary>
/// <param name="PipelineId">The pipeline id.</param>
public sealed record ListCrmStagesQuery(Guid? PipelineId) : IQuery<IReadOnlyList<CrmStageDto>>;
