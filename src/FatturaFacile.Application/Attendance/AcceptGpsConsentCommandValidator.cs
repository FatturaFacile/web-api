// <copyright file="AcceptGpsConsentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="AcceptGpsConsentCommand"/>.</summary>
public sealed class AcceptGpsConsentCommandValidator : AbstractValidator<AcceptGpsConsentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AcceptGpsConsentCommandValidator"/> class.</summary>
    public AcceptGpsConsentCommandValidator()
    {
        this.Check<AcceptGpsConsentCommand>((command, failures) =>
        {
            if (ContractRules.Filled(failures, "accepted", command.Accepted, Presence.Required) && command.Accepted.Value != true)
            {
                ContractRules.Add(failures, "accepted", "The accepted field must be accepted.");
            }
        });
    }
}
