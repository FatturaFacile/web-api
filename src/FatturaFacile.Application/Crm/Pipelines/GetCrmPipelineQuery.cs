// <copyright file="GetCrmPipelineQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Reads one pipeline with its stages.</summary>
/// <param name="Id">The id.</param>
public sealed record GetCrmPipelineQuery(Guid Id) : IQuery<CrmPipelineDto>;
