// <copyright file="SaveCrmLeadCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Validates <see cref="SaveCrmLeadCommand"/>.</summary>
public sealed class SaveCrmLeadCommandValidator : AbstractValidator<SaveCrmLeadCommand>
{
    private static readonly string[] Allowed = [CrmLeadStatuses.New, CrmLeadStatuses.Contacting, CrmLeadStatuses.Engaged, CrmLeadStatuses.Archived];

    /// <summary>Initializes a new instance of the <see cref="SaveCrmLeadCommandValidator"/> class.</summary>
    public SaveCrmLeadCommandValidator()
    {
        _ = RuleFor(c => c.FirstName.Value).MaximumLength(100).OverridePropertyName("first_name");
        _ = RuleFor(c => c.LastName.Value).MaximumLength(100).OverridePropertyName("last_name");
        _ = RuleFor(c => c.CompanyName.Value).MaximumLength(200).OverridePropertyName("company_name");
        _ = RuleFor(c => c.Title.Value).MaximumLength(100).OverridePropertyName("title");
        _ = RuleFor(c => c.Email.Value).EmailAddress().MaximumLength(150).OverridePropertyName("email").When(c => c.Email.Value is not null);
        _ = RuleFor(c => c.Phone.Value).MaximumLength(50).OverridePropertyName("phone");
        _ = RuleFor(c => c.Website.Value).MaximumLength(255).OverridePropertyName("website");
        _ = RuleFor(c => c.Country.Value).Length(2).OverridePropertyName("country").When(c => c.Country.Value is not null);
        _ = RuleFor(c => c.Status.Value).Must(v => v is null || Allowed.Contains(v, StringComparer.Ordinal)).OverridePropertyName("status").WithMessage("The status is not valid.").When(c => c.Id is not null);
        _ = RuleFor(c => c.EstimatedBudget.Value).GreaterThanOrEqualTo(0m).OverridePropertyName("estimated_budget").When(c => c.EstimatedBudget.Value is not null);
        _ = RuleFor(c => c.EstimatedRevenue.Value).GreaterThanOrEqualTo(0m).OverridePropertyName("estimated_revenue").When(c => c.EstimatedRevenue.Value is not null);
        _ = RuleFor(c => c.CompanySize.Value).GreaterThanOrEqualTo(0).OverridePropertyName("company_size").When(c => c.CompanySize.Value is not null);
        _ = RuleFor(c => c.VatNumber.Value).MaximumLength(30).OverridePropertyName("vat_number");
        _ = RuleFor(c => c.Industry.Value).MaximumLength(100).OverridePropertyName("industry");
        _ = RuleFor(c => c.Region.Value).MaximumLength(100).OverridePropertyName("region");
        _ = RuleFor(c => c.ProductLine.Value).MaximumLength(100).OverridePropertyName("product_line");
    }
}
