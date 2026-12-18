// <copyright file="ApproveDerogationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Approves an extra-budget derogation as an exception.</summary>
public sealed record ApproveDerogationCommand : ICommand<DerogationDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the derogation.</summary>
    public Guid DerogationId { get; init; }

    /// <summary>Gets the notes of the decision.</summary>
    public Optional<string?> DecisionNotes { get; init; }
}
