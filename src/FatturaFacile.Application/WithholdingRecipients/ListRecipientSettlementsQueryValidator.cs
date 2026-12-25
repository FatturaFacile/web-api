// <copyright file="ListRecipientSettlementsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Domain.WithholdingRecipients;
using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="ListRecipientSettlementsQuery"/>.</summary>
public sealed class ListRecipientSettlementsQueryValidator : AbstractValidator<ListRecipientSettlementsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRecipientSettlementsQueryValidator"/> class.</summary>
    public ListRecipientSettlementsQueryValidator()
    {
        _ = RuleFor(q => q).Custom(Validate);
    }

    private static void Validate(ListRecipientSettlementsQuery query, ValidationContext<ListRecipientSettlementsQuery> context)
    {
        TaxPaymentChecks.OneOf(context, "regime", query.Regime, RecipientRegimes.All);
        TaxPaymentChecks.OneOf(context, "jurisdiction", query.Jurisdiction, RecipientJurisdictions.All);
        RecipientChecks.Year(context, "tax_year", query.TaxYear);
        if (!string.IsNullOrEmpty(query.AccrualMonth)
            && !DateOnly.TryParseExact(query.AccrualMonth, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            context.AddFailure("accrual_month", "The accrual month field format is invalid.");
        }
    }
}
