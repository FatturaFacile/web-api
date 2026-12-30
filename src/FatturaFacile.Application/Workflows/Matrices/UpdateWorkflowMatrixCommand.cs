// <copyright file="UpdateWorkflowMatrixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Replaces a matrix.</summary>
/// <param name="Id">The matrix.</param>
/// <param name="Fields">The new content.</param>
public sealed record UpdateWorkflowMatrixCommand(Guid Id, WorkflowMatrixFields Fields) : ICommand<WorkflowMatrixDto>;
