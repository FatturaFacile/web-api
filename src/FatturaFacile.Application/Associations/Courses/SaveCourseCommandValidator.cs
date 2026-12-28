// <copyright file="SaveCourseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Validates <see cref="SaveCourseCommand"/>.</summary>
public sealed class SaveCourseCommandValidator : AbstractValidator<SaveCourseCommand>
{
    private static readonly string[] Kinds = ["recurring", "event", "big_event"];

    private static readonly string[] Statuses = [AssociationCourse.ActiveStatus, "cancelled", "ended"];

    private static readonly string[] Certificates = [AssociationMedicalCertificate.NonCompetitiveKind, AssociationMedicalCertificate.CompetitiveKind];

    /// <summary>Initializes a new instance of the <see cref="SaveCourseCommandValidator"/> class.</summary>
    public SaveCourseCommandValidator()
    {
        _ = RuleFor(x => x.Fields.Title).NotEmpty().OverridePropertyName("title");
        _ = RuleFor(x => x.Fields.StartsOn).NotNull().OverridePropertyName("starts_on");
        _ = RuleFor(x => x.Fields.Code).MaximumLength(50).OverridePropertyName("code");
        _ = RuleFor(x => x.Fields.Description).MaximumLength(5000).OverridePropertyName("description");
        _ = RuleFor(x => x.Fields.Location).MaximumLength(255).OverridePropertyName("location");
        _ = RuleFor(x => x.Fields.Title).MaximumLength(255).OverridePropertyName("title");
        _ = RuleFor(x => x.Fields.Kind).NotNull().When(x => x.Fields.Has(nameof(CourseFields.Kind))).OverridePropertyName("kind");
        _ = RuleFor(x => x.Fields.Status).NotNull().When(x => x.Fields.Has(nameof(CourseFields.Status))).OverridePropertyName("status");
        _ = RuleFor(x => x.Fields.WaitlistEnabled).NotNull().When(x => x.Fields.Has(nameof(CourseFields.WaitlistEnabled))).OverridePropertyName("waitlist_enabled");
        _ = RuleFor(x => x.Fields.AutoCloseWhenFull).NotNull().When(x => x.Fields.Has(nameof(CourseFields.AutoCloseWhenFull))).OverridePropertyName("auto_close_when_full");
        _ = RuleFor(x => x.Fields.RegistrationsOpen).NotNull().When(x => x.Fields.Has(nameof(CourseFields.RegistrationsOpen))).OverridePropertyName("registrations_open");
        _ = RuleFor(x => x.Fields.Kind).Must(v => Kinds.Contains(v, StringComparer.Ordinal)).When(x => x.Fields.Kind is not null).OverridePropertyName("kind");
        _ = RuleFor(x => x.Fields.Status).Must(v => Statuses.Contains(v, StringComparer.Ordinal)).When(x => x.Fields.Status is not null).OverridePropertyName("status");
        _ = RuleFor(x => x.Fields.RequiredCertificate)
            .Must(v => Certificates.Contains(v, StringComparer.Ordinal))
            .When(x => x.Fields.RequiredCertificate is not null)
            .OverridePropertyName("required_certificate");
        _ = RuleFor(x => x.Fields.Capacity).GreaterThanOrEqualTo(1).When(x => x.Fields.Capacity is not null).OverridePropertyName("capacity");
    }
}
