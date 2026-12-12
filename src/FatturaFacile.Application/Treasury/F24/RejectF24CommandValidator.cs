// <copyright file="RejectF24CommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Validates <see cref="RejectF24Command"/>.</summary>
public sealed class RejectF24CommandValidator : AbstractValidator<RejectF24Command>
{
    /// <summary>Initializes a new instance of the <see cref="RejectF24CommandValidator"/> class.</summary>
    public RejectF24CommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 500));
    }
}
