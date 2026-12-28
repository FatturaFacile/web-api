// <copyright file="SaveEnrolmentFormCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Enrolment;
using FatturaFacile.Domain.Associations;
using FluentValidation;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Validates <see cref="SaveEnrolmentFormCommand"/>.</summary>
public sealed class SaveEnrolmentFormCommandValidator : AbstractValidator<SaveEnrolmentFormCommand>
{
    private const int MaximumFields = 50;

    private static readonly string[] Modes = [AssociationEnrolmentForm.AutomaticApproval, AssociationEnrolmentForm.BoardApproval];

    private static readonly string[] Types = ["text", "number", "date", "boolean", "select"];

    /// <summary>Initializes a new instance of the <see cref="SaveEnrolmentFormCommandValidator"/> class.</summary>
    public SaveEnrolmentFormCommandValidator()
    {
        _ = RuleFor(x => x.Fields.Title).NotEmpty().MaximumLength(255).OverridePropertyName("title");
        _ = RuleFor(x => x.Fields.Description).MaximumLength(5000).OverridePropertyName("description");
        _ = RuleFor(x => x.Fields.YearId).NotNull().OverridePropertyName("year_id");
        _ = RuleFor(x => x.Fields.MembershipTypeId).NotNull().OverridePropertyName("membership_type_id");
        _ = RuleFor(x => x.Fields.ApprovalMode)
            .Must(v => Modes.Contains(v, StringComparer.Ordinal))
            .When(x => x.Fields.Has(nameof(EnrolmentFormFields.ApprovalMode)))
            .OverridePropertyName("approval_mode");
        _ = RuleFor(x => x.Fields.IsActive).NotNull().When(x => x.Fields.Has(nameof(EnrolmentFormFields.IsActive))).OverridePropertyName("is_active");
        _ = RuleFor(x => x.Fields.ClosesAt)
            .Must((command, closes) => closes >= command.Fields.OpensAt)
            .When(x => x.Fields.OpensAt is not null && x.Fields.ClosesAt is not null)
            .OverridePropertyName("closes_at");
        _ = RuleFor(x => x.Fields.Fields).Must(AreValid).WithMessage("The fields are not valid.").OverridePropertyName("fields");
    }

    private static bool AreValid(IReadOnlyList<EnrolmentFieldDefinition>? fields) =>
        fields is null
        || (fields.Count <= MaximumFields
            && fields.All(IsValid)
            && fields.Select(f => f.Code).ToHashSet(StringComparer.Ordinal).Count == fields.Count);

    private static bool IsValid(EnrolmentFieldDefinition? field) =>
        field is not null && HasCodeAndLabel(field) && HasKnownTypeAndOptions(field);

    private static bool HasCodeAndLabel(EnrolmentFieldDefinition field) =>
        field.Code is { Length: > 0 and <= 50 } code
        && code.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '_')
        && field.Label is { Length: <= 255 }
        && !string.IsNullOrWhiteSpace(field.Label);

    private static bool HasKnownTypeAndOptions(EnrolmentFieldDefinition field) =>
        (field.Type is null || Types.Contains(field.Type, StringComparer.Ordinal))
        && (field.Options?.All(o => o is { Length: <= 255 }) ?? true);
}
