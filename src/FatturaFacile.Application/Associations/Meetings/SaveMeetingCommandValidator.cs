// <copyright file="SaveMeetingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Validates <see cref="SaveMeetingCommand"/>.</summary>
public sealed class SaveMeetingCommandValidator : AbstractValidator<SaveMeetingCommand>
{
    private static readonly string[] Bodies = ["assembly", "board", "other"];

    /// <summary>Initializes a new instance of the <see cref="SaveMeetingCommandValidator"/> class.</summary>
    public SaveMeetingCommandValidator()
    {
        _ = RuleFor(x => x.Fields.Body)
            .Must(v => Bodies.Contains(v, StringComparer.Ordinal))
            .When(x => x.Id is null || x.Fields.Has(nameof(MeetingFields.Body)))
            .OverridePropertyName("body");
        _ = RuleFor(x => x.Fields.Title)
            .NotEmpty()
            .When(x => x.Id is null || x.Fields.Has(nameof(MeetingFields.Title)))
            .OverridePropertyName("title");
        _ = RuleFor(x => x.Fields.Title).MaximumLength(255).OverridePropertyName("title");
        _ = RuleFor(x => x.Fields.BodyName)
            .NotEmpty()
            .When(x => string.Equals(x.Fields.Body, "other", StringComparison.Ordinal))
            .OverridePropertyName("body_name");
        _ = RuleFor(x => x.Fields.BodyName).MaximumLength(255).OverridePropertyName("body_name");
        _ = RuleFor(x => x.Fields.Subject).MaximumLength(10000).OverridePropertyName("subject");
        _ = RuleFor(x => x.Fields.Location).MaximumLength(255).OverridePropertyName("location");
        _ = RuleFor(x => x.Fields.OnlineUrl)
            .Must(v => Uri.TryCreate(v, UriKind.Absolute, out var uri) && (string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal) || string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)))
            .When(x => !string.IsNullOrEmpty(x.Fields.OnlineUrl))
            .OverridePropertyName("online_url");
        _ = RuleFor(x => x.Fields.OnlineUrl).MaximumLength(500).OverridePropertyName("online_url");
        _ = RuleFor(x => x.Fields.SecondCallAt)
            .Must((command, second) => second > command.Fields.ScheduledAt)
            .When(x => x.Fields.SecondCallAt is not null && x.Fields.ScheduledAt is not null)
            .OverridePropertyName("second_call_at");
        _ = RuleFor(x => x.Fields.FirstCallQuorumPercent).GreaterThan(0m).LessThanOrEqualTo(100m).OverridePropertyName("first_call_quorum_percent");
        _ = RuleFor(x => x.Fields.SecondCallQuorumPercent).GreaterThan(0m).LessThanOrEqualTo(100m).OverridePropertyName("second_call_quorum_percent");
        _ = RuleFor(x => x.Fields.ProxiesAllowed)
            .NotNull()
            .When(x => x.Fields.Has(nameof(MeetingFields.ProxiesAllowed)))
            .OverridePropertyName("proxies_allowed");
    }
}
