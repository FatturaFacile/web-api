// <copyright file="ReceiveSalesReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Validates <see cref="ReceiveSalesReturnCommand"/> with the rules of Laravel "ReceiveSalesReturnRequest".
/// </summary>
public sealed class ReceiveSalesReturnCommandValidator : AbstractValidator<ReceiveSalesReturnCommand>
{
    /// <summary>
    /// The maximum number of lines of a receipt.
    /// </summary>
    public const int MaxItems = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReceiveSalesReturnCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouse repository.</param>
    public ReceiveSalesReturnCommandValidator(IRepository<Warehouse> warehouses)
    {
        _ = RuleFor(c => c.WarehouseId.Value).MustBeTenantWarehouse(warehouses);

        _ = When(c => c.Items.Value is not null, () =>
        {
            _ = RuleFor(c => c.Items.Value)
                .Must(items => items!.Count <= MaxItems)
                .WithMessage("The items field must not have more than 500 items.")
                .OverridePropertyName("items");
            _ = RuleFor(c => c.Items.Value).Custom(ValidateItems);
        });
    }

    private static void ValidateItems(IReadOnlyList<ReceiveLineInput>? items, ValidationContext<ReceiveSalesReturnCommand> context)
    {
        var seen = new HashSet<Guid>();
        for (var index = 0; index < items!.Count; index++)
        {
            var key = "items." + index.ToString(CultureInfo.InvariantCulture);
            var item = items[index];
            if (item.Id is not { } id)
            {
                context.AddFailure(key + ".id", $"The {key}.id field is required.");
            }
            else if (!seen.Add(id))
            {
                context.AddFailure(key + ".id", $"The {key}.id field has a duplicate value.");
            }

            if (item.QuantityReceived is not { } received)
            {
                context.AddFailure(key + ".quantity_received", $"The {key}.quantity_received field is required.");
            }
            else if (received < 0)
            {
                context.AddFailure(key + ".quantity_received", $"The {key}.quantity_received field must be at least 0.");
            }
            else if (decimal.Round(received, 4, MidpointRounding.AwayFromZero) != received)
            {
                context.AddFailure(key + ".quantity_received", $"The {key}.quantity_received field must have 0-4 decimal places.");
            }

            if (item.Condition is not null && !SalesReturnConditions.IsValid(item.Condition))
            {
                context.AddFailure(key + ".condition", $"The selected {key}.condition is invalid.");
            }
        }
    }
}
