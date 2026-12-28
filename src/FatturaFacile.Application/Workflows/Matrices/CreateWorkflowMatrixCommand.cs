// <copyright file="CreateWorkflowMatrixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Creates a matrix.</summary>
/// <param name="Fields">The matrix.</param>
public sealed record CreateWorkflowMatrixCommand(WorkflowMatrixFields Fields) : ICommand<WorkflowMatrixDto>;
