// <copyright file="GetWorkflowPendingCountQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Counts the open approvals of the caller.</summary>
public sealed record GetWorkflowPendingCountQuery : IQuery<WorkflowPendingCountDto>;
