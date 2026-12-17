// <copyright file="NonconformityChanges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Writes the sent fields of a form on a non-conformity.</summary>
public static class NonconformityChanges
{
    /// <summary>Applies the form.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="form">The form.</param>
    /// <returns>The names of the fields that were sent.</returns>
    public static IReadOnlyList<string> Apply(QualityNonconformity record, NonconformityFields form)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(form);
        var sent = new List<string>();

        void Set<T>(string field, Optional<T> value, Action<T> write)
        {
            if (value.HasValue)
            {
                sent.Add(field);
                write(value.Value);
            }
        }

        Set("title", form.Title, v => record.Title = v!);
        Set("description", form.Description, v => record.Description = v);
        Set("severity", form.Severity, v => record.Severity = v ?? QualityVocabulary.Minor);
        Set("priority", form.Priority, v => record.Priority = v ?? QualityVocabulary.Medium);
        Set("department", form.Department, v => record.Department = v);
        Set("due_date", form.DueDate, v => record.DueDate = v);
        Set("owner_id", form.OwnerId, v => record.OwnerId = v);
        Set("contact_id", form.ContactId, v => record.ContactId = v);
        Set("product_id", form.ProductId, v => record.ProductId = v);
        Set("stock_lot_id", form.StockLotId, v => record.StockLotId = v);
        Set("lot_number", form.LotNumber, v => record.LotNumber = v);
        Set("purchase_order_id", form.PurchaseOrderId, v => record.PurchaseOrderId = v);
        Set("sales_order_id", form.SalesOrderId, v => record.SalesOrderId = v);
        Set("production_order_id", form.ProductionOrderId, v => record.ProductionOrderId = v);
        Set("inspection_plan_id", form.InspectionPlanId, v => record.InspectionPlanId = v);
        Set("containment_action", form.ContainmentAction, v => record.ContainmentAction = v);
        Set("containment_type", form.ContainmentType, v => record.ContainmentType = v);
        Set("affected_quantity", form.AffectedQuantity, v => record.AffectedQuantity = Round(v, 3));
        Set("blocked_quantity", form.BlockedQuantity, v => record.BlockedQuantity = Round(v, 3));
        Set("non_quality_cost", form.NonQualityCost, v => record.NonQualityCost = Round(v, 2));
        Set("cost_currency", form.CostCurrency, v => record.CostCurrency = v?.ToUpperInvariant());
        return sent;
    }

    private static decimal? Round(decimal? value, int decimals) =>
        value is { } number ? Math.Round(number, decimals, MidpointRounding.AwayFromZero) : null;
}
