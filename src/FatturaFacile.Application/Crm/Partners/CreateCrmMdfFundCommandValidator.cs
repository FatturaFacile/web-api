// <copyright file="CreateCrmMdfFundCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Validates <see cref="CreateCrmMdfFundCommand"/>.</summary>
public sealed class CreateCrmMdfFundCommandValidator : AbstractValidator<CreateCrmMdfFundCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCrmMdfFundCommandValidator"/> class.</summary>
    public CreateCrmMdfFundCommandValidator()
    {
        _ = RuleFor(c => c.PartnerId).NotEmpty().OverridePropertyName("partner_id");
        _ = RuleFor(c => c.FiscalYear).NotNull().InclusiveBetween(2000, 2100).OverridePropertyName("fiscal_year");
        _ = RuleFor(c => c.AllocatedAmount).InclusiveBetween(0, 9_999_999_999_999.99m).OverridePropertyName("allocated_amount");
        _ = RuleFor(c => c.Currency).Length(3).OverridePropertyName("currency");
    }
}
