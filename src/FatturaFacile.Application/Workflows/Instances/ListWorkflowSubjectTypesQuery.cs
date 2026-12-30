// <copyright file="ListWorkflowSubjectTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The subject types.</summary>
public sealed record ListWorkflowSubjectTypesQuery : IQuery<IReadOnlyList<WorkflowSubjectTypeDto>>;
