// <copyright file="GrantMeetingProxyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Validates <see cref="GrantMeetingProxyCommand"/>.</summary>
public sealed class GrantMeetingProxyCommandValidator : AbstractValidator<GrantMeetingProxyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GrantMeetingProxyCommandValidator"/> class.</summary>
    public GrantMeetingProxyCommandValidator()
    {
        _ = RuleFor(x => x.GrantorParticipantId).NotNull().OverridePropertyName("grantor_participant_id");
        _ = RuleFor(x => x.HolderParticipantId).NotNull().OverridePropertyName("holder_participant_id");
        _ = RuleFor(x => x.HolderParticipantId)
            .Must((command, holder) => holder != command.GrantorParticipantId)
            .WithMessage("The proxy goes to another participant.")
            .When(x => x.GrantorParticipantId is not null)
            .OverridePropertyName("holder_participant_id");
    }
}
