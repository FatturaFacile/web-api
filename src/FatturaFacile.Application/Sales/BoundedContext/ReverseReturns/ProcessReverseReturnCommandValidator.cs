// <copyright file="ProcessReverseReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.ReverseReturns;

/// <summary>
/// Validates <see cref="ProcessReverseReturnCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class ProcessReverseReturnCommandValidator : AbstractValidator<ProcessReverseReturnCommand>
{
    private static readonly string[] InventoryDispositionValues = ["restock_a", "b_stock_outlet", "supplier_claim", "scrap"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ProcessReverseReturnCommandValidator"/> class.
    /// </summary>
    public ProcessReverseReturnCommandValidator()
    {
        this.OptionalText(c => c.RmaNumber.Value, "rma_number", 40);
        this.RequiredText(c => c.ReturnReason.Value, "return_reason", 120);
        this.OptionalText(c => c.ReplacementShipmentRef.Value, "replacement_shipment_ref", 64);
        this.RequiredChoice(c => c.BStockGrade.Value, "b_stock_grade", BStockConditionGrades.Values);
        this.OptionalChoice(c => c.InventoryDisposition.Value, "inventory_disposition", InventoryDispositionValues);
        this.RequiredNumber(c => c.ReturnNetAmount.Value, "return_net_amount", min: 0m, max: null);
        this.OptionalNumber(c => c.VatRatePct.Value, "vat_rate_pct", min: 0m, max: 30m);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
    }
}
