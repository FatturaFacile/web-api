// <copyright file="ConsignmentDocumentGenerator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Issues the sales invoice of an outbound consumption, or the purchase order of an inbound one.
/// </summary>
/// <param name="issuer">The invoice issuer.</param>
/// <param name="orders">The purchase order writer.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="views">The names.</param>
/// <param name="texts">The texts.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one service, injected.")]
public sealed class ConsignmentDocumentGenerator(
    InvoiceIssuer issuer,
    PurchaseOrderWriter orders,
    IRepository<Supplier> suppliers,
    ConsignmentViews views,
    ConsignmentTexts texts,
    ITenantCalendar calendar,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
{
    /// <summary>The currency of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The currency code.</returns>
    public async Task<string> CurrencyAsync(CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        return tenant?.DefaultCurrency ?? "EUR";
    }

    /// <summary>Generates the document of the allocations.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="allocations">The allocations.</param>
    /// <param name="expiry">Whether the statutory deadline forced it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document.</returns>
    public Task<ConsignmentDocument> GenerateAsync(
        ConsignmentAgreement agreement,
        IReadOnlyList<LotAllocation> allocations,
        bool expiry,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(allocations);
        return ConsignmentRules.IsOutbound(agreement.Direction)
            ? InvoiceAsync(agreement, allocations, expiry, cancellationToken)
            : OrderAsync(agreement, allocations, expiry, cancellationToken);
    }

    /// <summary>The purchase order of a supplier partner.</summary>
    /// <param name="partnerId">The partner contact.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The partner is not a supplier.</exception>
    public async Task<PurchaseOrder> CreateOrderAsync(
        Guid partnerId,
        IReadOnlyList<PurchaseOrderLineInput> lines,
        string notes,
        CancellationToken cancellationToken)
    {
        Guid? contact = partnerId;
        var found = await suppliers.ListAsync(s => s.ContactId == contact || s.Id == partnerId, cancellationToken).ConfigureAwait(false);
        var supplier = found.Count > 0 ? found[0] : throw ConsignmentViolations.Rule("NO_SUPPLIER_FOR_PARTNER");
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var input = new PurchaseOrderInput
        {
            SupplierId = new Optional<Guid?>(supplier.Id),
            OrderDate = new Optional<DateOnly?>(today),
            ExpectedDeliveryDate = new Optional<DateOnly?>(today),
            Currency = new Optional<string?>(await CurrencyAsync(cancellationToken).ConfigureAwait(false)),
            Notes = new Optional<string?>(notes),
            Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(lines),
        };
        return await orders.CreateAsync(input, cancellationToken).ConfigureAwait(false);
    }

    private static string Day(DateOnly? date) => date?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string DdtList(IEnumerable<LotAllocation> allocations) => string.Join(
        ", ",
        allocations.Where(a => a.DdtNumber is not null)
            .Select(a => a.DdtDate is null ? a.DdtNumber : $"{a.DdtNumber} ({Day(a.DdtDate)})")
            .Distinct(StringComparer.Ordinal));

    private async Task<IReadOnlyList<(LotAllocation Allocation, CatalogProduct? Product, string Description)>> LinesAsync(
        IReadOnlyList<LotAllocation> allocations,
        CancellationToken cancellationToken)
    {
        var items = await views.ProductsAsync(allocations.Select(a => a.ProductId), cancellationToken).ConfigureAwait(false);
        var lines = new List<(LotAllocation, CatalogProduct?, string)>();
        foreach (var allocation in allocations)
        {
            var product = items.GetValueOrDefault(allocation.ProductId);
            var description = await texts.TextAsync(
                string.IsNullOrEmpty(allocation.BatchOrSerialNumber) ? "DOC.LINE_DDT" : "DOC.LINE_DDT_LOT",
                cancellationToken,
                ("product", product?.Name),
                ("ddt", allocation.DdtNumber),
                ("date", Day(allocation.DdtDate)),
                ("lot", allocation.BatchOrSerialNumber)).ConfigureAwait(false);
            lines.Add((allocation, product, description));
        }

        return lines;
    }

    private async Task<ConsignmentDocument> InvoiceAsync(
        ConsignmentAgreement agreement,
        IReadOnlyList<LotAllocation> allocations,
        bool expiry,
        CancellationToken cancellationToken)
    {
        var lines = await LinesAsync(allocations, cancellationToken).ConfigureAwait(false);
        var drafts = lines
            .Select(l => new InvoiceLineDraft(l.Description, l.Allocation.Quantity, l.Allocation.UnitPrice, l.Allocation.TaxRate) { ProductId = l.Allocation.ProductId })
            .ToList();
        var notes = await texts.TextAsync(expiry ? "DOC.INVOICE_NOTE_EXPIRY" : "DOC.INVOICE_NOTE", cancellationToken, ("ddt", DdtList(allocations))).ConfigureAwait(false);
        var (date, due) = await issuer.TodayAndDueAsync(cancellationToken).ConfigureAwait(false);
        var invoice = await issuer.IssueAsync(
            agreement.PartnerId,
            InvoiceTypes.Standard,
            date,
            await CurrencyAsync(cancellationToken).ConfigureAwait(false),
            created => BillingOverrides.None.Apply(created, due, notes),
            drafts,
            cancellationToken).ConfigureAwait(false);
        return new ConsignmentDocument(ConsignmentVocabulary.SalesInvoiceDocument, invoice.Id, invoice.InvoiceNumber, invoice.TotalNet, invoice.TotalGross);
    }

    private async Task<ConsignmentDocument> OrderAsync(
        ConsignmentAgreement agreement,
        IReadOnlyList<LotAllocation> allocations,
        bool expiry,
        CancellationToken cancellationToken)
    {
        var lines = await LinesAsync(allocations, cancellationToken).ConfigureAwait(false);
        var inputs = lines
            .Select(l => new PurchaseOrderLineInput
            {
                Description = l.Description,
                QuantityOrdered = l.Allocation.Quantity,
                UnitPrice = l.Allocation.UnitPrice,
                TaxRate = l.Allocation.TaxRate,
                Uom = l.Product?.UnitMeasure,
            })
            .ToList();
        var notes = await texts.TextAsync(expiry ? "DOC.PO_NOTE_EXPIRY" : "DOC.PO_NOTE", cancellationToken, ("ddt", DdtList(allocations))).ConfigureAwait(false);
        var order = await CreateOrderAsync(agreement.PartnerId, inputs, notes, cancellationToken).ConfigureAwait(false);
        return new ConsignmentDocument(ConsignmentVocabulary.PurchaseOrderDocument, order.Id, order.OrderNumber, order.TotalNet, order.TotalGross);
    }
}
