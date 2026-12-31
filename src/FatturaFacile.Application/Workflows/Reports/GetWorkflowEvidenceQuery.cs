// <copyright file="GetWorkflowEvidenceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>The approval evidence of an instance as a PDF.</summary>
/// <param name="Id">The instance.</param>
public sealed record GetWorkflowEvidenceQuery(Guid Id) : IQuery<WorkflowFileDto>;
