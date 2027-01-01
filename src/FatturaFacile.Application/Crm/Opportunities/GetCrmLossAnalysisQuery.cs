// <copyright file="GetCrmLossAnalysisQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Analyses the lost deals.</summary>
/// <param name="PipelineId">The pipeline id.</param>
/// <param name="From">The from.</param>
/// <param name="To">The to.</param>
public sealed record GetCrmLossAnalysisQuery(Guid? PipelineId, DateOnly? From, DateOnly? To) : IQuery<CrmLossAnalysisDto>;
