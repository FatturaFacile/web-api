// <copyright file="UpdateCreditLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>Validates <see cref="UpdateCreditLineCommand"/>.</summary>
public sealed class UpdateCreditLineCommandValidator : AbstractValidator<UpdateCreditLineCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCreditLineCommandValidator"/> class.</summary>
    public UpdateCreditLineCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.CompanyBankAccountId.HasValue)
            {
                ContractRules.Add(failures, "company_bank_account_id", "The company bank account id field is prohibited.");
            }

            if (command.FacilityType.HasValue)
            {
                ContractRules.Add(failures, "facility_type", "The facility type field is prohibited.");
            }

            CreditLineRules.Check(failures, command, Presence.RequiredWhenSent);
        });
    }
}
