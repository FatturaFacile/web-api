// <copyright file="RunLiquidationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Validates <see cref="RunLiquidationCommand"/>: the year and the quarter are required.</summary>
public sealed class RunLiquidationCommandValidator : AbstractValidator<RunLiquidationCommand>
{
    private const decimal MinYear = 2000m;
    private const decimal MaxYear = 2100m;
    private const decimal MinQuarter = 1m;
    private const decimal MaxQuarter = 4m;

    /// <summary>Initializes a new instance of the <see cref="RunLiquidationCommandValidator"/> class.</summary>
    public RunLiquidationCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Amount(failures, "year", Widen(command.Year), Presence.Required, MinYear, MaxYear);
            ContractRules.Amount(failures, "quarter", Widen(command.Quarter), Presence.Required, MinQuarter, MaxQuarter);
        });
    }

    private static Optional<decimal?> Widen(Optional<int?> value) =>
        value.HasValue ? new Optional<decimal?>(value.Value) : default;
}
