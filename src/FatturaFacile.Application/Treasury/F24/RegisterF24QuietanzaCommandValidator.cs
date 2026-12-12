// <copyright file="RegisterF24QuietanzaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Validates <see cref="RegisterF24QuietanzaCommand"/>.</summary>
public sealed class RegisterF24QuietanzaCommandValidator : AbstractValidator<RegisterF24QuietanzaCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RegisterF24QuietanzaCommandValidator"/> class.</summary>
    /// <param name="time">The clock.</param>
    public RegisterF24QuietanzaCommandValidator(TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(time);
        this.Check((command, failures) =>
        {
            if (ContractRules.Filled(failures, "quietanza_date", command.QuietanzaDate, Presence.Required)
                && command.QuietanzaDate.Value > DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime))
            {
                ContractRules.Add(failures, "quietanza_date", "The quietanza date field must be a date before or equal to today.");
            }

            ContractRules.Text(failures, "quietanza_protocol", command.QuietanzaProtocol, Presence.Required, 40);
            ContractRules.Text(failures, "quietanza_bank_reference", command.QuietanzaBankReference, Presence.Optional, 60);
            if (command.Receipt is { } receipt)
            {
                TreasuryUploadRules.Check(failures, "receipt", receipt, "pdf", "xml");
            }
        });
    }
}
