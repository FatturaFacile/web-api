// <copyright file="MoveJobApplicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Moves an application to another stage that does not end it.</summary>
public sealed record MoveJobApplicationCommand : ICommand<JobApplicationDto>, ITransactionalRequest
{
    /// <summary>Gets the application.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the stage to move to.</summary>
    public Optional<Guid?> PipelineStageId { get; init; }
}
