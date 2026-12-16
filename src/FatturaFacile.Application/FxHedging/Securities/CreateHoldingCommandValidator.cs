// <copyright file="CreateHoldingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Validates <see cref="CreateHoldingCommand"/>.</summary>
public sealed class CreateHoldingCommandValidator : AbstractValidator<CreateHoldingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateHoldingCommandValidator"/> class.</summary>
    public CreateHoldingCommandValidator()
    {
        this.Check((command, failures) => HoldingRules.Check(failures, command, Presence.Required));
    }
}
