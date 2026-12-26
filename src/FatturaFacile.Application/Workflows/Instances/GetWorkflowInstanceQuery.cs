// <copyright file="GetWorkflowInstanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>One instance.</summary>
/// <param name="Id">The instance.</param>
public sealed record GetWorkflowInstanceQuery(Guid Id) : IQuery<WorkflowInstanceDto>;
