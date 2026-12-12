// <copyright file="SetCastellettoCeilingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Validates <see cref="SetCastellettoCeilingCommand"/>.</summary>
public sealed class SetCastellettoCeilingCommandValidator : AbstractValidator<SetCastellettoCeilingCommand>
{
    private const decimal MaxCeiling = 9_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="SetCastellettoCeilingCommandValidator"/> class.</summary>
    public SetCastellettoCeilingCommandValidator()
    {
        this.Check((command, failures) =>
            ContractRules.Amount(failures, "fido_castelletto_sbf_sconto", command.Ceiling, Presence.Required, 0m, MaxCeiling));
    }
}
