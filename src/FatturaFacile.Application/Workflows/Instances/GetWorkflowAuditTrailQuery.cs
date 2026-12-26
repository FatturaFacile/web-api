// <copyright file="GetWorkflowAuditTrailQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The audit chain of an instance.</summary>
/// <param name="Id">The instance.</param>
public sealed record GetWorkflowAuditTrailQuery(Guid Id) : IQuery<IReadOnlyList<WorkflowAuditEntryDto>>;
