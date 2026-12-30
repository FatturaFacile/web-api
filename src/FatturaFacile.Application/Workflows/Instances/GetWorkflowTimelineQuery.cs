// <copyright file="GetWorkflowTimelineQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The timeline of an instance.</summary>
/// <param name="Id">The instance.</param>
public sealed record GetWorkflowTimelineQuery(Guid Id) : IQuery<IReadOnlyList<WorkflowTimelineEntryDto>>;
