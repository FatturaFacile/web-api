// <copyright file="AmendSddMandateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Validates <see cref="AmendSddMandateCommand"/>.</summary>
public sealed class AmendSddMandateCommandValidator : AbstractValidator<AmendSddMandateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AmendSddMandateCommandValidator"/> class.</summary>
    public AmendSddMandateCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "mandate_reference", command.MandateReference, Presence.Optional, 35);
            ContractRules.Text(failures, "debtor_name", command.DebtorName, Presence.Optional, 70);
            ContractRules.Text(failures, "debtor_iban", command.DebtorIban, Presence.Optional, 42);
            SddMandateFieldRules.Check(failures, command.MandateReference.Value, command.DebtorBic.Value, command.NoticeDays.Value);
        });
    }
}
