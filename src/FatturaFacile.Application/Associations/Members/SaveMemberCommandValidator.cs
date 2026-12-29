// <copyright file="SaveMemberCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net.Mail;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Validates <see cref="SaveMemberCommand"/>.</summary>
public sealed class SaveMemberCommandValidator : AbstractValidator<SaveMemberCommand>
{
    private const int Short = 20;

    private const int Phone = 50;

    private const int Code = 30;

    private const int Text = 255;

    private const int Emergency = 500;

    private const int Long = 5000;

    private static readonly string[] States = ["candidate", "active", "inactive", "ceased"];

    /// <summary>Initializes a new instance of the <see cref="SaveMemberCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The clock.</param>
    public SaveMemberCommandValidator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _ = When(x => x.Id is null && x.Fields.ContactId is null && string.IsNullOrWhiteSpace(x.Fields.CompanyName), () =>
        {
            _ = RuleFor(x => x.Fields.FirstName).NotEmpty().OverridePropertyName("first_name");
            _ = RuleFor(x => x.Fields.LastName).NotEmpty().OverridePropertyName("last_name");
        });
        _ = RuleFor(x => x.Fields.ContactId).Null().When(x => x.Id is not null).OverridePropertyName("contact_id");
        _ = RuleFor(x => x.Fields.FirstName).MaximumLength(Text).OverridePropertyName("first_name");
        _ = RuleFor(x => x.Fields.LastName).MaximumLength(Text).OverridePropertyName("last_name");
        _ = RuleFor(x => x.Fields.CompanyName).MaximumLength(Text).OverridePropertyName("company_name");
        _ = RuleFor(x => x.Fields.Email)
            .Must(email => string.IsNullOrEmpty(email) || (email.Length <= Text && MailAddress.TryCreate(email, out var parsed) && string.Equals(parsed.Address, email, StringComparison.Ordinal)))
            .WithMessage("The email address is not valid.")
            .OverridePropertyName("email");
        _ = RuleFor(x => x.Fields.Phone).MaximumLength(Phone).OverridePropertyName("phone");
        _ = RuleFor(x => x.Fields.Status)
            .Must(status => status is null || States.Contains(status, StringComparer.Ordinal))
            .WithMessage("The status is not valid.")
            .OverridePropertyName("status");
        _ = RuleFor(x => x.Fields.FamilyId)
            .Must(value => string.IsNullOrEmpty(value) || Guid.TryParse(value, out _))
            .WithMessage("The family is not valid.")
            .OverridePropertyName("family_id");
        _ = RuleFor(x => x.Fields.JoinedOn).Must(IsDate).WithMessage("The date is not valid.").OverridePropertyName("joined_on");
        _ = RuleFor(x => x.Fields.LeftOn).Must(IsDate).WithMessage("The date is not valid.").OverridePropertyName("left_on");
        _ = RuleFor(x => x.Fields.BirthDate)
            .Must(value => string.IsNullOrEmpty(value)
                || (DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) && day < DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime)))
            .WithMessage("The date of birth must be a past date as yyyy-MM-dd.")
            .OverridePropertyName("birth_date");
        _ = RuleFor(x => x.Fields.BirthPlace).MaximumLength(Text).OverridePropertyName("birth_place");
        _ = RuleFor(x => x.Fields.Gender).MaximumLength(Short).OverridePropertyName("gender");
        _ = RuleFor(x => x.Fields.TaxCode).MaximumLength(Code).OverridePropertyName("tax_code");
        _ = RuleFor(x => x.Fields.IdentityDocument).MaximumLength(Text).OverridePropertyName("identity_document");
        _ = RuleFor(x => x.Fields.HealthNotes).MaximumLength(Long).OverridePropertyName("health_notes");
        _ = RuleFor(x => x.Fields.Allergies).MaximumLength(Long).OverridePropertyName("allergies");
        _ = RuleFor(x => x.Fields.EmergencyContact).MaximumLength(Emergency).OverridePropertyName("emergency_contact");
        _ = RuleFor(x => x.Fields.InternalNotes).MaximumLength(Long).OverridePropertyName("internal_notes");
    }

    private static bool IsDate(string? value) =>
        string.IsNullOrEmpty(value) || DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
}
