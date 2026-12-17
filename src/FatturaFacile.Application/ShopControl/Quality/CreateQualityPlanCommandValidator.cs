// <copyright file="CreateQualityPlanCommandValidator.cs" company="Fattura Facile">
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

/// <summary>Checks <see cref="CreateQualityPlanCommand"/>.</summary>
public sealed class CreateQualityPlanCommandValidator : AbstractValidator<CreateQualityPlanCommand>
{
    private const int MaxCharacteristics = 200;

    private static readonly string[] Types = ["receipt", "in_process", "final"];

    /// <summary>Initializes a new instance of the <see cref="CreateQualityPlanCommandValidator"/> class.</summary>
    /// <param name="plans">The plans.</param>
    /// <param name="items">The items.</param>
    public CreateQualityPlanCommandValidator(IRepository<ManufacturingQualityPlan> plans, IRepository<ManufacturingItem> items)
    {
        this.Check(Fields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.PlanCode.Value is { } code && await plans.AnyAsync(p => p.PlanCode == code, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "plan_code", "The plan code has already been taken.");
            }

            if (command.MfgItemId.Value is { } id && await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is null)
            {
                MasterDataRules.Invalid(failures, "mfg_item_id");
            }
        });
    }

    private static void Fields(CreateQualityPlanCommand command, ICollection<ValidationFailure> failures)
    {
        ContractRules.Text(failures, "plan_code", command.PlanCode, Presence.Required, 50);
        ContractRules.Text(failures, "name", command.Name, Presence.Required, 200);
        ContractRules.OneOf(failures, "inspection_type", command.InspectionType, Presence.Required, Types);
        ContractRules.Text(failures, "description", command.Description, Presence.Optional, 5000);
        MasterDataRules.Range(failures, "acceptance_defect_limit", command.AcceptanceDefectLimit, Presence.Optional, 0, 100000);
        Characteristics(command.Characteristics.Value, failures);
    }

    private static void Characteristics(IReadOnlyList<QualityCharacteristicInput>? rows, ICollection<ValidationFailure> failures)
    {
        if (rows is null)
        {
            return;
        }

        if (rows.Count > MaxCharacteristics)
        {
            MasterDataRules.Invalid(failures, "characteristics");
            return;
        }

        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"characteristics.{index}.");
            ContractRules.Text(failures, prefix + "characteristic_name", row.CharacteristicName, Presence.Required, 100);
            ContractRules.Amount(failures, prefix + "target_value", row.TargetValue, Presence.Optional, -MasterDataRules.MaxAmount, MasterDataRules.MaxAmount);
            ContractRules.Amount(failures, prefix + "min_tolerance", row.MinTolerance, Presence.Optional, -MasterDataRules.MaxAmount, MasterDataRules.MaxAmount);
            ContractRules.Amount(failures, prefix + "max_tolerance", row.MaxTolerance, Presence.Optional, -MasterDataRules.MaxAmount, MasterDataRules.MaxAmount);
            ContractRules.Text(failures, prefix + "uom", row.Uom, Presence.Optional, 20);
            ContractRules.Text(failures, prefix + "inspection_method", row.InspectionMethod, Presence.Optional, 100);
            if (row.MinTolerance.Value is { } low && row.MaxTolerance.Value is { } high && high < low)
            {
                ContractRules.Add(failures, prefix + "max_tolerance", "The upper tolerance must not be below the lower one.");
            }
        }
    }
}
