// <copyright file="StockLotApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Applies the fields a client sent to a stock lot, with the defaults the legacy API gives to a new lot.
/// </summary>
public static class StockLotApplier
{
    /// <summary>
    /// Fills a new lot: the company and product of its item, the "raw_material" level, today as reception date, the expiration
    /// date from the shelf life of the item and the removal alert date from its alert lead days.
    /// </summary>
    /// <param name="lot">The new lot.</param>
    /// <param name="item">The stock item of the lot.</param>
    /// <param name="fields">The fields the client sent.</param>
    /// <param name="today">Today.</param>
    public static void ApplyNew(StockLot lot, StockItem item, IStockLotFields fields, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(lot);
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(fields);
        lot.AssignCompany(item.CompanyId);
        var received = fields.ReceivedAt.Value ?? today;
        var manufacturing = fields.ManufacturingDate.Value;
        var production = fields.ProductionDate.Value;
        var expiration = fields.ExpirationDate.Value;
        if (expiration is null && item.ShelfLifeDays is { } shelfLife)
        {
            expiration = (manufacturing ?? production ?? received).AddDays(shelfLife);
        }

        var removalAlert = fields.RemovalAlertDate.Value;
        if (removalAlert is null && item.AlertLeadDays is { } lead)
        {
            var best = fields.BestBeforeDate.Value;
            var governing = string.Equals(item.ExpiryBasis, "best_before_date", StringComparison.Ordinal) ? best ?? expiration : expiration ?? best;
            removalAlert = governing?.AddDays(-lead);
        }

        lot.SetOrigin(fields.ProductId.Value ?? item.ProductId, fields.SupplierId.Value, fields.LotLevel.Value ?? StockLot.LevelRawMaterial, fields.SerialOrSscc.Value);
        lot.SetDates(fields.SupplierLotNumber.Value, manufacturing, expiration, fields.BestBeforeDate.Value, received.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));
        lot.SetProductionDates(manufacturing, production, removalAlert);
        lot.SetCertification(
            fields.CertificationScheme.Value,
            fields.CertificationReference.Value,
            fields.CertificationDate.Value,
            fields.CoaReference.Value,
            fields.BlockReason.Value,
            fields.Notes.Value);
        lot.Classify(fields.IsQuarantined.Value, fields.ComplianceStatus.Value);
    }

    /// <summary>
    /// Changes an existing lot: only the fields the client sent change.
    /// </summary>
    /// <param name="lot">The lot.</param>
    /// <param name="fields">The fields the client sent.</param>
    public static void ApplyChanges(StockLot lot, IStockLotFields fields)
    {
        ArgumentNullException.ThrowIfNull(lot);
        ArgumentNullException.ThrowIfNull(fields);
        if (fields.LotNumber.HasValue && fields.LotNumber.Value is { } number)
        {
            lot.Renumber(number);
        }

        lot.SetOrigin(
            fields.ProductId.HasValue ? fields.ProductId.Value : lot.ProductId,
            fields.SupplierId.HasValue ? fields.SupplierId.Value : lot.SupplierId,
            fields.LotLevel.Or(lot.LotLevel) ?? lot.LotLevel,
            fields.SerialOrSscc.HasValue ? fields.SerialOrSscc.Value : lot.SerialOrSscc);
        lot.SetDates(
            fields.SupplierLotNumber.HasValue ? fields.SupplierLotNumber.Value : lot.SupplierLotNumber,
            lot.ManufacturingDate,
            fields.ExpirationDate.HasValue ? fields.ExpirationDate.Value : lot.ExpirationDate,
            fields.BestBeforeDate.HasValue ? fields.BestBeforeDate.Value : lot.BestBeforeDate,
            fields.ReceivedAt.HasValue ? fields.ReceivedAt.Value?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) : lot.ReceivedAt);
        lot.SetProductionDates(
            fields.ManufacturingDate.HasValue ? fields.ManufacturingDate.Value : lot.ManufacturingDate,
            fields.ProductionDate.HasValue ? fields.ProductionDate.Value : lot.ProductionDate,
            fields.RemovalAlertDate.HasValue ? fields.RemovalAlertDate.Value : lot.RemovalAlertDate);
        lot.SetCertification(
            fields.CertificationScheme.HasValue ? fields.CertificationScheme.Value : lot.CertificationScheme,
            fields.CertificationReference.HasValue ? fields.CertificationReference.Value : lot.CertificationReference,
            fields.CertificationDate.HasValue ? fields.CertificationDate.Value : lot.CertificationDate,
            fields.CoaReference.HasValue ? fields.CoaReference.Value : lot.CoaReference,
            fields.BlockReason.HasValue ? fields.BlockReason.Value : lot.BlockReason,
            fields.Notes.HasValue ? fields.Notes.Value : lot.Notes);
        lot.Classify(fields.IsQuarantined.HasValue ? fields.IsQuarantined.Value : null, fields.ComplianceStatus.HasValue ? fields.ComplianceStatus.Value : null);
    }
}
