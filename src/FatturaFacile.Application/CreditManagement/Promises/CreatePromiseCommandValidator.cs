// <copyright file="CreatePromiseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>Validates <see cref="CreatePromiseCommand"/> (Laravel "PromiseToPayRequest").</summary>
public sealed class CreatePromiseCommandValidator : AbstractValidator<CreatePromiseCommand>
{
    /// <summary>The highest amount that can be promised, paid or credited.</summary>
    public const decimal MaxAmount = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="CreatePromiseCommandValidator"/> class.</summary>
    public CreatePromiseCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "case_id", command.CaseId, Presence.Required);
            ContractRules.Amount(failures, "promised_amount", command.PromisedAmount, Presence.Required, 0m, MaxAmount, minExclusive: true);
            _ = ContractRules.Filled(failures, "promised_on", command.PromisedOn, Presence.Required);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
        });
    }
}
