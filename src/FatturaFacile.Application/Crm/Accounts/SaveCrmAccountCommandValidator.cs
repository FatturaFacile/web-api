// <copyright file="SaveCrmAccountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Validates <see cref="SaveCrmAccountCommand"/>.</summary>
public sealed class SaveCrmAccountCommandValidator : AbstractValidator<SaveCrmAccountCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmAccountCommandValidator"/> class.</summary>
    public SaveCrmAccountCommandValidator()
    {
        _ = RuleFor(c => c.Name.Value).NotEmpty().OverridePropertyName("name").When(c => c.Id is null && c.ContactId.Value is null);
        _ = RuleFor(c => c.Name.Value).MaximumLength(200).OverridePropertyName("name");
        _ = RuleFor(c => c.Tier.Value).Must(v => v is null || CrmAccountTiers.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("tier").WithMessage("The tier is not valid.");
        _ = RuleFor(c => c.Status.Value).Must(v => v is null || CrmAccountStatuses.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("status").WithMessage("The status is not valid.");
        _ = RuleFor(c => c.Industry.Value).MaximumLength(100).OverridePropertyName("industry");
        _ = RuleFor(c => c.Website.Value).MaximumLength(255).OverridePropertyName("website");
        _ = RuleFor(c => c.AnnualRevenue.Value).GreaterThanOrEqualTo(0m).OverridePropertyName("annual_revenue").When(c => c.AnnualRevenue.Value is not null);
        _ = RuleFor(c => c.EmployeeCount.Value).GreaterThanOrEqualTo(0).OverridePropertyName("employee_count").When(c => c.EmployeeCount.Value is not null);
        _ = RuleFor(c => c.VatNumber.Value).MaximumLength(30).OverridePropertyName("vat_number");
        _ = RuleFor(c => c.FiscalCode.Value).MaximumLength(16).OverridePropertyName("fiscal_code");
        _ = RuleFor(c => c.Email.Value).EmailAddress().MaximumLength(255).OverridePropertyName("email").When(c => c.Email.Value is not null);
        _ = RuleFor(c => c.Phone.Value).MaximumLength(50).OverridePropertyName("phone");
        _ = RuleFor(c => c.Pec.Value).EmailAddress().MaximumLength(255).OverridePropertyName("pec").When(c => c.Pec.Value is not null);
        _ = RuleFor(c => c.SdiCode.Value).MaximumLength(7).OverridePropertyName("sdi_code");
        _ = RuleFor(c => c.Country.Value).Length(2).OverridePropertyName("country").When(c => c.Country.Value is not null);
    }
}
