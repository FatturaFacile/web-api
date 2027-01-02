// <copyright file="SupplierInvoiceHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The invoices of the signed-in supplier: list, detail with the three-way match, and upload.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="store">The repositories.</param>
/// <param name="files">Keeps the uploaded files.</param>
/// <param name="approvals">Sets the approval state of a new invoice.</param>
/// <param name="events">The document timeline.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SupplierInvoiceHandlers(
    SupplierPortalSessions sessions,
    SupplierInvoiceStore store,
    IPortalAttachmentStore files,
    SupplierInvoiceApprovalFlagger approvals,
    IDocumentEventRecorder events,
    SupplierActivityRecorder activity,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListOwnInvoicesQuery, IReadOnlyList<PortalInvoiceRowDto>>,
      IRequestHandler<GetOwnInvoiceQuery, PortalInvoiceDetailDto>,
      IRequestHandler<SubmitOwnInvoiceCommand, PortalInvoiceDetailDto>
{
    private const int ListLimit = 200;

    private const decimal Tolerance = 0.0005m;

    /// <inheritdoc/>
    public Task<IReadOnlyList<PortalInvoiceRowDto>> Handle(ListOwnInvoicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PortalInvoiceDetailDto> Handle(GetOwnInvoiceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PortalInvoiceDetailDto> Handle(SubmitOwnInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SubmitAsync(request, cancellationToken);
    }

    private static Guid ContactOf(Supplier supplier) => supplier.ContactId ?? supplier.Id;

    private static bool IsPdf(ReadOnlySpan<byte> bytes) => bytes.StartsWith("%PDF-"u8);

    private static string ReadXml(ReadOnlyMemory<byte> content)
    {
        // A document type declaration is refused: no entity is ever expanded or fetched.
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        try
        {
            using var stream = new MemoryStream(content.ToArray(), writable: false);
            using var reader = XmlReader.Create(stream, settings);
            while (reader.Read())
            {
                // Reading to the end proves the file is well formed.
            }

            stream.Position = 0;
            using var text = new StreamReader(stream, Encoding.UTF8);
            return text.ReadToEnd();
        }
        catch (XmlException)
        {
            throw SupplierPortalErrors.Invalid("invoice_xml_invalid", "file", "The XML file is not a well-formed e-invoice.");
        }
    }

    private static PortalInvoiceMatchTotalsDto ToTotals(ThreeWayMatchLog log) => new(
        PortalInvoiceMapping.Money(log.PoTotalAmount),
        PortalInvoiceMapping.Money(log.GrnTotalAmount),
        PortalInvoiceMapping.Money(log.InvoiceTotalAmount),
        PortalInvoiceMapping.Money(log.VarianceAmount),
        PortalInvoiceMapping.Money(log.VariancePercentage));

    private static PortalInvoiceMatchLineDto ToMatchLine(PurchaseOrderLine line)
    {
        var ordered = line.QuantityOrdered - line.QuantityCancelled;
        var received = line.QuantityReceived - line.QuantityReturned;
        var invoiced = line.QuantityInvoiced;
        List<string> flags = [];
        if (received <= 0m)
        {
            flags.Add("not_received");
        }

        if (invoiced > received + Tolerance)
        {
            flags.Add("invoiced_beyond_received");
        }

        if (invoiced > ordered + Tolerance)
        {
            flags.Add("invoiced_beyond_ordered");
        }

        return new PortalInvoiceMatchLineDto(
            line.LineNumber,
            line.Description,
            line.Uom,
            PortalInvoiceMapping.Quantity(line.UnitPrice),
            PortalInvoiceMapping.Quantity(ordered),
            PortalInvoiceMapping.Quantity(received),
            PortalInvoiceMapping.Quantity(invoiced),
            PortalInvoiceMapping.Quantity(Math.Max(0m, received - invoiced)),
            PortalInvoiceMapping.Quantity(Math.Max(0m, invoiced - received)),
            PortalInvoiceMapping.Money(Math.Round(received * line.UnitPrice, 2, MidpointRounding.AwayFromZero)),
            flags);
    }

    private async Task<IReadOnlyList<PortalInvoiceRowDto>> ListAsync(ListOwnInvoicesQuery request, CancellationToken cancellationToken)
    {
        var supplier = (await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false)).Supplier;
        var contactId = ContactOf(supplier);
        var rows = await store.Invoices.ListAsync(i => i.SupplierId == contactId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(i => i.Date).ThenByDescending(i => i.CreatedAt).Take(ListLimit).Select(PortalInvoiceMapping.ToRow)];
    }

    private async Task<PortalInvoiceDetailDto> GetAsync(GetOwnInvoiceQuery request, CancellationToken cancellationToken)
    {
        var supplier = (await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false)).Supplier;
        var invoice = await store.Invoices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return invoice is null || invoice.SupplierId != ContactOf(supplier)
            ? throw SupplierPortalErrors.Missing("invoice")
            : await DetailAsync(supplier, invoice, cancellationToken).ConfigureAwait(false);
    }

    private async Task<PortalInvoiceDetailDto> DetailAsync(Supplier supplier, PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        var submissions = await store.Submissions.ListAsync(s => s.PassiveInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        var submission = submissions.Count > 0 ? submissions[0] : null;
        var payments = (await store.Payments.ListAsync(p => p.PassiveInvoiceId == invoice.Id && p.Type == SupplierPayment.PaymentType, cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.PaidAt)
            .ToList();
        var orderId = submission?.PurchaseOrderId ?? invoice.PurchaseOrderId;
        var matching = orderId is { } id ? await MatchingAsync(supplier, invoice, id, cancellationToken).ConfigureAwait(false) : null;
        return new PortalInvoiceDetailDto(
            invoice.Id,
            invoice.InvoiceNumber,
            invoice.Date,
            invoice.DueDate,
            PortalInvoiceMapping.Money(invoice.TotalAmount),
            PortalInvoiceMapping.Money(invoice.TotalPaid),
            invoice.Currency,
            PortalInvoiceMapping.ProcessingStatus(invoice),
            invoice.PaymentStatus,
            orderId,
            submission?.AsnId,
            PortalInvoiceMapping.Timeline(invoice, payments.Count > 0 ? payments[^1].PaidAt : null),
            [.. payments.Select(p => new PortalInvoicePaymentDto(p.PaidAt, PortalInvoiceMapping.Money(p.Amount), p.Currency ?? invoice.Currency, p.Reference))],
            matching);
    }

    private async Task<PortalInvoiceMatchingDto?> MatchingAsync(Supplier supplier, PassiveInvoice invoice, Guid orderId, CancellationToken cancellationToken)
    {
        var order = await store.Orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false);
        if (order is null || order.SupplierId != supplier.Id)
        {
            return null;
        }

        var log = (await store.Matches.ListAsync(m => m.PassiveInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(m => m.EvaluatedAt)
            .FirstOrDefault();
        var lines = await store.Lines.ListAsync(l => l.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false);
        var totals = log is null ? null : ToTotals(log);
        return new PortalInvoiceMatchingDto(invoice.MatchStatus, orderId, log?.EvaluatedAt, totals, [.. lines.OrderBy(l => l.LineNumber).Select(ToMatchLine)]);
    }

    private async Task RequireOwnReferencesAsync(Supplier supplier, PortalInvoiceInput input, CancellationToken cancellationToken)
    {
        var supplierId = supplier.Id;
        if (input.PurchaseOrderId is { } orderId && !await store.Orders.AnyAsync(o => o.Id == orderId && o.SupplierId == supplierId, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("invoice_order_unknown", "purchase_order_id", "The purchase order is not one of yours.");
        }

        if (input.AsnId is { } asnId && !await store.Asns.AnyAsync(a => a.Id == asnId && a.SupplierId == supplierId, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("invoice_asn_unknown", "asn_id", "The shipping notice is not one of yours.");
        }
    }

    private async Task<PortalInvoiceDetailDto> SubmitAsync(SubmitOwnInvoiceCommand request, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        var supplier = identity.Supplier;
        var input = request.Input;
        var contactId = supplier.ContactId
            ?? throw SupplierPortalErrors.Invalid("invoice_supplier_without_contact", "file", "The buyer has not completed your master data yet.");

        var isXml = string.Equals(Path.GetExtension(input.FileName), ".xml", StringComparison.OrdinalIgnoreCase);
        var xml = isXml ? ReadXml(input.Content) : null;
        if (!isXml && !IsPdf(input.Content.Span))
        {
            throw SupplierPortalErrors.Invalid("invoice_file_type", "file", "Only PDF and XML files are accepted.");
        }

        await RequireOwnReferencesAsync(supplier, input, cancellationToken).ConfigureAwait(false);
        var number = input.InvoiceNumber!.Trim();
        var date = input.Date!.Value;
        var key = string.Create(CultureInfo.InvariantCulture, $"{supplier.Id}|{number}|{date:yyyy-MM-dd}").ToUpperInvariant();
        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
        if (await store.Invoices.AnyAsync(i => i.DocumentHash == hash || (i.SupplierId == contactId && i.InvoiceNumber == number && i.Date == date), cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("invoice_already_received", "invoice_number", "An invoice with this number and date was already received.");
        }

        var name = Path.GetFileName(input.FileName ?? string.Empty);
        name = name.Length > 255 ? name[^255..] : name;
        var invoice = new PassiveInvoice(contactId, number, date);
        invoice.AssignTenant(supplier.TenantId);
        invoice.SetKind(PassiveInvoiceStatuses.InvoiceDocumentType, string.IsNullOrEmpty(input.Currency) ? supplier.Currency : input.Currency);
        invoice.SetTerms(input.DueDate, exchangeRate: null);
        var tax = input.TotalTax ?? 0m;
        invoice.SetAmounts(input.TotalAmount, input.TotalNet ?? (input.TotalAmount - tax), tax, splitPaymentTax: 0m, stampDuty: 0m, withholdingTax: 0m);
        invoice.SetSource(hash, isXml ? name : null, xml, qrRawPayload: null);
        if (input.PurchaseOrderId is { } orderId)
        {
            invoice.LinkPurchaseOrder(orderId);
        }

        await approvals.FlagAsync(invoice, cancellationToken).ConfigureAwait(false);
        await store.Invoices.AddAsync(invoice, cancellationToken).ConfigureAwait(false);

        var submission = new SupplierInvoiceSubmission
        {
            SupplierId = supplier.Id,
            PassiveInvoiceId = invoice.Id,
            PurchaseOrderId = input.PurchaseOrderId,
            AsnId = input.AsnId,
            Format = isXml ? "xml" : "pdf",
            Notes = input.Notes,
            FileName = name,
        };
        submission.AssignTenant(supplier.TenantId);
        submission.StoragePath = $"supplier-portal/{supplier.TenantId:N}/{supplier.Id:N}/invoices/{invoice.Id:N}.{submission.Format}";
        await files.SaveAsync(submission.StoragePath, input.Content, cancellationToken).ConfigureAwait(false);
        await store.Submissions.AddAsync(submission, cancellationToken).ConfigureAwait(false);

        await events.RecordAsync(
            DocumentTypes.PassiveInvoice,
            invoice.Id,
            "received",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["file_name"] = name, ["source"] = "supplier_portal" },
            cancellationToken).ConfigureAwait(false);
        await activity.SupplierAsync(identity, "SUPPLIER_INVOICE_SUBMITTED", "supplier_invoice", invoice.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await DetailAsync(supplier, invoice, cancellationToken).ConfigureAwait(false);
    }
}
