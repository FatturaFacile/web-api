// <copyright file="StockSerialApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Applies the fields a client sent to a serial number: a field that was not sent stays as it is, one sent as null is cleared (the
/// lifecycle and compliance statuses cannot be cleared).
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class StockSerialApplier(ICurrentUserService currentUser, IDateTimeProvider clock)
{
    /// <summary>
    /// Applies the fields to a serial number.
    /// </summary>
    /// <param name="serial">The serial number.</param>
    /// <param name="fields">The fields the client sent.</param>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The warranty ends before it starts.</exception>
    public void Apply(StockSerialNumber serial, IStockSerialFields fields)
    {
        ArgumentNullException.ThrowIfNull(serial);
        ArgumentNullException.ThrowIfNull(fields);
        if (fields.LotId.HasValue)
        {
            serial.SetLot(fields.LotId.Value);
        }

        if (fields.Status.Value is { } status)
        {
            serial.SetStatus(status);
        }

        if (fields.ComplianceStatus.Value is { } compliance)
        {
            if (StockLot.BlockStatuses.Contains(compliance, StringComparer.Ordinal))
            {
                serial.Restrict(compliance, serial.BlockReason, currentUser.UserId, clock.UtcNow);
            }
            else
            {
                serial.ClearRestriction();
            }
        }

        if (fields.CurrentWarehouseId.HasValue)
        {
            serial.LocateIn(fields.CurrentWarehouseId.Value);
        }

        if (fields.CurrentWarehouseBinId.HasValue)
        {
            serial.SetBin(fields.CurrentWarehouseBinId.Value);
        }

        if (fields.WarrantyMonths.HasValue)
        {
            serial.SetWarrantyMonths(fields.WarrantyMonths.Value);
        }

        ApplyWarranty(serial, fields);
        if (fields.WarrantyTerms.HasValue)
        {
            serial.SetWarrantyTerms(fields.WarrantyTerms.Value);
        }

        if (fields.CustomerId.HasValue)
        {
            serial.SetCustomer(fields.CustomerId.Value);
        }

        if (fields.SalesDdtId.HasValue || fields.InvoiceId.HasValue)
        {
            serial.SetDocuments(
                fields.SalesDdtId.HasValue ? fields.SalesDdtId.Value : serial.SalesDeliveryNoteId,
                fields.InvoiceId.HasValue ? fields.InvoiceId.Value : serial.InvoiceId);
        }

        if (fields.Notes.HasValue)
        {
            serial.SetNotes(fields.Notes.Value);
        }
    }

    private static void ApplyWarranty(StockSerialNumber serial, IStockSerialFields fields)
    {
        if (!fields.WarrantyStartDate.HasValue && !fields.WarrantyEndDate.HasValue)
        {
            return;
        }

        var start = fields.WarrantyStartDate.HasValue ? fields.WarrantyStartDate.Value : serial.WarrantyStartDate;
        var end = fields.WarrantyEndDate.HasValue ? fields.WarrantyEndDate.Value : serial.WarrantyEndDate;
        if (start is { } from && end is null && !fields.WarrantyEndDate.HasValue)
        {
            end = from.AddMonths(serial.WarrantyMonths ?? StockSerialDtoBuilder.DefaultWarrantyMonths);
        }

        if (start is { } begin && end is { } finish && finish < begin)
        {
            throw InventorySerialErrors.WarrantyBeforeStart();
        }

        serial.SetWarranty(start, end);
    }
}
