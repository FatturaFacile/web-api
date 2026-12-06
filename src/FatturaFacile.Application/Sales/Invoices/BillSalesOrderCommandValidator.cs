// <copyright file="BillSalesOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Validates <see cref="BillSalesOrderCommand"/>: the overrides and the shape of the partial lines (their relation to the order is
/// checked when the order is invoiced).
/// </summary>
public sealed class BillSalesOrderCommandValidator : AbstractValidator<BillSalesOrderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BillSalesOrderCommandValidator"/> class.
    /// </summary>
    public BillSalesOrderCommandValidator()
    {
        this.AddOverrideRules(c => c.Overrides);
        _ = RuleFor(c => c.Lines.Value)
            .Must(lines => lines!.Count > 0)
            .WithMessage("The lines field must have at least 1 items.")
            .When(c => c.Lines.Value is not null)
            .OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines.Value)
            .Custom(CheckLines)
            .When(c => c.Lines.Value is not null);
    }

    private static void CheckLines(IReadOnlyList<RequestedOrderLine>? lines, ValidationContext<BillSalesOrderCommand> context)
    {
        for (var index = 0; index < lines!.Count; index++)
        {
            var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
            if (lines[index].SalesOrderItemId is null)
            {
                context.AddFailure(key + ".sales_order_item_id", "The lines." + index.ToString(CultureInfo.InvariantCulture) + ".sales order item id field is required.");
            }

            if (lines[index].Quantity is null)
            {
                context.AddFailure(key + ".quantity", "The lines." + index.ToString(CultureInfo.InvariantCulture) + ".quantity field is required.");
            }
            else if (lines[index].Quantity <= 0m)
            {
                context.AddFailure(key + ".quantity", "The lines." + index.ToString(CultureInfo.InvariantCulture) + ".quantity field must be greater than 0.");
            }
        }
    }
}
