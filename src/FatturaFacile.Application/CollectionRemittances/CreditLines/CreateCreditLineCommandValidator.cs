// <copyright file="CreateCreditLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FluentValidation;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>Validates <see cref="CreateCreditLineCommand"/>.</summary>
public sealed class CreateCreditLineCommandValidator : AbstractValidator<CreateCreditLineCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCreditLineCommandValidator"/> class.</summary>
    public CreateCreditLineCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "company_bank_account_id", command.CompanyBankAccountId, Presence.Required);
            ContractRules.OneOf(failures, "facility_type", command.FacilityType, Presence.Required, CreditFacilityTypes.All);
            CreditLineRules.Check(failures, command, Presence.Required);
        });
    }
}
