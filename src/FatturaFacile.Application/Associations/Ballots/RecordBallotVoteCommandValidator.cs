// <copyright file="RecordBallotVoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Validates <see cref="RecordBallotVoteCommand"/>.</summary>
public sealed class RecordBallotVoteCommandValidator : AbstractValidator<RecordBallotVoteCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordBallotVoteCommandValidator"/> class.</summary>
    public RecordBallotVoteCommandValidator()
    {
        _ = RuleFor(x => x.ParticipantId).NotEmpty().OverridePropertyName("participant_id");
        _ = RuleFor(x => x.Choice).NotEmpty().MaximumLength(100).OverridePropertyName("choice");
    }
}
