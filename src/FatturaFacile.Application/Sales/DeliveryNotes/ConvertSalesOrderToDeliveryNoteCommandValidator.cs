// <copyright file="ConvertSalesOrderToDeliveryNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Validates <see cref="ConvertSalesOrderToDeliveryNoteCommand"/> with the rules of Laravel "ConvertToDeliveryNoteRequest"
/// (see <see cref="DeliveryNoteTransportRules"/>): every quantity is greater than zero with at most four decimals.
/// </summary>
public sealed class ConvertSalesOrderToDeliveryNoteCommandValidator : AbstractValidator<ConvertSalesOrderToDeliveryNoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConvertSalesOrderToDeliveryNoteCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouse repository.</param>
    public ConvertSalesOrderToDeliveryNoteCommandValidator(IRepository<Warehouse> warehouses)
    {
        _ = RuleFor(c => c.Transport.WarehouseId).MustBeTenantWarehouse(warehouses);
        _ = RuleFor(c => c.Lines).Custom(ValidateLines);
        _ = RuleFor(c => c.Transport).Custom(DeliveryNoteTransportRules.Validate);
    }

    private static void ValidateLines(IReadOnlyDictionary<string, decimal>? lines, ValidationContext<ConvertSalesOrderToDeliveryNoteCommand> context)
    {
        if (lines is null)
        {
            return;
        }

        foreach (var (key, quantity) in lines)
        {
            DeliveryNoteTransportRules.CheckQuantity(context, "lines." + key, quantity);
        }
    }
}
