// <copyright file="SubmitEnrolmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>Validates the fixed fields of <see cref="SubmitEnrolmentCommand"/>; the form's own fields are checked by the handler.</summary>
public sealed class SubmitEnrolmentCommandValidator : AbstractValidator<SubmitEnrolmentCommand>
{
    private const int AgeOfMajority = 18;

    /// <summary>Initializes a new instance of the <see cref="SubmitEnrolmentCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The time provider.</param>
    public SubmitEnrolmentCommandValidator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        DateOnly Today() => DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

        _ = RuleFor(x => x.Person.FirstName).NotEmpty().MaximumLength(100).OverridePropertyName("first_name");
        _ = RuleFor(x => x.Person.LastName).NotEmpty().MaximumLength(100).OverridePropertyName("last_name");
        _ = RuleFor(x => x.Person.Email).NotEmpty().EmailAddress().MaximumLength(255).OverridePropertyName("email");
        _ = RuleFor(x => x.Person.Phone).MaximumLength(50).OverridePropertyName("phone");
        _ = RuleFor(x => x.Person.BirthDate)
            .Must(value => TryDate(value, out var date) && date < Today())
            .WithMessage("The birth date must be a past date (yyyy-MM-dd).")
            .OverridePropertyName("birth_date");
        _ = RuleFor(x => x.Person.BirthPlace).MaximumLength(255).OverridePropertyName("birth_place");
        _ = RuleFor(x => x.Person.Gender).MaximumLength(20).OverridePropertyName("gender");
        _ = RuleFor(x => x.Person.TaxCode).NotEmpty().MaximumLength(30).OverridePropertyName("tax_code");
        _ = RuleFor(x => x.Person.PrivacyAccepted).Equal(toCompare: true).OverridePropertyName("privacy_accepted");
        _ = RuleFor(x => x.Person.Website).Empty().OverridePropertyName("website");
        _ = RuleFor(x => x.Person.GuardianPhone).MaximumLength(50).OverridePropertyName("guardian_phone");
        _ = RuleFor(x => x.Person.GuardianRelationship).MaximumLength(50).OverridePropertyName("guardian_relationship");

        _ = When(
            x => TryDate(x.Person.BirthDate, out var date) && date.AddYears(AgeOfMajority) > Today(),
            () =>
            {
                _ = RuleFor(x => x.Person.GuardianFirstName).NotEmpty().MaximumLength(100).OverridePropertyName("guardian_first_name");
                _ = RuleFor(x => x.Person.GuardianLastName).NotEmpty().MaximumLength(100).OverridePropertyName("guardian_last_name");
                _ = RuleFor(x => x.Person.GuardianEmail).NotEmpty().EmailAddress().MaximumLength(255).OverridePropertyName("guardian_email");
            });
    }

    private static bool TryDate(string? value, out DateOnly date) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
}
