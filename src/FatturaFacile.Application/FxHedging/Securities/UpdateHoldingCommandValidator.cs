// <copyright file="UpdateHoldingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Validates <see cref="UpdateHoldingCommand"/>: a field that is sent must be filled.</summary>
public sealed class UpdateHoldingCommandValidator : AbstractValidator<UpdateHoldingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateHoldingCommandValidator"/> class.</summary>
    public UpdateHoldingCommandValidator()
    {
        this.Check((command, failures) => HoldingRules.Check(failures, command, Presence.RequiredWhenSent));
    }
}
