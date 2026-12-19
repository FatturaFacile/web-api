// <copyright file="ListPipelineStagesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Lists the stages of the hiring pipeline in order; a company without stages gets the default ones.</summary>
public sealed record ListPipelineStagesQuery : IRequest<IReadOnlyList<PipelineStageDto>>;
