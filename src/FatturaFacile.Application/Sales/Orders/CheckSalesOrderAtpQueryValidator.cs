// <copyright file="CheckSalesOrderAtpQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Validates <see cref="CheckSalesOrderAtpQuery"/> with the rules of Laravel "AtpCheckRequest": 1 to 200 lines, each with a
/// product of the tenant and a quantity greater than zero, and optional warehouses of the tenant.
/// </summary>
public sealed class CheckSalesOrderAtpQueryValidator : AbstractValidator<CheckSalesOrderAtpQuery>
{
    private readonly IProductLookup _products;
    private readonly IRepository<Warehouse> _warehouses;

    /// <summary>
    /// Initializes a new instance of the <see cref="CheckSalesOrderAtpQueryValidator"/> class.
    /// </summary>
    /// <param name="products">The product lookup.</param>
    /// <param name="warehouses">The warehouse repository.</param>
    public CheckSalesOrderAtpQueryValidator(IProductLookup products, IRepository<Warehouse> warehouses)
    {
        _products = products;
        _warehouses = warehouses;

        _ = RuleFor(q => q.Lines)
            .NotNull()
            .WithMessage("The lines field is required.")
            .OverridePropertyName("lines");
        _ = RuleFor(q => q.Lines)
            .Must(lines => lines!.Count > 0)
            .WithMessage("The lines field must have at least 1 items.")
            .When(q => q.Lines is not null)
            .OverridePropertyName("lines");
        _ = RuleFor(q => q.Lines)
            .Must(lines => lines!.Count <= AtpWireValues.MaxLines)
            .WithMessage($"The lines field must not have more than {AtpWireValues.MaxLines.ToString(CultureInfo.InvariantCulture)} items.")
            .When(q => q.Lines is not null)
            .OverridePropertyName("lines");
        _ = RuleFor(q => q.WarehouseId).MustBeTenantWarehouse(warehouses);
        _ = When(q => q.Lines is { Count: > 0 }, () =>
            RuleFor(q => q.Lines).CustomAsync(ValidateLinesAsync));
    }

    private async Task ValidateLinesAsync(IReadOnlyList<AtpCheckLineInput>? lines, ValidationContext<CheckSalesOrderAtpQuery> context, CancellationToken cancellationToken)
    {
        for (var index = 0; index < lines!.Count; index++)
        {
            var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
            var line = lines[index];
            if (line.ProductId is not { } productId)
            {
                context.AddFailure(key + ".product_id", $"The {key}.product_id field is required.");
            }
            else if (!await _products.ExistsAsync(productId, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key + ".product_id", $"The selected {key}.product_id is invalid.");
            }

            if (line.Quantity is not { } quantity)
            {
                context.AddFailure(key + ".quantity", $"The {key}.quantity field is required.");
            }
            else if (quantity <= 0m)
            {
                context.AddFailure(key + ".quantity", $"The {key}.quantity field must be greater than 0.");
            }

            if (line.WarehouseId is { } warehouseId && !await _warehouses.AnyAsync(w => w.Id == warehouseId, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key + ".warehouse_id", $"The selected {key}.warehouse_id is invalid.");
            }
        }
    }
}
