// <copyright file="GenerateSlottingRecommendationsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// Validates <see cref="GenerateSlottingRecommendationsCommand"/> (the inline rules of the Laravel "SlottingActionController::generate").
/// </summary>
public sealed class GenerateSlottingRecommendationsCommandValidator : AbstractValidator<GenerateSlottingRecommendationsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateSlottingRecommendationsCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public GenerateSlottingRecommendationsCommandValidator(SlottingRecommendationLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Required);
            WmsRules.WholeNumberRange(
                failures,
                "period_days",
                command.PeriodDays,
                Presence.Optional,
                (GenerateSlottingRecommendationsCommand.MinPeriodDays, GenerateSlottingRecommendationsCommand.MaxPeriodDays));
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckWarehouseAsync(failures, command.WarehouseId, cancellationToken));
    }
}
