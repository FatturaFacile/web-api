// <copyright file="GenerateStatutoryDocumentsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;
using FluentValidation;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Validates <see cref="GenerateStatutoryDocumentsCommand"/>.</summary>
public sealed class GenerateStatutoryDocumentsCommandValidator : AbstractValidator<GenerateStatutoryDocumentsCommand>
{
    private const int NameLength = 160;
    private const int DateLength = 40;
    private const int MaxAttendees = 60;

    /// <summary>Initializes a new instance of the <see cref="GenerateStatutoryDocumentsCommandValidator"/> class.</summary>
    public GenerateStatutoryDocumentsCommandValidator()
    {
        _ = RuleFor(c => c.Id).NotEmpty().OverridePropertyName("id").WithMessage("The id field is required.");
        _ = RuleFor(c => c.Kinds).NotEmpty().OverridePropertyName("kinds").WithMessage("The kinds field is required.");
        _ = RuleForEach(c => c.Kinds)
            .Must(k => StatutoryArtifactKinds.Documents.Contains(k, StringComparer.Ordinal))
            .OverridePropertyName("kinds")
            .WithMessage("The selected kind is invalid.");
        _ = RuleFor(c => c.Meeting.MeetingDate).MaximumLength(DateLength).OverridePropertyName("meeting.meeting_date");
        _ = RuleFor(c => c.Meeting.MeetingPlace).MaximumLength(NameLength).OverridePropertyName("meeting.meeting_place");
        _ = RuleFor(c => c.Meeting.Chair).MaximumLength(NameLength).OverridePropertyName("meeting.chair");
        _ = RuleFor(c => c.Meeting.Secretary).MaximumLength(NameLength).OverridePropertyName("meeting.secretary");
        _ = RuleFor(c => c.Meeting.Attendees.Count)
            .LessThanOrEqualTo(MaxAttendees)
            .OverridePropertyName("meeting.attendees")
            .WithMessage("The meeting.attendees field must not have more than 60 items.");
        _ = RuleForEach(c => c.Meeting.Attendees).MaximumLength(NameLength).OverridePropertyName("meeting.attendees");
    }
}
