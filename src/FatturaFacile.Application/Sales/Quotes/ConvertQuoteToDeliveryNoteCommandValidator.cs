// <copyright file="ConvertQuoteToDeliveryNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Validates <see cref="ConvertQuoteToDeliveryNoteCommand"/> with the rules of Laravel "ConvertToDeliveryNoteRequest"
/// (see <see cref="DeliveryNoteTransportRules"/>).
/// </summary>
public sealed class ConvertQuoteToDeliveryNoteCommandValidator : AbstractValidator<ConvertQuoteToDeliveryNoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConvertQuoteToDeliveryNoteCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouse repository.</param>
    public ConvertQuoteToDeliveryNoteCommandValidator(IRepository<Warehouse> warehouses)
    {
        _ = RuleFor(c => c.Transport.WarehouseId).MustBeTenantWarehouse(warehouses);
        _ = RuleFor(c => c.Transport).Custom(Validate);
    }

    private static void Validate(QuoteDeliveryNoteRequest transport, ValidationContext<ConvertQuoteToDeliveryNoteCommand> context)
    {
        for (var index = 0; index < (transport.Lines?.Count ?? 0); index++)
        {
            DeliveryNoteTransportRules.CheckQuantity(context, "lines." + index.ToString(CultureInfo.InvariantCulture), transport.Lines![index]);
        }

        DeliveryNoteTransportRules.Validate(transport.ToTransport(), context);
    }
}
