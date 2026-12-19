// <copyright file="RecordApplicationConsentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="RecordApplicationConsentCommand"/>.</summary>
public sealed class RecordApplicationConsentCommandValidator : AbstractValidator<RecordApplicationConsentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordApplicationConsentCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public RecordApplicationConsentCommandValidator(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this.Check<RecordApplicationConsentCommand>((command, failures) =>
        {
            if (ContractRules.Filled(failures, "consent_until", command.ConsentUntil, Presence.Required) && command.ConsentUntil.Value!.Value <= DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime))
            {
                ContractRules.Add(failures, "consent_until", "The consent until field must be a date after today.");
            }
        });
    }
}
