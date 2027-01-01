// <copyright file="ConsignmentDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Sends goods to the warehouse of the partner (or receives those of a supplier) without transfer of ownership. Must run inside a
/// transaction.
/// </summary>
/// <param name="lots">The lots.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="views">The names.</param>
/// <param name="mover">The stock.</param>
/// <param name="registrar">The delivery notes.</param>
/// <param name="noteLines">The delivery note lines.</param>
/// <param name="noteDispatcher">The delivery note issue.</param>
/// <param name="register">The register.</param>
/// <param name="documents">The currency.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one dispatcher, injected.")]
public sealed class ConsignmentDispatcher(
    IRepository<ConsignmentLotPosition> lots,
    IRepository<Warehouse> warehouses,
    ConsignmentViews views,
    ConsignmentStockMover mover,
    DeliveryNoteRegistrar registrar,
    DeliveryNoteLineStore noteLines,
    DeliveryNoteDispatcher noteDispatcher,
    ConsignmentRegisterWriter register,
    ConsignmentDocumentGenerator documents,
    ITenantCalendar calendar,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork)
{
    /// <summary>Dispatches.</summary>
    /// <param name="agreement">The agreement, tracked.</param>
    /// <param name="input">The dispatch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delivery note and the lots.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The agreement or the dispatch is not complete.</exception>
    public Task<ConsignmentMovementResultDto> DispatchAsync(
        ConsignmentAgreement agreement,
        ConsignmentDispatchInput input,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(input);
        if (!string.Equals(agreement.Status, ConsignmentVocabulary.Active, StringComparison.Ordinal))
        {
            throw ConsignmentViolations.Rule("AGREEMENT_NOT_ACTIVE");
        }

        var missing = MissingField(agreement.Direction, input);
        return missing is null ? DispatchCoreAsync(agreement, input, cancellationToken) : throw ConsignmentViolations.Rule(missing);
    }

    private static string? MissingField(string direction, ConsignmentDispatchInput input)
    {
        var origin = input.OriginWarehouseId is null ? "ORIGIN_WAREHOUSE_REQUIRED" : null;
        var supplierNote = string.IsNullOrWhiteSpace(input.SupplierDdtNumber) ? "SUPPLIER_DDT_REQUIRED" : null;
        return ConsignmentRules.IsOutbound(direction) ? origin : supplierNote;
    }

    private static string ReasonFor(string agreementType) => agreementType switch
    {
        ConsignmentVocabulary.GoodsOnApproval => "on_approval",
        ConsignmentVocabulary.CallOffStock => "consignment_delivery",
        _ => "consignment",
    };

    private static (DispatchLineInput Line, CatalogProduct Product) Priced(
        DispatchLineInput line,
        IReadOnlyDictionary<Guid, CatalogProduct> items,
        bool outbound)
    {
        var product = items.GetValueOrDefault(line.ProductId.GetValueOrDefault())
            ?? throw ConsignmentViolations.Rule("PRODUCT_NOT_FOUND", ("product", line.ProductId));
        var priced = line with
        {
            UnitPrice = line.UnitPrice ?? (outbound ? product.SalePrice : product.CostPrice),
            TaxRate = line.TaxRate ?? product.TaxRate,
        };
        return (priced, product);
    }

    private async Task<ConsignmentMovementResultDto> DispatchCoreAsync(
        ConsignmentAgreement agreement,
        ConsignmentDispatchInput input,
        CancellationToken cancellationToken)
    {
        var outbound = ConsignmentRules.IsOutbound(agreement.Direction);
        if (input.OriginWarehouseId is { } originId && !await warehouses.AnyAsync(w => w.Id == originId, cancellationToken).ConfigureAwait(false))
        {
            throw ConsignmentStockErrors.UnknownReference("origin_warehouse_id");
        }

        var partners = await views.PartnersAsync([agreement.PartnerId], cancellationToken).ConfigureAwait(false);
        var partner = partners.GetValueOrDefault(agreement.PartnerId) ?? throw ConsignmentStockErrors.UnknownReference("partner_id");
        var items = await views.ProductsAsync(input.Lines.Select(l => l.ProductId.GetValueOrDefault()), cancellationToken).ConfigureAwait(false);
        var lines = input.Lines.Select(l => Priced(l, items, outbound)).ToList();
        var warehouse = await mover.ProvisionAsync(partner, agreement.Direction, cancellationToken).ConfigureAwait(false);
        agreement.VirtualWarehouseId = warehouse.Id;
        var date = input.DeliveryDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        DeliveryNote? note = null;
        if (outbound)
        {
            note = await IssueNoteAsync(agreement, input, date, lines, cancellationToken).ConfigureAwait(false);
        }

        var ddtNumber = note?.DdtNumber ?? input.SupplierDdtNumber!.Trim();
        var currency = await documents.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var created = new List<ConsignmentLotPosition>();
        foreach (var (line, product) in lines)
        {
            var quantity = line.Quantity.GetValueOrDefault();
            if (input.OriginWarehouseId is { } source && outbound)
            {
                await mover.TransferAsync(product.Id, source, warehouse, quantity, agreement.Id, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                await mover.ReceiveAsync(product.Id, warehouse, quantity, product.CostPrice, agreement.Id, cancellationToken).ConfigureAwait(false);
            }

            var lot = new ConsignmentLotPosition
            {
                AgreementId = agreement.Id,
                SourceDeliveryNoteId = note?.Id,
                SourceDdtNumber = ddtNumber,
                SourceDdtDate = date,
                DeliveryDate = date,
                DeadlineDate = ConsignmentRules.Deadline(agreement.FiscalJurisdiction, date, agreement.StatutoryMaxDaysLimit),
                ProductId = product.Id,
                BatchOrSerialNumber = line.BatchOrSerialNumber,
                InitialQuantity = quantity,
                RemainingQuantity = quantity,
                UnitPrice = line.UnitPrice.GetValueOrDefault(),
                Currency = currency,
                TaxRate = line.TaxRate.GetValueOrDefault(),
            };
            lot.AssignTenant(tenantProvider.TenantId);
            await lots.AddAsync(lot, cancellationToken).ConfigureAwait(false);
            created.Add(lot);
            var movement = new ConsignmentMovement(ConsignmentVocabulary.Dispatch, lot.Id, product.Id, date)
            {
                BatchOrSerialNumber = line.BatchOrSerialNumber,
                Loaded = quantity,
                DdtNumber = ddtNumber,
                DdtDate = date,
            };
            await register.RecordAsync(agreement, movement, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var result = await views.LotsAsync(created, cancellationToken).ConfigureAwait(false);
        return new ConsignmentMovementResultDto(note?.Id, ddtNumber, result);
    }

    private async Task<DeliveryNote> IssueNoteAsync(
        ConsignmentAgreement agreement,
        ConsignmentDispatchInput input,
        DateOnly date,
        IReadOnlyList<(DispatchLineInput Line, CatalogProduct Product)> lines,
        CancellationToken cancellationToken)
    {
        var transport = new DeliveryNoteTransport(
            WarehouseId: input.OriginWarehouseId,
            TransportReason: ReasonFor(agreement.AgreementType),
            ShowPrices: false,
            Notes: input.Notes);
        var note = await registrar.RegisterAsync(agreement.PartnerId, date, salesOrderId: null, transport, fallbackShippingAddress: null, fallbackNotes: null, cancellationToken).ConfigureAwait(false);
        note.AssignTenant(tenantProvider.TenantId);
        note.MarkAsConsignment();
        var inputs = lines
            .Select(l => new DeliveryNoteLineInput(
                SalesOrderItemId: null,
                l.Product.Id,
                l.Product.Name,
                l.Line.Quantity.GetValueOrDefault(),
                l.Line.UnitPrice.GetValueOrDefault(),
                l.Line.TaxRate.GetValueOrDefault(),
                l.Product.UnitMeasure))
            .ToList();
        await noteLines.AddAsync(note, inputs, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await noteDispatcher.DispatchAsync(note, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return note;
    }
}
