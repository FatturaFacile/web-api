// <copyright file="UpdateSupplierQualificationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Validates the qualification of a supplier (Laravel "UpdateSupplierQualificationRequest").
/// </summary>
public sealed class UpdateSupplierQualificationCommandValidator : AbstractValidator<UpdateSupplierQualificationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateSupplierQualificationCommandValidator"/> class.
    /// </summary>
    public UpdateSupplierQualificationCommandValidator()
    {
        _ = RuleFor(r => r.Input.QualificationStatus.Value)
            .NotEmpty()
            .WithMessage("The qualification status field is required.")
            .OverridePropertyName("qualification_status");
        _ = RuleFor(r => r.Input.QualificationStatus.Value)
            .Must(SupplierQualificationStatuses.IsValid)
            .WithMessage("The selected qualification status is invalid.")
            .When(r => !string.IsNullOrWhiteSpace(r.Input.QualificationStatus.Value))
            .OverridePropertyName("qualification_status");
        _ = RuleFor(r => r.Input.ReviewDate.Value)
            .Must(value => ProcurementInputs.StrictDay(value) is not null)
            .WithMessage("The review date field must match the format Y-m-d.")
            .When(r => !string.IsNullOrWhiteSpace(r.Input.ReviewDate.Value))
            .OverridePropertyName("review_date");
        Tolerance("over_receipt_tolerance_percent", r => r.Input.OverReceiptTolerancePercent);
        Tolerance("price_tolerance_percent", r => r.Input.PriceTolerancePercent);
        _ = RuleFor(r => r.Input.Notes.Value)
            .MaximumLength(ProcurementLimits.CommentsMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .OverridePropertyName("notes");
    }

    private void Tolerance(string field, Func<UpdateSupplierQualificationCommand, Optional<decimal?>> read)
    {
        var label = field.Replace('_', ' ');
        _ = RuleFor(r => read(r).Value)
            .Must(value => ProcurementInputs.HasAtMostTwoDecimals(value!.Value))
            .WithMessage($"The {label} field must have 0-2 decimal places.")
            .When(r => read(r).Value is not null)
            .OverridePropertyName(field);
        _ = RuleFor(r => read(r).Value)
            .Must(value => value >= 0m)
            .WithMessage($"The {label} field must be at least 0.")
            .When(r => read(r).Value is not null)
            .OverridePropertyName(field);
        _ = RuleFor(r => read(r).Value)
            .Must(value => value <= ProcurementLimits.MaxPercent)
            .WithMessage($"The {label} field must not be greater than 100.")
            .When(r => read(r).Value is not null)
            .OverridePropertyName(field);
    }
}
