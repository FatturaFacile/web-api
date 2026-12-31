// <copyright file="RegisterVarroaTreatmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="RegisterVarroaTreatmentCommand"/>.
/// </summary>
public sealed class RegisterVarroaTreatmentCommandValidator : AbstractValidator<RegisterVarroaTreatmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RegisterVarroaTreatmentCommandValidator"/> class.
    /// </summary>
    public RegisterVarroaTreatmentCommandValidator()
    {
        _ = RuleFor(x => x.ApiaryId)
            .NotNull()
            .OverridePropertyName("apiary_id")
            .WithMessage("The apiary id field is required.");
        _ = RuleFor(x => x.TreatmentDate)
            .NotNull()
            .OverridePropertyName("treatment_date")
            .WithMessage("The treatment date field is required.");
        _ = RuleFor(x => x.Product)
            .Must(product => BeekeepingVocabulary.TreatmentProducts.Any(p => string.Equals(p.Product, product, StringComparison.Ordinal)))
            .OverridePropertyName("product")
            .WithMessage("The selected product is invalid.");
        _ = RuleFor(x => x.HiveIds)
            .Must(ids => ids!.Count <= 500 && ids.All(id => id is not null))
            .When(x => x.HiveIds is not null)
            .OverridePropertyName("hive_ids")
            .WithMessage("The hive ids field must contain at most 500 hives.");
        _ = RuleFor(x => x.TreatmentEndDate)
            .Must((x, end) => end >= x.TreatmentDate)
            .When(x => x.TreatmentEndDate is not null && x.TreatmentDate is not null)
            .OverridePropertyName("treatment_end_date")
            .WithMessage("The treatment end date field must be a date after or equal to treatment date.");
        _ = RuleFor(x => x.WithdrawalDays).InclusiveBetween(0, 365).OverridePropertyName("withdrawal_days");
        _ = RuleFor(x => x.ActiveSubstance).MaximumLength(40).OverridePropertyName("active_substance");
        _ = RuleFor(x => x.CommercialName).MaximumLength(120).OverridePropertyName("commercial_name");
        _ = RuleFor(x => x.DrugBatch).MaximumLength(60).OverridePropertyName("drug_batch");
        _ = RuleFor(x => x.PrescriptionRef).MaximumLength(80).OverridePropertyName("prescription_ref");
        _ = RuleFor(x => x.Veterinarian).MaximumLength(120).OverridePropertyName("veterinarian");
        _ = RuleFor(x => x.Dosage).MaximumLength(80).OverridePropertyName("dosage");
        _ = RuleFor(x => x.ApplicationMethod).MaximumLength(40).OverridePropertyName("application_method");
        _ = RuleFor(x => x.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
