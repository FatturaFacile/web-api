// <copyright file="ImportBomCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Validates <see cref="ImportBomCommand"/>.</summary>
public sealed class ImportBomCommandValidator : AbstractValidator<ImportBomCommand>
{
    private const int MaxRows = 2000;

    /// <summary>Initializes a new instance of the <see cref="ImportBomCommandValidator"/> class.</summary>
    public ImportBomCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "product_code", command.ProductCode, Presence.Required, 50);
            _ = ContractRules.Filled(failures, "dry_run", command.DryRun, Presence.Required);
            ContractRules.Text(failures, "name", command.Name, command.DryRun.Value == false ? Presence.Required : Presence.Optional, 200);
            if (command.Rows.Value is not { Count: > 0 and <= MaxRows } rows)
            {
                MasterDataRules.Invalid(failures, "rows");
                return;
            }

            for (var index = 0; index < rows.Count; index++)
            {
                var row = rows[index];
                var prefix = string.Create(CultureInfo.InvariantCulture, $"rows.{index}.");
                ContractRules.Text(failures, prefix + "item_code", row.ItemCode, Presence.Optional, 50);
                ContractRules.Text(failures, prefix + "quantity_per", row.QuantityPer, Presence.Optional, 30);
                ContractRules.Text(failures, prefix + "uom", row.Uom, Presence.Optional, 20);
                ContractRules.Amount(failures, prefix + "scrap_percentage", row.ScrapPercentage, Presence.Optional, 0m, 999m);
                ContractRules.Amount(failures, prefix + "yield_percentage", row.YieldPercentage, Presence.Optional, 0m, 100m, minExclusive: true);
                ContractRules.Amount(failures, prefix + "fixed_scrap_quantity", row.FixedScrapQuantity, Presence.Optional, 0m, MasterDataRules.MaxAmount);
                MasterDataRules.Range(failures, prefix + "operation_sequence", row.OperationSequence, Presence.Optional, 1, 99999);
                ContractRules.Text(failures, prefix + "notes", row.Notes, Presence.Optional, 1000);
            }
        });
    }
}
