// <copyright file="ConsignmentViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Builds the consignment DTOs with the names of partners, products and warehouses.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="lots">The lots.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="products">The products.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="texts">The texts.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class ConsignmentViews(
    IRepository<ConsignmentAgreement> agreements,
    IRepository<ConsignmentLotPosition> lots,
    IRepository<Contact> contacts,
    IRepository<CatalogProduct> products,
    IRepository<Warehouse> warehouses,
    ConsignmentTexts texts,
    ITenantCalendar calendar)
{
    /// <summary>The company name, otherwise the person name.</summary>
    /// <param name="contact">The contact.</param>
    /// <returns>The name.</returns>
    public static string? NameOf(Contact? contact) => contact switch
    {
        null => null,
        _ when string.IsNullOrWhiteSpace(contact.CompanyName) => (contact.FirstName + " " + contact.LastName).Trim(),
        _ => contact.CompanyName,
    };

    /// <summary>A declaration.</summary>
    /// <param name="entity">The declaration.</param>
    /// <returns>The DTO.</returns>
    public static ConsignmentDeclarationDto Declaration(ConsignmentDeclaration entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        using var lines = JsonDocument.Parse(entity.ConsumedLinesJson);
        return new ConsignmentDeclarationDto
        {
            Id = entity.Id,
            AgreementId = entity.AgreementId,
            DeclarationType = entity.DeclarationType,
            PeriodDate = entity.PeriodDate,
            ReportedByUserId = entity.ReportedByUserId,
            ConsumedLines = lines.RootElement.Clone(),
            GeneratedDocumentType = entity.GeneratedDocumentType,
            GeneratedDocumentId = entity.GeneratedDocumentId,
            TotalNet = entity.TotalNet,
            TotalGross = entity.TotalGross,
            Status = entity.Status,
            Notes = entity.Notes,
            CreatedAt = entity.CreatedAt,
        };
    }

    /// <summary>The partners by identifier.</summary>
    /// <param name="ids">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The partners.</returns>
    public async Task<IReadOnlyDictionary<Guid, Contact>> PartnersAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        Guid[] wanted = [.. ids.Distinct()];
        var rows = await contacts.ListAsync(c => wanted.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(c => c.Id);
    }

    /// <summary>The products by identifier.</summary>
    /// <param name="ids">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The products.</returns>
    public async Task<IReadOnlyDictionary<Guid, CatalogProduct>> ProductsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        Guid[] wanted = [.. ids.Distinct()];
        var rows = await products.ListAsync(p => wanted.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(p => p.Id);
    }

    /// <summary>Agreements with their open goods.</summary>
    /// <param name="rows">The agreements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<ConsignmentAgreementDto>> AgreementsAsync(IReadOnlyList<ConsignmentAgreement> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return BuildAgreementsAsync(rows, cancellationToken);
    }

    /// <summary>Lot positions with their traffic light.</summary>
    /// <param name="rows">The lots.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<ConsignmentLotDto>> LotsAsync(IReadOnlyList<ConsignmentLotPosition> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return BuildLotsAsync(rows, cancellationToken);
    }

    /// <summary>Register entries with translated fiscal notes.</summary>
    /// <param name="rows">The entries.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<ConsignmentRegisterEntryDto>> EntriesAsync(IReadOnlyList<ConsignmentRegisterEntry> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return BuildEntriesAsync(rows, cancellationToken);
    }

    private async Task<IReadOnlyList<ConsignmentAgreementDto>> BuildAgreementsAsync(IReadOnlyList<ConsignmentAgreement> rows, CancellationToken cancellationToken)
    {
        Guid[] ids = [.. rows.Select(a => a.Id)];
        var positions = await lots.ListAsync(l => ids.Contains(l.AgreementId), cancellationToken).ConfigureAwait(false);
        var partners = await PartnersAsync(rows.Select(a => a.PartnerId), cancellationToken).ConfigureAwait(false);
        Guid[] warehouseIds = [.. rows.Where(a => a.VirtualWarehouseId != null).Select(a => a.VirtualWarehouseId!.Value)];
        var names = (await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id, w => w.Name);
        return rows.Select(a =>
        {
            var open = positions.Where(l => l.AgreementId == a.Id && ConsignmentVocabulary.OpenLotStatuses.Contains(l.Status, StringComparer.Ordinal)).ToList();
            return new ConsignmentAgreementDto
            {
                Id = a.Id,
                AgreementNumber = a.AgreementNumber,
                PartnerId = a.PartnerId,
                PartnerName = NameOf(partners.GetValueOrDefault(a.PartnerId)),
                Direction = a.Direction,
                AgreementType = a.AgreementType,
                FiscalJurisdiction = a.FiscalJurisdiction,
                VirtualLogicalWarehouseId = a.VirtualWarehouseId,
                VirtualWarehouseName = a.VirtualWarehouseId is { } warehouse ? names.GetValueOrDefault(warehouse) : null,
                StatutoryMaxDaysLimit = a.StatutoryMaxDaysLimit,
                AutoInvoiceOnExpiry = a.AutoInvoiceOnExpiry,
                MinStockThreshold = a.MinStockThreshold,
                MaxStockThreshold = a.MaxStockThreshold,
                Status = a.Status,
                OpenQty = Math.Round(open.Sum(l => l.RemainingQuantity), 4, MidpointRounding.AwayFromZero),
                OpenValue = Math.Round(open.Sum(l => l.RemainingQuantity * l.UnitPrice), 2, MidpointRounding.AwayFromZero),
                CreatedAt = a.CreatedAt,
            };
        }).ToList();
    }

    private async Task<IReadOnlyList<ConsignmentLotDto>> BuildLotsAsync(IReadOnlyList<ConsignmentLotPosition> rows, CancellationToken cancellationToken)
    {
        Guid[] agreementIds = [.. rows.Select(l => l.AgreementId).Distinct()];
        var owners = (await agreements.ListAsync(a => agreementIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var partners = await PartnersAsync(owners.Values.Select(a => a.PartnerId), cancellationToken).ConfigureAwait(false);
        var items = await ProductsAsync(rows.Select(l => l.ProductId), cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return rows.Select(l =>
        {
            var agreement = owners.GetValueOrDefault(l.AgreementId);
            var product = items.GetValueOrDefault(l.ProductId);
            var days = ConsignmentRules.DaysRemaining(today, l.DeadlineDate);
            return new ConsignmentLotDto
            {
                Id = l.Id,
                AgreementId = l.AgreementId,
                PartnerName = agreement is null ? null : NameOf(partners.GetValueOrDefault(agreement.PartnerId)),
                Direction = agreement?.Direction,
                SourceDeliveryNoteDdtId = l.SourceDeliveryNoteId,
                DdtNumber = l.SourceDdtNumber,
                DdtDate = l.SourceDdtDate,
                DeliveryDate = l.DeliveryDate,
                StatutoryDeadlineDate = l.DeadlineDate,
                DaysRemaining = days,
                TrafficLight = ConsignmentRules.TrafficLight(days),
                ProductId = l.ProductId,
                ProductName = product?.Name,
                Sku = product?.Sku,
                BatchOrSerialNumber = l.BatchOrSerialNumber,
                InitialDeliveredQty = l.InitialQuantity,
                ConsumedInvoicedQty = l.ConsumedQuantity,
                ReturnedToMainStockQty = l.ReturnedQuantity,
                RemainingOpenQtyAtPartner = l.RemainingQuantity,
                AgreedUnitPriceAtDelivery = l.UnitPrice,
                Currency = l.Currency,
                TaxRate = l.TaxRate,
                Status = l.Status,
            };
        }).ToList();
    }

    private async Task<IReadOnlyList<ConsignmentRegisterEntryDto>> BuildEntriesAsync(IReadOnlyList<ConsignmentRegisterEntry> rows, CancellationToken cancellationToken)
    {
        var partners = await PartnersAsync(rows.Select(e => e.PartnerId), cancellationToken).ConfigureAwait(false);
        var items = await ProductsAsync(rows.Select(e => e.ProductId), cancellationToken).ConfigureAwait(false);
        var notes = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var key in rows.Select(e => e.FiscalNote).OfType<string>().Distinct(StringComparer.Ordinal))
        {
            notes[key] = await texts.TextAsync("LEGAL." + key, cancellationToken).ConfigureAwait(false);
        }

        return rows.Select(e => new ConsignmentRegisterEntryDto
        {
            Id = e.Id,
            EntryNumber = e.EntryNumber,
            EntryDate = e.EntryDate,
            MovementType = e.MovementType,
            Direction = e.Direction,
            PartnerId = e.PartnerId,
            PartnerName = NameOf(partners.GetValueOrDefault(e.PartnerId)),
            PartnerVatNumber = e.PartnerVatNumber,
            PartnerCountry = e.PartnerCountry,
            DdtNumber = e.DdtNumber,
            DdtDate = e.DdtDate,
            ProductId = e.ProductId,
            ProductName = items.GetValueOrDefault(e.ProductId)?.Name,
            Sku = items.GetValueOrDefault(e.ProductId)?.Sku,
            BatchOrSerialNumber = e.BatchOrSerialNumber,
            QuantityLoaded = e.QuantityLoaded,
            QuantityUnloaded = e.QuantityUnloaded,
            QuantityReturned = e.QuantityReturned,
            InvoiceReference = e.InvoiceReference,
            IntrastatSection = e.IntrastatSection,
            FiscalNote = e.FiscalNote is null ? null : notes[e.FiscalNote],
        }).ToList();
    }
}
