// <copyright file="GetWorkflowMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>One matrix.</summary>
/// <param name="Id">The matrix.</param>
public sealed record GetWorkflowMatrixQuery(Guid Id) : IQuery<WorkflowMatrixDto>;
