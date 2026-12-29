// <copyright file="SendMeetingNoticeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Validates <see cref="SendMeetingNoticeCommand"/>.</summary>
public sealed class SendMeetingNoticeCommandValidator : AbstractValidator<SendMeetingNoticeCommand>
{
    private const int MaximumMembers = 5000;

    private static readonly string[] Modes = ["all", "unreached", "selected"];

    /// <summary>Initializes a new instance of the <see cref="SendMeetingNoticeCommandValidator"/> class.</summary>
    public SendMeetingNoticeCommandValidator()
    {
        _ = RuleFor(x => x.Channel)
            .Must(channel => channel is not null && CommunicationChannelCodes.All.Contains(channel, StringComparer.Ordinal))
            .WithMessage("The channel is not valid.")
            .OverridePropertyName("channel");
        _ = RuleFor(x => x.Mode)
            .Must(mode => Modes.Contains(mode, StringComparer.Ordinal))
            .WithMessage("The mode is not valid.")
            .OverridePropertyName("mode");
        _ = RuleFor(x => x.MemberIds)
            .Must(ids => ids is { Count: > 0 and <= MaximumMembers })
            .WithMessage("Between 1 and 5000 people are required.")
            .When(x => string.Equals(x.Mode, "selected", StringComparison.Ordinal))
            .OverridePropertyName("member_ids");
    }
}
