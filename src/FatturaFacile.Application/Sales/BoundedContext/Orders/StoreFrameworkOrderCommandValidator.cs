// <copyright file="StoreFrameworkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.Orders;

/// <summary>
/// Validates <see cref="StoreFrameworkOrderCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class StoreFrameworkOrderCommandValidator : AbstractValidator<StoreFrameworkOrderCommand>
{
    private static readonly string[] OrderKindValues = ["framework_agreement", "sales_order"];

    /// <summary>
    /// Initializes a new instance of the <see cref="StoreFrameworkOrderCommandValidator"/> class.
    /// </summary>
    public StoreFrameworkOrderCommandValidator()
    {
        this.RequiredChoice(c => c.OrderKind.Value, "order_kind", OrderKindValues);
        this.OptionalText(c => c.OrderNumber.Value, "order_number", 40);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.OptionalNumber(c => c.CeilingAmount.Value, "ceiling_amount", min: 0m, max: null);
        this.OptionalNumber(c => c.AtpQty.Value, "atp_qty", min: 0m, max: null);
        this.OptionalNumber(c => c.CtpQty.Value, "ctp_qty", min: 0m, max: null);
        this.OptionalNumber(c => c.RequestedQty.Value, "requested_qty", min: 0m, max: null);
        this.OptionalNumber(c => c.ShippedQty.Value, "shipped_qty", min: 0m, max: null);
        this.OptionalNumber(c => c.TotalAmount.Value, "total_amount", min: 0m, max: null);
    }
}
