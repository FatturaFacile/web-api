// <copyright file="DistributeMinutesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Meetings;
using FluentValidation;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Validates <see cref="DistributeMinutesCommand"/>.</summary>
public sealed class DistributeMinutesCommandValidator : AbstractValidator<DistributeMinutesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DistributeMinutesCommandValidator"/> class.</summary>
    public DistributeMinutesCommandValidator()
    {
        _ = RuleFor(x => x.Channel).Must(MeetingDocumentSender.IsChannel).WithMessage("The channel is not valid.").OverridePropertyName("channel");
        _ = RuleFor(x => x.Mode).Must(MeetingDocumentSender.IsMode).WithMessage("The mode is not valid.").OverridePropertyName("mode");
        _ = RuleFor(x => x.MemberIds)
            .Must(ids => ids is { Count: > 0 and <= MeetingDocumentSender.MaximumSelection })
            .WithMessage("Between 1 and 5000 people are required.")
            .When(x => string.Equals(x.Mode, MeetingDocumentSender.SelectedMode, StringComparison.Ordinal))
            .OverridePropertyName("member_ids");
    }
}
