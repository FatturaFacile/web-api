// <copyright file="DeleteWorkflowMatrixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Deletes a matrix; running approvals keep their approvers.</summary>
/// <param name="Id">The matrix.</param>
public sealed record DeleteWorkflowMatrixCommand(Guid Id) : ICommand<bool>;
