// <copyright file="ListCrmPipelinesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Lists the pipelines, creating the default one first.</summary>
public sealed record ListCrmPipelinesCommand : ICommand<IReadOnlyList<CrmPipelineDto>>, ITransactionalRequest;
