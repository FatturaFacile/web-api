// <copyright file="ItemRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>The rules of the item forms.</summary>
public static class ItemRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the item is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, ItemFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        var kept = creating ? Presence.Optional : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "name", body.Name, required, 200);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, 5000);
        ContractRules.OneOf(failures, "item_type", body.ItemType, required, ManufacturingVocabulary.ItemTypes);
        ContractRules.OneOf(failures, "procurement_type", body.ProcurementType, Presence.Optional, ManufacturingVocabulary.ProcurementTypes);
        ContractRules.Text(failures, "uom", body.Uom, kept, 20);
        ContractRules.Amount(failures, "standard_cost", body.StandardCost, kept, 0m, MasterDataRules.MaxAmount);
        ContractRules.Amount(failures, "safety_stock", body.SafetyStock, kept, 0m, MasterDataRules.MaxAmount);
        ContractRules.Amount(failures, "min_lot_size", body.MinLotSize, kept, 0m, MasterDataRules.MaxAmount);
        ContractRules.Amount(failures, "max_lot_size", body.MaxLotSize, Presence.Optional, 0m, MasterDataRules.MaxAmount, minExclusive: true);
        ContractRules.Amount(failures, "lot_size_multiple", body.LotSizeMultiple, Presence.Optional, 0m, MasterDataRules.MaxAmount);
        MasterDataRules.Range(failures, "lead_time_days", body.LeadTimeDays, kept, 0, 3650);
        ContractRules.OneOf(failures, "origin_status", body.OriginStatus, kept, ManufacturingVocabulary.OriginStatuses);
        ContractRules.Amount(failures, "exw_price", body.ExwPrice, kept, 0m, MasterDataRules.MaxAmount);
        if (body.MaxLotSize.Value < body.MinLotSize.Value)
        {
            ContractRules.Add(failures, "max_lot_size", "The max lot size field must be greater than or equal to min lot size.");
        }
    }

    /// <summary>Writes the sent fields on an item.</summary>
    /// <param name="item">The item.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(ManufacturingItem item, ItemFields body)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(body);
        item.Name = body.Name.Or(item.Name) ?? item.Name;
        item.Description = body.Description.Or(item.Description);
        item.ItemType = body.ItemType.Or(item.ItemType) ?? item.ItemType;
        item.ProcurementType = body.ProcurementType.Or(item.ProcurementType);
        item.DefaultWarehouseId = body.DefaultWarehouseId.Or(item.DefaultWarehouseId);
        item.Uom = body.Uom.Or(item.Uom) ?? item.Uom;
        item.StandardCost = MasterDataRules.Round(body.StandardCost.Or(item.StandardCost) ?? item.StandardCost);
        item.SafetyStock = MasterDataRules.Round(body.SafetyStock.Or(item.SafetyStock) ?? item.SafetyStock);
        item.MinLotSize = MasterDataRules.Round(body.MinLotSize.Or(item.MinLotSize) ?? item.MinLotSize);
        item.MaxLotSize = body.MaxLotSize.Or(item.MaxLotSize);
        item.LotSizeMultiple = body.LotSizeMultiple.Or(item.LotSizeMultiple);
        item.LeadTimeDays = body.LeadTimeDays.Or(item.LeadTimeDays) ?? item.LeadTimeDays;
        item.OriginStatus = body.OriginStatus.Or(item.OriginStatus) ?? item.OriginStatus;
        item.ExwPrice = MasterDataRules.Round(body.ExwPrice.Or(item.ExwPrice) ?? item.ExwPrice);
        item.IsActive = body.IsActive.Or(item.IsActive) ?? item.IsActive;
    }
}
