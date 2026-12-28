// <copyright file="GetRecipientDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Domain.WithholdingRecipients;
using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="GetRecipientDashboardQuery"/>.</summary>
public sealed class GetRecipientDashboardQueryValidator : AbstractValidator<GetRecipientDashboardQuery>
{
    private static readonly string[] Flags = ["0", "1", "true", "false"];

    /// <summary>Initializes a new instance of the <see cref="GetRecipientDashboardQueryValidator"/> class.</summary>
    public GetRecipientDashboardQueryValidator()
    {
        _ = RuleFor(q => q).Custom(Validate);
    }

    private static void Validate(GetRecipientDashboardQuery query, ValidationContext<GetRecipientDashboardQuery> context)
    {
        TaxPaymentChecks.OneOf(context, "regime", query.Regime, RecipientRegimes.All);
        TaxPaymentChecks.OneOf(context, "jurisdiction", query.Jurisdiction, RecipientJurisdictions.All);
        TaxPaymentChecks.OneOf(context, "cu_causal", query.CuCausal, RecipientCuCausals.All);
        TaxPaymentChecks.Text(context, "search", query.Search, 100);
        RecipientChecks.Year(context, "year", query.Year);
        TaxPaymentChecks.OneOf(context, "only_alerts", query.OnlyAlerts, Flags);
    }
}
