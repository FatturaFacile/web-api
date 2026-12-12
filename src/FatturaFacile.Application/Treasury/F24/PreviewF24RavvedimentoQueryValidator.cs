// <copyright file="PreviewF24RavvedimentoQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Validates <see cref="PreviewF24RavvedimentoQuery"/>.</summary>
public sealed class PreviewF24RavvedimentoQueryValidator : AbstractValidator<PreviewF24RavvedimentoQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewF24RavvedimentoQueryValidator"/> class.</summary>
    public PreviewF24RavvedimentoQueryValidator()
    {
        this.Check((query, failures) =>
        {
            ContractRules.OneOf(failures, "section", query.Section, Presence.Required, F24Sections.All);
            ContractRules.Text(failures, "tax_code", query.TaxCode, Presence.Required, 12);
            ContractRules.Text(failures, "installment", query.Installment, Presence.Optional, 8);
            ContractRules.Text(failures, "reference_year", query.ReferenceYear, Presence.Optional, 4);
            ContractRules.Amount(failures, "amount", query.Amount, Presence.Required, 0m, TreasuryRules.MaxAmount, minExclusive: true);
            _ = ContractRules.Filled(failures, "due_date", query.DueDate, Presence.Required);
            _ = ContractRules.Filled(failures, "payment_date", query.PaymentDate, Presence.Required);
            ContractRules.Amount(failures, "legal_interest_percent", query.LegalInterestPercent, Presence.Optional, 0m, 100m);
            if (query.DueDate.Value is { } due && query.PaymentDate.Value is { } paid && paid < due)
            {
                ContractRules.Add(failures, "payment_date", "The payment date field must be a date after or equal to due date.");
            }
        });
    }
}
