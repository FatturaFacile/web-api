// <copyright file="MoveCandidateApplicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Moves a candidate application to a stage of the pipeline, or to another position of its column.</summary>
public sealed record MoveCandidateApplicationCommand : ICommand<CandidateApplicationDto>, ITransactionalRequest
{
    /// <summary>Gets the application.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the stage to move to.</summary>
    public Optional<string?> Stage { get; init; }

    /// <summary>Gets the position in the column, starting at 0.</summary>
    public Optional<int?> BoardPosition { get; init; }

    /// <summary>Gets the reason code, which rejecting needs.</summary>
    public Optional<string?> RejectionReasonCode { get; init; }

    /// <summary>Gets the note of the rejection.</summary>
    public Optional<string?> RejectionNote { get; init; }

    /// <summary>Gets whether to send the e-mail of the stage; candidate e-mails are not ported, so it is accepted and ignored.</summary>
    public Optional<bool?> SendEmail { get; init; }

    /// <summary>Gets the note recorded in the history.</summary>
    public Optional<string?> Note { get; init; }
}
