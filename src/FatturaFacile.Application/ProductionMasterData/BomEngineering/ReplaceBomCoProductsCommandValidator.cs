// <copyright file="ReplaceBomCoProductsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Validates <see cref="ReplaceBomCoProductsCommand"/>.</summary>
public sealed class ReplaceBomCoProductsCommandValidator : AbstractValidator<ReplaceBomCoProductsCommand>
{
    private const int MaxOutputs = 20;

    private static readonly string[] Types = [ManufacturingBomCoProduct.CoProduct, ManufacturingBomCoProduct.ByProduct];

    /// <summary>Initializes a new instance of the <see cref="ReplaceBomCoProductsCommandValidator"/> class.</summary>
    /// <param name="items">The items.</param>
    public ReplaceBomCoProductsCommandValidator(IRepository<ManufacturingItem> items)
    {
        this.Check((command, failures) =>
        {
            if (command.CoProducts.Value is not { Count: <= MaxOutputs } lines)
            {
                MasterDataRules.Invalid(failures, "co_products");
                return;
            }

            var seen = new HashSet<Guid>();
            for (var index = 0; index < lines.Count; index++)
            {
                var line = lines[index];
                var prefix = string.Create(CultureInfo.InvariantCulture, $"co_products.{index}.");
                if (ContractRules.Filled(failures, prefix + "product_item_id", line.ProductItemId, Presence.Required) && !seen.Add(line.ProductItemId.Value!.Value))
                {
                    ContractRules.Add(failures, prefix + "product_item_id", "The product item id field has a duplicate value.");
                }

                ContractRules.OneOf(failures, prefix + "product_type", line.ProductType, Presence.Optional, Types);
                ContractRules.Amount(failures, prefix + "output_ratio_qty", line.OutputRatioQty, Presence.Required, 0m, MasterDataRules.MaxAmount, minExclusive: true);
                ContractRules.Amount(failures, prefix + "cost_allocation_percentage", line.CostAllocationPercentage, Presence.Required, 0m, 100m);
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            var lines = command.CoProducts.Value ?? [];
            var wanted = lines.Select(l => l.ProductItemId.Value ?? Guid.Empty).ToList();
            var found = (await items.ListAsync(i => wanted.Contains(i.Id), cancellationToken).ConfigureAwait(false)).Select(i => i.Id).ToHashSet();
            for (var index = 0; index < lines.Count; index++)
            {
                if (lines[index].ProductItemId.Value is { } id && !found.Contains(id))
                {
                    MasterDataRules.Invalid(failures, string.Create(CultureInfo.InvariantCulture, $"co_products.{index}.product_item_id"));
                }
            }
        });
    }
}
