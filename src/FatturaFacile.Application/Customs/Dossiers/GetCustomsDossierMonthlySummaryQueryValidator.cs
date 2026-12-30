// <copyright file="GetCustomsDossierMonthlySummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Validates <see cref="GetCustomsDossierMonthlySummaryQuery"/>.</summary>
public sealed class GetCustomsDossierMonthlySummaryQueryValidator : AbstractValidator<GetCustomsDossierMonthlySummaryQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCustomsDossierMonthlySummaryQueryValidator"/> class.</summary>
    public GetCustomsDossierMonthlySummaryQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.ContactId is null)
            {
                CustomsChecks.Required(context, "contact_id");
            }

            if (query.Year is null)
            {
                CustomsChecks.Required(context, "year");
            }

            if (query.Month is null)
            {
                CustomsChecks.Required(context, "month");
            }

            CustomsChecks.Range(context, "year", query.Year, 2000, 2100);
            CustomsChecks.Range(context, "month", query.Month, 1, 12);
        });
    }
}
