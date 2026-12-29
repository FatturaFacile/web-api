// <copyright file="ChildcareChildFieldsValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates the values of a child; the names, contact and enrolment date are required on enrolment.</summary>
internal sealed class ChildcareChildFieldsValidator : AbstractValidator<ChildcareChildFields>
{
    /// <summary>Initializes a new instance of the <see cref="ChildcareChildFieldsValidator"/> class.</summary>
    /// <param name="creating">Whether the child is being enrolled.</param>
    /// <param name="timeProvider">The clock.</param>
    public ChildcareChildFieldsValidator(bool creating, TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        string[] statuses = creating
            ? [ChildcareChildStatuses.Active, ChildcareChildStatuses.Waiting]
            : [ChildcareChildStatuses.Active, ChildcareChildStatuses.Left, ChildcareChildStatuses.Waiting];

        _ = RuleFor(x => x.BillingContactId.Value).NotNull().When(x => creating || x.BillingContactId.HasValue).OverridePropertyName("billing_contact_id");
        _ = RuleFor(x => x.FirstName.Value).NotEmpty().When(x => creating || x.FirstName.HasValue).OverridePropertyName("first_name");
        _ = RuleFor(x => x.LastName.Value).NotEmpty().When(x => creating || x.LastName.HasValue).OverridePropertyName("last_name");
        _ = RuleFor(x => x.EnrolledOn.Value).NotNull().When(x => creating || x.EnrolledOn.HasValue).OverridePropertyName("enrolled_on");
        _ = RuleFor(x => x.FirstName.Value).MaximumLength(100).OverridePropertyName("first_name");
        _ = RuleFor(x => x.LastName.Value).MaximumLength(100).OverridePropertyName("last_name");
        _ = RuleFor(x => x.BirthDate.Value)
            .Must(v => v is null || v <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))
            .WithMessage("The birth date may not be in the future.").OverridePropertyName("birth_date");
        _ = RuleFor(x => x.Allergies.Value).MaximumLength(2000).OverridePropertyName("allergies");
        _ = RuleFor(x => x.DietaryNotes.Value).MaximumLength(2000).OverridePropertyName("dietary_notes");
        _ = RuleFor(x => x.HealthNotes.Value).MaximumLength(5000).OverridePropertyName("health_notes");
        _ = RuleFor(x => x.SubsidyCanton.Value)
            .Must(v => v is null || (v.Length == 2 && v.All(char.IsAsciiLetterUpper)))
            .WithMessage("The canton must be two capital letters.").OverridePropertyName("subsidy_canton");
        _ = RuleFor(x => x.SubsidyInputs.Value)
            .Must(v => v?.Values.All(amount => decimal.Round(amount, 2, MidpointRounding.ToEven) == amount) != false)
            .WithMessage("The subsidy inputs may have at most two decimals.").OverridePropertyName("subsidy_inputs");
        _ = RuleFor(x => x.LeftOn.Value)
            .Must((x, left) => left is null || x.EnrolledOn.Or(fallback: null) is not { } enrolled || left >= enrolled)
            .WithMessage("The leaving date may not precede the enrolment date.").OverridePropertyName("left_on");
        _ = RuleFor(x => x.Status.Value)
            .Must(v => v is not null && statuses.Contains(v, StringComparer.Ordinal))
            .When(x => x.Status.HasValue).WithMessage("The selected status is invalid.").OverridePropertyName("status");
    }
}
