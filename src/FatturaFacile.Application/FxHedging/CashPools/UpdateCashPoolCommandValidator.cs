// <copyright file="UpdateCashPoolCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Validates <see cref="UpdateCashPoolCommand"/>: a field that is sent must be filled.</summary>
public sealed class UpdateCashPoolCommandValidator : AbstractValidator<UpdateCashPoolCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCashPoolCommandValidator"/> class.</summary>
    public UpdateCashPoolCommandValidator()
    {
        this.Check((command, failures) => CashPoolRules.Check(failures, command, Presence.RequiredWhenSent));
    }
}
