// <copyright file="AddMeetingParticipantsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Validates <see cref="AddMeetingParticipantsCommand"/>.</summary>
public sealed class AddMeetingParticipantsCommandValidator : AbstractValidator<AddMeetingParticipantsCommand>
{
    private const int MaximumMembers = 5000;

    private const int MaximumRoles = 100;

    private static readonly string[] Sources = ["members", "board", "registry_type", "selected"];

    /// <summary>Initializes a new instance of the <see cref="AddMeetingParticipantsCommandValidator"/> class.</summary>
    public AddMeetingParticipantsCommandValidator()
    {
        _ = RuleFor(x => x.Source)
            .Must(source => Sources.Contains(source, StringComparer.Ordinal))
            .WithMessage("The source is not valid.")
            .OverridePropertyName("source");
        _ = RuleFor(x => x.MemberIds)
            .Must(ids => ids is { Count: > 0 and <= MaximumMembers })
            .WithMessage("Between 1 and 5000 people are required.")
            .When(x => string.Equals(x.Source, "selected", StringComparison.Ordinal))
            .OverridePropertyName("member_ids");
        _ = RuleFor(x => x.RegistryTypeId)
            .NotNull()
            .WithMessage("The registry type is required.")
            .When(x => string.Equals(x.Source, "registry_type", StringComparison.Ordinal))
            .OverridePropertyName("registry_type_id");
        _ = RuleFor(x => x.SocialRoleIds)
            .Must(ids => ids is null || ids.Count <= MaximumRoles)
            .WithMessage("At most 100 offices are allowed.")
            .OverridePropertyName("social_role_ids");
    }
}
