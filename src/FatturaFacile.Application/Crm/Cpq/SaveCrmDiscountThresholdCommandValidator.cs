// <copyright file="SaveCrmDiscountThresholdCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Validates <see cref="SaveCrmDiscountThresholdCommand"/>.</summary>
public sealed class SaveCrmDiscountThresholdCommandValidator : AbstractValidator<SaveCrmDiscountThresholdCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmDiscountThresholdCommandValidator"/> class.</summary>
    public SaveCrmDiscountThresholdCommandValidator()
    {
        _ = RuleFor(c => c.FromDiscountPercent).NotNull().When(c => c.Id is null).OverridePropertyName("from_discount_percent");
        _ = RuleFor(c => c.FromDiscountPercent).InclusiveBetween(0m, 100m).OverridePropertyName("from_discount_percent");
        _ = RuleFor(c => c.ApproverRole).NotEmpty().When(c => c.Id is null).OverridePropertyName("approver_role");
        _ = RuleFor(c => c.ApproverRole).Must(v => CrmChoices.Allows(v, [.. CrmApproverRoles.All])).OverridePropertyName("approver_role").WithMessage("The selected role is invalid.");
    }
}
