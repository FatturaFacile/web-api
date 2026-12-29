// <copyright file="DischargeMrnLotsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FluentValidation;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Validates <see cref="DischargeMrnLotsCommand"/>.
/// </summary>
public sealed class DischargeMrnLotsCommandValidator : AbstractValidator<DischargeMrnLotsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DischargeMrnLotsCommandValidator"/> class.
    /// </summary>
    public DischargeMrnLotsCommandValidator()
    {
        _ = RuleFor(x => x.AuthorizationId).NotEmpty().OverridePropertyName("authorization_id");
        _ = RuleFor(x => x.DischargeType).NotEmpty().Must(v => v is null || BondedWarehouseVocabulary.DischargeTypes.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected discharge type is invalid.").OverridePropertyName("discharge_type");
        _ = RuleFor(x => x.AllocationMethod).NotEmpty().Must(v => v is null || BondedWarehouseVocabulary.AllocationMethods.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected allocation method is invalid.").OverridePropertyName("allocation_method");
        _ = RuleFor(x => x.DischargeDate).NotNull().OverridePropertyName("discharge_date");
        _ = When(x => string.Equals(x.AllocationMethod, BondedWarehouseVocabulary.Fifo, StringComparison.Ordinal), () =>
        {
            _ = RuleFor(x => x.ProductId).NotEmpty().OverridePropertyName("product_id");
            _ = RuleFor(x => x.Quantity).NotNull().GreaterThan(0m).OverridePropertyName("quantity");
        });
        _ = When(x => string.Equals(x.AllocationMethod, BondedWarehouseVocabulary.SpecificMrn, StringComparison.Ordinal), () =>
        {
            _ = RuleFor(x => x.Allocations).NotEmpty().OverridePropertyName("allocations");
            _ = RuleForEach(x => x.Allocations)
                .Must(a => a.MrnLotId is not null && a.Quantity > 0m && (a.NetWeightKg is null || a.NetWeightKg >= 0m))
                .WithMessage("Each allocation needs a lot and a positive quantity.")
                .OverridePropertyName("allocations");
        });
        _ = RuleFor(x => x.DischargeMrnNumber).NotEmpty()
            .When(x => !x.Simulate && !string.Equals(x.DischargeType, BondedWarehouseVocabulary.UsualHandling, StringComparison.Ordinal))
            .OverridePropertyName("discharge_mrn_number");
        _ = RuleFor(x => x.DischargeMrnNumber).Must(v => string.IsNullOrEmpty(v) || CustomsCodes.IsValidMrn(v))
            .WithMessage("The discharge mrn number format is invalid.").OverridePropertyName("discharge_mrn_number");
        _ = RuleFor(x => x.UsualHandlingCode).NotEmpty()
            .When(x => string.Equals(x.DischargeType, BondedWarehouseVocabulary.UsualHandling, StringComparison.Ordinal))
            .OverridePropertyName("usual_handling_code");
        _ = RuleFor(x => x.UsualHandlingCode).Must(v => v is null || BondedWarehouseVocabulary.UsualHandlingOperations.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected usual handling code is invalid.").OverridePropertyName("usual_handling_code");
        _ = RuleFor(x => x.UsualHandlingNotes).MaximumLength(2000).OverridePropertyName("usual_handling_notes");
    }
}
