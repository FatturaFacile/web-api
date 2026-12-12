// <copyright file="PushScaleReadingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Validates <see cref="PushScaleReadingCommand"/>.
/// </summary>
public sealed class PushScaleReadingCommandValidator : AbstractValidator<PushScaleReadingCommand>
{
    private const decimal MaxWeight = 99_999m;

    /// <summary>
    /// Initializes a new instance of the <see cref="PushScaleReadingCommandValidator"/> class.
    /// </summary>
    public PushScaleReadingCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Amount(failures, "weight_kg", command.WeightKg, Presence.Required, 0m, MaxWeight, minExclusive: true));
    }
}
