// <copyright file="InventoryLandedCostRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FluentValidation.Results;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// The field rules of a landed cost body (the legacy "StoreLandedCostDocumentRequest").
/// </summary>
public static class InventoryLandedCostRules
{
    private const decimal MaxAmount = 999_999_999_999.99m;

    /// <summary>
    /// Checks the fields.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, IInventoryLandedCostBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        _ = ContractRules.Filled(failures, "document_date", body.DocumentDate, Presence.Required);
        ContractRules.OneOf(failures, "cost_type", body.CostType, Presence.Required, InventoryLandedCostStatuses.CostTypes);
        ContractRules.OneOf(failures, "allocation_key", body.AllocationKey, Presence.Required, InventoryLandedCostStatuses.AllocationKeys);
        ContractRules.Text(failures, "currency", body.Currency, Presence.Required, 3);
        if (body.Currency.Value is { Length: > 0 and not 3 })
        {
            ContractRules.Add(failures, "currency", "The currency field must be 3 characters.");
        }

        ContractRules.Amount(failures, "exchange_rate", body.ExchangeRate, Presence.Optional, min: 0m, max: null, minExclusive: true);
        ContractRules.Amount(failures, "total_amount", body.TotalAmount, Presence.Required, min: 0m, max: MaxAmount, minExclusive: true);
        if (body.TotalAmount.Value is { } amount && decimal.Round(amount, 2, MidpointRounding.AwayFromZero) != amount)
        {
            ContractRules.Add(failures, "total_amount", "The total amount field must have 0 to 2 decimal places.");
        }

        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, InventoryLandedCostDocument.NotesMaxLength);
        var hasReceipts = body.ReceiptIds.Value is { Count: > 0 };
        var hasOrders = body.PurchaseOrderIds.Value is { Count: > 0 };
        if (!hasReceipts && !hasOrders)
        {
            ContractRules.Add(failures, "receipt_ids", "The receipt ids field is required when purchase order ids is not present.");
            ContractRules.Add(failures, "purchase_order_ids", "The purchase order ids field is required when receipt ids is not present.");
        }

        CheckIds(failures, "receipt_ids", body.ReceiptIds.Value);
        CheckIds(failures, "purchase_order_ids", body.PurchaseOrderIds.Value);
    }

    private static void CheckIds(ICollection<ValidationFailure> failures, string field, IReadOnlyList<string>? ids)
    {
        if (ids is null)
        {
            return;
        }

        var label = field.Replace('_', ' ');
        for (var index = 0; index < ids.Count; index++)
        {
            var position = index.ToString(CultureInfo.InvariantCulture);
            if (!Guid.TryParse(ids[index], out _))
            {
                ContractRules.Add(failures, field + "." + position, "The " + label + "." + position + " field must be a valid UUID.");
            }
            else if (ids.Take(index).Any(previous => string.Equals(previous, ids[index], StringComparison.OrdinalIgnoreCase)))
            {
                ContractRules.Add(failures, field + "." + position, "The " + label + "." + position + " field has a duplicate value.");
            }
        }
    }
}
