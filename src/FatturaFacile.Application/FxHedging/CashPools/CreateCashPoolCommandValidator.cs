// <copyright file="CreateCashPoolCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Validates <see cref="CreateCashPoolCommand"/>.</summary>
public sealed class CreateCashPoolCommandValidator : AbstractValidator<CreateCashPoolCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCashPoolCommandValidator"/> class.</summary>
    public CreateCashPoolCommandValidator()
    {
        this.Check((command, failures) => CashPoolRules.Check(failures, command, Presence.Required));
    }
}
