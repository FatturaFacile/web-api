// <copyright file="CreateAdvanceReplacementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.Rmas;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Handles <see cref="CreateAdvanceReplacementCommand"/> (Laravel "AdvanceReplacementService::create"): the replacement ships at once
/// through the stock ledger, the defective unit is expected back within the SLA window and a refurbished item shipped is no longer
/// available.
/// </summary>
/// <param name="settings">The returns settings.</param>
/// <param name="contacts">The customers.</param>
/// <param name="products">The products.</param>
/// <param name="refurbishedItems">The refurbished items.</param>
/// <param name="replacements">The advance replacements.</param>
/// <param name="numbering">The replacement numbers.</param>
/// <param name="booker">The stock bookings of the returns.</param>
/// <param name="reader">The advance replacement reader.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateAdvanceReplacementCommandHandler(
    ReturnsSettingsProvider settings,
    IRepository<Contact> contacts,
    IRepository<CatalogProduct> products,
    IRepository<RefurbishedItem> refurbishedItems,
    IRepository<AdvanceReplacement> replacements,
    AdvanceReplacementNumbering numbering,
    RmaStockBooker booker,
    AdvanceReplacementReader reader,
    ITenantCalendar calendar,
    ITenantProvider tenants,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateAdvanceReplacementCommand, AdvanceReplacementDto>
{
    /// <summary>The type of document the stock movements of a shipment are booked for.</summary>
    public const string OriginType = "returns_advance_replacement";

    /// <summary>The name of the document type of the events of an advance replacement.</summary>
    public const string EventType = "advance_replacement";

    /// <inheritdoc/>
    public Task<AdvanceReplacementDto> Handle(CreateAdvanceReplacementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Round(decimal value, int digits) => Math.Round(value, digits, MidpointRounding.AwayFromZero);

    private async Task<AdvanceReplacementDto> HandleCoreAsync(CreateAdvanceReplacementCommand command, CancellationToken cancellationToken)
    {
        var setting = await settings.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var contactId = command.ContactId.Value!.Value;
        if (!await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.UnknownCustomer();
        }

        var faultyId = command.FaultyProductId.Value!.Value;
        _ = await products.GetByIdAsync(faultyId, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.FaultyProductUnknown();
        var replacementId = command.ReplacementProductId.Value ?? faultyId;
        var replacementProduct = await products.GetByIdAsync(replacementId, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.ReplacementProductUnknown();

        var refurbishedId = command.RefurbishedItemId.Value;
        if (refurbishedId is { } itemId && !await refurbishedItems.AnyAsync(i => i.Id == itemId, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.RefurbishedUnknown();
        }

        var quantity = Round(command.Quantity.Value ?? 1m, 4);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var shippedOn = command.ShippedOn.Value ?? today;
        var slaDays = command.SlaDays.Value ?? setting.AdvanceReplacementSlaDays;
        var number = await numbering.NextAsync(cancellationToken).ConfigureAwait(false);
        var warehouseId = await booker.WarehouseAsync(command.WarehouseId.Value, cancellationToken).ConfigureAwait(false);
        var penalty = Round(command.PenaltyAmount.Value ?? (quantity * replacementProduct.SalePrice), 2);

        var replacement = new AdvanceReplacement(contactId, number, faultyId, replacementId, shippedOn, slaDays);
        replacement.AssignTenant(tenants.TenantId);
        replacement.SetSources(command.CustomerReturnId.Value, command.RmaId.Value, command.OriginalInvoiceId.Value);
        replacement.Describe(
            command.FaultySerialNumber.Value,
            command.ReplacementSerialNumber.Value,
            command.ReplacementUnitType.Value ?? ReplacementUnitTypes.New,
            refurbishedId,
            quantity);
        replacement.SetPenalty(penalty, command.Currency.Value ?? AdvanceReplacement.DefaultCurrency, command.Notes.Value);
        await replacements.AddAsync(replacement, cancellationToken).ConfigureAwait(false);

        var movementId = await booker.IssueForAsync(replacementId, quantity, warehouseId, OriginType, replacement.Id, "Advance replacement (Cross-Shipping) " + number, cancellationToken).ConfigureAwait(false);
        replacement.RecordShipment(warehouseId, movementId);

        if (refurbishedId is { } shippedItem)
        {
            var item = await refurbishedItems.GetByIdAsync(shippedItem, cancellationToken).ConfigureAwait(false);
            item!.SetAvailable(isAvailable: false);
            refurbishedItems.Update(item);
        }

        await events.RecordAsync(
            EventType,
            replacement.Id,
            "advance_replacement_created",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["unit_type"] = replacement.ReplacementUnitType, ["sla_days"] = slaDays, ["return_due_on"] = replacement.ReturnDueOn.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(replacement, cancellationToken).ConfigureAwait(false);
    }
}
