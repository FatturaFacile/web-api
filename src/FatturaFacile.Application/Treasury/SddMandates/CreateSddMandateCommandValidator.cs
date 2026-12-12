// <copyright file="CreateSddMandateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Validates <see cref="CreateSddMandateCommand"/>.</summary>
public sealed class CreateSddMandateCommandValidator : AbstractValidator<CreateSddMandateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateSddMandateCommandValidator"/> class.</summary>
    /// <param name="time">The clock.</param>
    public CreateSddMandateCommandValidator(TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(time);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "customer_id", command.CustomerId, Presence.Required);
            ContractRules.Text(failures, "mandate_reference", command.MandateReference, Presence.Required, 35);
            ContractRules.OneOf(failures, "scheme", command.Scheme, Presence.Required, SddSchemes.All);
            ContractRules.OneOf(failures, "sequence_mode", command.SequenceMode, Presence.Optional, SddSequenceModes.All);
            if (ContractRules.Filled(failures, "signature_date", command.SignatureDate, Presence.Required)
                && command.SignatureDate.Value > DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime))
            {
                ContractRules.Add(failures, "signature_date", "The signature date field must be a date before or equal to today.");
            }

            if (command.ValidUntil.Value <= command.SignatureDate.Value)
            {
                ContractRules.Add(failures, "valid_until", "The valid until field must be a date after signature date.");
            }

            ContractRules.Text(failures, "debtor_name", command.DebtorName, Presence.Required, 70);
            ContractRules.Text(failures, "debtor_iban", command.DebtorIban, Presence.Required, 42);
            ContractRules.Text(failures, "creditor_identifier", command.CreditorIdentifier, Presence.Optional, 35);
            SddMandateFieldRules.Check(failures, command.MandateReference.Value, command.DebtorBic.Value, command.NoticeDays.Value);
        });
    }
}
