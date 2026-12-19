// <copyright file="AddInterviewNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Adds the note of an interviewer to an application.</summary>
public sealed record AddInterviewNoteCommand : ICommand<InterviewNoteDto>, ITransactionalRequest
{
    /// <summary>Gets the application.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the instant of the interview.</summary>
    public Optional<DateTime?> InterviewedAt { get; init; }

    /// <summary>Gets the rating, from 1 to 5.</summary>
    public Optional<int?> Rating { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }
}
