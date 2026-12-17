// <copyright file="RecordInspectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Checks <see cref="RecordInspectionCommand"/>.</summary>
public sealed class RecordInspectionCommandValidator : AbstractValidator<RecordInspectionCommand>
{
    private const int MaxResults = 200;

    private const int MaxCount = 1_000_000;

    private static readonly string[] Points = ["receipt", "operation", "final"];

    /// <summary>Initializes a new instance of the <see cref="RecordInspectionCommandValidator"/> class.</summary>
    /// <param name="plans">The plans.</param>
    /// <param name="orders">The production orders.</param>
    public RecordInspectionCommandValidator(IRepository<ManufacturingQualityPlan> plans, IRepository<ManufacturingProductionOrder> orders)
    {
        this.Check(Fields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.QualityPlanId.Value is { } planId && await plans.GetByIdAsync(planId, cancellationToken).ConfigureAwait(false) is null)
            {
                MasterDataRules.Invalid(failures, "quality_plan_id");
            }

            if (command.ProductionOrderId.Value is { } orderId && await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false) is null)
            {
                MasterDataRules.Invalid(failures, "production_order_id");
            }
        });
    }

    private static void Fields(RecordInspectionCommand command, ICollection<ValidationFailure> failures)
    {
        _ = ContractRules.Filled(failures, "quality_plan_id", command.QualityPlanId, Presence.Required);
        ContractRules.OneOf(failures, "inspection_point", command.InspectionPoint, Presence.Required, Points);
        var operation = string.Equals(command.InspectionPoint.Value, "operation", StringComparison.Ordinal);
        var receipt = string.Equals(command.InspectionPoint.Value, "receipt", StringComparison.Ordinal);
        if ((receipt || operation) && command.ProductionOrderId.Value is null)
        {
            ContractRules.Add(failures, "production_order_id", "The production order id field is required.");
        }

        if (operation && command.ProductionOrderOperationId.Value is null)
        {
            ContractRules.Add(failures, "production_order_operation_id", "The production order operation id field is required.");
        }

        MasterDataRules.Range(failures, "sample_size", command.SampleSize, Presence.Optional, 1, MaxCount);
        MasterDataRules.Range(failures, "defect_count", command.DefectCount, Presence.Optional, 0, MaxCount);
        ContractRules.Amount(failures, "quantity_inspected", command.QuantityInspected, Presence.Optional, 0m, MasterDataRules.MaxAmount);
        ContractRules.Amount(failures, "quantity_rejected", command.QuantityRejected, Presence.Optional, 0m, MasterDataRules.MaxAmount);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 5000);
        Results(command.CharacteristicResults.Value, failures);
    }

    private static void Results(IReadOnlyList<InspectionResultInput>? rows, ICollection<ValidationFailure> failures)
    {
        if (rows is null)
        {
            return;
        }

        if (rows.Count > MaxResults || rows.Select(r => r.CharacteristicId.Value).Distinct().Take(rows.Count + 1).Count() != rows.Count)
        {
            MasterDataRules.Invalid(failures, "characteristic_results");
            return;
        }

        for (var index = 0; index < rows.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"characteristic_results.{index}.");
            _ = ContractRules.Filled(failures, prefix + "characteristic_id", rows[index].CharacteristicId, Presence.Required);
            ContractRules.Amount(failures, prefix + "measured_value", rows[index].MeasuredValue, Presence.Required, -MasterDataRules.MaxAmount, MasterDataRules.MaxAmount);
        }
    }
}
