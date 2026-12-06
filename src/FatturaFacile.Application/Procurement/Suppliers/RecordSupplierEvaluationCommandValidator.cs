// <copyright file="RecordSupplierEvaluationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Validates a formal supplier evaluation (Laravel "StoreSupplierEvaluationRequest").
/// </summary>
public sealed class RecordSupplierEvaluationCommandValidator : AbstractValidator<RecordSupplierEvaluationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordSupplierEvaluationCommandValidator"/> class.
    /// </summary>
    public RecordSupplierEvaluationCommandValidator()
    {
        Period();
        Rate("on_time_delivery_rate", r => r.Input.OnTimeDeliveryRate);
        Rate("quality_acceptance_rate", r => r.Input.QualityAcceptanceRate);
        Rate("price_competitiveness_score", r => r.Input.PriceCompetitivenessScore);
        _ = RuleFor(r => r.Input.OverallRating.Value)
            .NotEmpty()
            .WithMessage("The overall rating field is required.")
            .OverridePropertyName("overall_rating");
        _ = RuleFor(r => r.Input.OverallRating.Value)
            .Must(SupplierRatings.IsValid)
            .WithMessage("The selected overall rating is invalid.")
            .When(r => !string.IsNullOrWhiteSpace(r.Input.OverallRating.Value))
            .OverridePropertyName("overall_rating");
        _ = RuleFor(r => r.Input.IsApprovedVendor.Value)
            .NotNull()
            .WithMessage("The is approved vendor field is required.")
            .OverridePropertyName("is_approved_vendor");
        _ = RuleFor(r => r.Input.Comments.Value)
            .MaximumLength(SupplierEvaluation.CommentsMaxLength)
            .WithMessage("The comments field must not be greater than 2000 characters.")
            .OverridePropertyName("comments");
    }

    private void Period()
    {
        _ = RuleFor(r => r.Input.EvaluationPeriodStart.Value)
            .NotEmpty()
            .WithMessage("The evaluation period start field is required.")
            .OverridePropertyName("evaluation_period_start");
        _ = RuleFor(r => r.Input.EvaluationPeriodEnd.Value)
            .NotEmpty()
            .WithMessage("The evaluation period end field is required.")
            .OverridePropertyName("evaluation_period_end");
        _ = RuleFor(r => r.Input.EvaluationPeriodStart.Value)
            .Must(value => ProcurementInputs.LooseDay(value) is not null)
            .WithMessage("The evaluation period start field must be a valid date.")
            .When(r => !string.IsNullOrWhiteSpace(r.Input.EvaluationPeriodStart.Value))
            .OverridePropertyName("evaluation_period_start");
        _ = RuleFor(r => r.Input.EvaluationPeriodEnd.Value)
            .Must(value => ProcurementInputs.LooseDay(value) is not null)
            .WithMessage("The evaluation period end field must be a valid date.")
            .When(r => !string.IsNullOrWhiteSpace(r.Input.EvaluationPeriodEnd.Value))
            .OverridePropertyName("evaluation_period_end");
        _ = RuleFor(r => r.Input.EvaluationPeriodEnd.Value)
            .Must((request, value) => ProcurementInputs.LooseDay(value)!.Value >= ProcurementInputs.LooseDay(request.Input.EvaluationPeriodStart.Value)!.Value)
            .WithMessage("The evaluation period end field must be a date after or equal to evaluation period start.")
            .When(r => ProcurementInputs.LooseDay(r.Input.EvaluationPeriodEnd.Value) is not null && ProcurementInputs.LooseDay(r.Input.EvaluationPeriodStart.Value) is not null)
            .OverridePropertyName("evaluation_period_end");
    }

    private void Rate(string field, Func<RecordSupplierEvaluationCommand, Optional<decimal?>> read)
    {
        var label = field.Replace('_', ' ');
        _ = RuleFor(r => read(r).Value)
            .NotNull()
            .WithMessage($"The {label} field is required.")
            .OverridePropertyName(field);
        _ = RuleFor(r => read(r).Value)
            .Must(value => value is >= 0m and <= 100m)
            .WithMessage($"The {label} field must be between 0 and 100.")
            .When(r => read(r).Value is not null)
            .OverridePropertyName(field);
    }
}
