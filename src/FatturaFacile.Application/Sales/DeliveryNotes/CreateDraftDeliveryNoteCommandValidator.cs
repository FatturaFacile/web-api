// <copyright file="CreateDraftDeliveryNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Validates <see cref="CreateDraftDeliveryNoteCommand"/> (Laravel "CreateDeliveryNoteRequest").
/// </summary>
public sealed class CreateDraftDeliveryNoteCommandValidator : AbstractValidator<CreateDraftDeliveryNoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateDraftDeliveryNoteCommandValidator"/> class.
    /// </summary>
    /// <param name="orders">The order repository (tenant scoped).</param>
    /// <param name="warehouses">The warehouse repository (tenant scoped).</param>
    public CreateDraftDeliveryNoteCommandValidator(IRepository<SalesOrder> orders, IRepository<Warehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(orders);
        _ = RuleFor(c => c.SalesOrderId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The sales order id field is required.")
            .MustAsync(async (id, cancellationToken) => await orders.AnyAsync(o => o.Id == id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected sales order id is invalid.")
            .OverridePropertyName("sales_order_id");
        _ = RuleFor(c => c.Transport.WarehouseId).MustBeTenantWarehouse(warehouses);
        _ = RuleFor(c => c.Items)
            .NotEmpty()
            .WithMessage("The items field is required.")
            .OverridePropertyName("items");
        _ = RuleFor(c => c.Items).Custom(ValidateItems).When(c => c.Items is { Count: > 0 });
        _ = RuleFor(c => c.Transport).Custom(DeliveryNoteTransportRules.Validate);
    }

    private static void ValidateItems(IReadOnlyList<DraftDeliveryNoteLine>? items, ValidationContext<CreateDraftDeliveryNoteCommand> context)
    {
        for (var index = 0; index < items!.Count; index++)
        {
            var key = "items." + index.ToString(CultureInfo.InvariantCulture);
            var item = items[index];
            if (item.SalesOrderItemId is null)
            {
                context.AddFailure(key + ".sales_order_item_id", "The items." + index.ToString(CultureInfo.InvariantCulture) + ".sales order item id field is required.");
            }

            if (item.Quantity is not { } quantity)
            {
                context.AddFailure(key + ".quantity", "The items." + index.ToString(CultureInfo.InvariantCulture) + ".quantity field is required.");
                continue;
            }

            DeliveryNoteTransportRules.CheckQuantity(context, key + ".quantity", quantity);
        }
    }
}
