// <copyright file="SubmitF24CommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Validates <see cref="SubmitF24Command"/>.</summary>
public sealed class SubmitF24CommandValidator : AbstractValidator<SubmitF24Command>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitF24CommandValidator"/> class.</summary>
    public SubmitF24CommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reference", command.Reference, Presence.Optional, 60));
    }
}
