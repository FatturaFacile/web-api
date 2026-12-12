// <copyright file="InvoiceRepairOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Handles <see cref="InvoiceRepairOrderCommand"/> (the legacy "RepairOrderService::invoice"): a repair outside warranty that is ready or
/// delivered is invoiced once, with a labour line and a line for each spare part, through the sales invoice flow. The parts left stock
/// when they were used on the repair, so invoicing issues nothing again; a part is priced at the sale price of its product unless the
/// request states one, and every line takes the VAT rate of the request unless the part states its own.
/// </summary>
/// <param name="repairs">The repair orders.</param>
/// <param name="parts">The spare parts.</param>
/// <param name="items">The stock items.</param>
/// <param name="products">The catalog products.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="tenantRecords">The tenants.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="issuer">The service that numbers and issues an invoice.</param>
/// <param name="completion">The service that completes the creation of an invoice.</param>
/// <param name="clock">The clock.</param>
public sealed class InvoiceRepairOrderCommandHandler(
    IRepository<RepairOrder> repairs,
    IRepository<RepairOrderLine> parts,
    IRepository<StockItem> items,
    IRepository<CatalogProduct> products,
    IRepository<StockSerialNumber> serials,
    IRepository<Invoice> invoices,
    IRepository<Tenant> tenantRecords,
    ITenantProvider tenants,
    InvoiceIssuer issuer,
    InvoiceCompletion completion,
    IDateTimeProvider clock)
    : IRequestHandler<InvoiceRepairOrderCommand, RepairInvoiceResultDto>
{
    private const string SwissCountry = "CH";

    /// <inheritdoc/>
    public Task<RepairInvoiceResultDto> Handle(InvoiceRepairOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RepairInvoiceResultDto> HandleCoreAsync(InvoiceRepairOrderCommand command, CancellationToken cancellationToken)
    {
        var repair = await repairs.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(RepairOrder), command.Id);
        var repairId = repair.Id;
        var lines = (await parts.ListAsync(l => l.RepairOrderId == repairId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.CreatedAt).ThenBy(l => l.Id).ToList();
        if (repair.InvoiceId is { } invoiceId)
        {
            var existing = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Invoice), invoiceId);
            return await ResultAsync(repair, lines, existing.Id, existing.InvoiceNumber, existing.TotalGross, created: false, cancellationToken).ConfigureAwait(false);
        }

        if (repair.IsUnderWarranty)
        {
            throw InventoryShipmentErrors.UnderWarranty();
        }

        if (!string.Equals(repair.Status, RepairOrder.Ready, StringComparison.Ordinal) && !string.Equals(repair.Status, RepairOrder.Delivered, StringComparison.Ordinal))
        {
            throw InventoryShipmentErrors.NotFinished(repair.Status);
        }

        var taxRate = command.TaxRate.Value!.Value;
        var drafts = await DraftsAsync(repair, lines, taxRate, command.Parts.Value ?? [], cancellationToken).ConfigureAwait(false);
        var tenant = tenants.TenantId is { } tenantId ? await tenantRecords.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var currency = command.Currency.Value?.ToUpperInvariant() ?? tenant?.DefaultCurrency ?? "EUR";
        var jurisdiction = string.Equals(tenant?.Country, SwissCountry, StringComparison.OrdinalIgnoreCase) ? Invoice.JurisdictionSwitzerland : Invoice.JurisdictionItaly;
        var (today, _) = await issuer.TodayAndDueAsync(cancellationToken).ConfigureAwait(false);
        var invoice = await issuer.IssueAsync(
            repair.ContactId,
            InvoiceTypes.Standard,
            command.Date.Value ?? today,
            currency,
            created =>
            {
                created.SetFiscalFlags(jurisdiction, splitPayment: false, reverseCharge: false);
                created.SetNotes(string.Format(CultureInfo.InvariantCulture, "Repair {0}", repair.RepairNumber));
            },
            drafts,
            cancellationToken).ConfigureAwait(false);
        repair.MarkInvoiced(invoice.Id, clock.UtcNow);
        repairs.Update(repair);
        var dto = await completion.CompleteAsync(invoice, "invoiced_from_repair_order", repair.Id, cancellationToken).ConfigureAwait(false);
        return await ResultAsync(repair, lines, dto.Id, dto.InvoiceNumber, dto.TotalGross, created: true, cancellationToken).ConfigureAwait(false);
    }

    private async Task<RepairInvoiceResultDto> ResultAsync(RepairOrder repair, List<RepairOrderLine> lines, Guid invoiceId, string number, decimal totalGross, bool created, CancellationToken cancellationToken)
    {
        var serial = await serials.GetByIdAsync(repair.StockSerialNumberId, cancellationToken).ConfigureAwait(false);
        var dto = RepairOrderDto.From(repair, [.. lines.Select(RepairOrderLineDto.From)], serial is null ? null : new RepairSerialRefDto(serial.Id, serial.SerialNumber, serial.Status));
        return new RepairInvoiceResultDto(dto, invoiceId, number, totalGross, created);
    }

    private async Task<List<InvoiceLineDraft>> DraftsAsync(RepairOrder repair, List<RepairOrderLine> lines, decimal taxRate, IReadOnlyList<RepairInvoicePartInput> overrides, CancellationToken cancellationToken)
    {
        var byLine = overrides.Where(o => o.LineId.Value is not null).GroupBy(o => o.LineId.Value!.Value).ToDictionary(g => g.Key, g => g.Last());
        var drafts = new List<InvoiceLineDraft>();
        if (repair.LabourAmount > 0m)
        {
            var label = string.Format(CultureInfo.InvariantCulture, "Labour, repair {0}", repair.RepairNumber);
            drafts.Add(new InvoiceLineDraft(string.IsNullOrWhiteSpace(repair.Resolution) ? label : label + ": " + repair.Resolution, 1m, repair.LabourAmount, taxRate));
        }

        var itemIds = lines.Select(l => l.StockItemId).Distinct().ToArray();
        var stock = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var productIds = stock.Values.Where(i => i.ProductId is not null).Select(i => i.ProductId!.Value).Distinct().ToArray();
        var catalog = (await products.ListAsync(p => productIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        foreach (var line in lines)
        {
            if (line.StockMovementId is null)
            {
                throw InventoryShipmentErrors.PartNeverIssued();
            }

            var item = stock[line.StockItemId];
            var product = item.ProductId is { } productId ? catalog.GetValueOrDefault(productId) : null;
            var stated = byLine.GetValueOrDefault(line.Id);
            var price = stated?.UnitPrice.Value ?? (product is { SalePrice: > 0m } ? product.SalePrice : null);
            if (price is not { } unitPrice)
            {
                throw InventoryShipmentErrors.PartWithoutPrice(item.Name);
            }

            drafts.Add(new InvoiceLineDraft(item.Name, line.Quantity, unitPrice, stated?.TaxRate.Value ?? taxRate) { ProductId = product?.Id, Uom = item.Uom });
        }

        return drafts.Count == 0 ? throw InventoryShipmentErrors.NothingToInvoice() : drafts;
    }
}
