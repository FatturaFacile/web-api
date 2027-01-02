// <copyright file="AsnHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The incoming shipping notices for the buyers and the warehouse. Drafts are the supplier's own work and never shown.
/// </summary>
/// <param name="store">The notices.</param>
/// <param name="reader">Reads the notices.</param>
/// <param name="desk">The receiving bridge.</param>
/// <param name="documents">Prints the documents.</param>
/// <param name="records">The goods receipts.</param>
/// <param name="activity">The activity log.</param>
/// <param name="context">The clock, paging and unit of work.</param>
public sealed class AsnHandlers(
    AsnStore store,
    AsnReader reader,
    AsnReceivingDesk desk,
    AsnDocuments documents,
    AsnReceiptRecords records,
    SupplierActivityRecorder activity,
    SupplierPortalContext context)
    : IRequestHandler<ListAsnsQuery, GridPagedResult<AsnDto>>,
      IRequestHandler<GetAsnQuery, AsnDto>,
      IRequestHandler<LookupAsnQuery, ReceivingInfoDto>,
      IRequestHandler<GetAsnReceivingQuery, ReceivingInfoDto>,
      IRequestHandler<StartAsnReceivingCommand, AsnDto>,
      IRequestHandler<LinkAsnReceiptCommand, AsnDto>,
      IRequestHandler<DownloadAsnDocumentQuery, RfqFile>
{
    private const string Subject = "supplier_asn";

    /// <inheritdoc />
    public Task<GridPagedResult<AsnDto>> Handle(ListAsnsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<AsnDto> Handle(GetAsnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<ReceivingInfoDto> Handle(LookupAsnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return LookupAsync(request.Code, cancellationToken);
    }

    /// <inheritdoc />
    public Task<ReceivingInfoDto> Handle(GetAsnReceivingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ReceivingAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<AsnDto> Handle(StartAsnReceivingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return StartAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<AsnDto> Handle(LinkAsnReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return LinkAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<RfqFile> Handle(DownloadAsnDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DownloadAsync(request, cancellationToken);
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1862:Use the 'StringComparison' method overloads to perform case-insensitive string comparisons", Justification = "Translated to SQL.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "Translated to SQL.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "Translated to SQL.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "Translated to SQL.")]
    private static IQueryable<SupplierAsn> DeliveryNoteLike(IQueryable<SupplierAsn> query, string part)
    {
        var term = part.Trim().ToUpperInvariant();
        return query.Where(a => a.SupplierDdtNumber.ToUpper().Contains(term));
    }

    private async Task<GridPagedResult<AsnDto>> ListAsync(ListAsnsQuery request, CancellationToken cancellationToken)
    {
        var query = store.Asns.Query().Where(a => a.Status != SupplierAsnStatuses.Draft);
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(a => a.Status == request.Status);
        }

        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(a => a.SupplierId == supplierId);
        }

        if (request.PurchaseOrderId is { } orderId)
        {
            query = query.Where(a => a.PurchaseOrderId == orderId);
        }

        if (!string.IsNullOrWhiteSpace(request.Ddt))
        {
            query = DeliveryNoteLike(query, request.Ddt);
        }

        if (!string.IsNullOrWhiteSpace(request.Sscc))
        {
            var code = SupplierSscc.Normalize(request.Sscc);
            var ids = (await store.Units.ListAsync(u => u.Sscc == code, cancellationToken).ConfigureAwait(false)).Select(u => u.AsnId).ToList();
            query = query.Where(a => ids.Contains(a.Id));
        }

        return await context.Paging.PageAsync<SupplierAsn, AsnDto>(
            query.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id),
            request.Page,
            request.PerPage,
            rows => reader.ReadHeadersAsync(rows, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<AsnDto> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var asn = await desk.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return await reader.ReadOneAsync(asn, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ReceivingInfoDto> LookupAsync(string? code, CancellationToken cancellationToken)
    {
        var asn = await desk.LookupAsync(code, cancellationToken).ConfigureAwait(false);
        var sscc = SupplierSscc.Normalize(code);
        return await desk.PrefillAsync(asn, SupplierSscc.IsValid(sscc) ? sscc : null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ReceivingInfoDto> ReceivingAsync(GetAsnReceivingQuery request, CancellationToken cancellationToken)
    {
        var asn = await desk.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await desk.PrefillAsync(asn, request.Sscc, cancellationToken).ConfigureAwait(false);
    }

    private async Task<AsnDto> StartAsync(Guid id, CancellationToken cancellationToken)
    {
        var asn = await desk.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(asn.Status, SupplierAsnStatuses.Receiving, StringComparison.Ordinal))
        {
            if (!string.Equals(asn.Status, SupplierAsnStatuses.Submitted, StringComparison.Ordinal))
            {
                throw SupplierPortalErrors.Invalid("asn_not_receivable", "status", "The notice cannot be received in its current status.");
            }

            asn.Status = SupplierAsnStatuses.Receiving;
            asn.ReceivingStartedAt = context.Now;
            store.Asns.Update(asn);
            await activity.BuyerAsync(asn.SupplierId, "asn_receiving_started", Subject, asn.Id, cancellationToken).ConfigureAwait(false);
            _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await reader.ReadOneAsync(asn, cancellationToken).ConfigureAwait(false);
    }

    private async Task<AsnDto> LinkAsync(LinkAsnReceiptCommand request, CancellationToken cancellationToken)
    {
        var asn = await desk.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var receiptId = request.PurchaseReceiptId!.Value;
        var receipt = await records.Receipts.GetByIdAsync(receiptId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("receipt");
        if (asn.LastPurchaseReceiptId == receiptId)
        {
            throw SupplierPortalErrors.Invalid("asn_receipt_already_linked", "purchase_receipt_id", "The goods receipt is already booked on the notice.");
        }

        var lines = await records.Lines.ListAsync(l => l.PurchaseReceiptId == receiptId, cancellationToken).ConfigureAwait(false);
        if (receipt.PurchaseOrderId != asn.PurchaseOrderId || !await desk.ApplyAsync(asn.Id, lines, receiptId, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("asn_receipt_not_matching", "purchase_receipt_id", "The goods receipt does not match the notice.");
        }

        await activity.BuyerAsync(asn.SupplierId, "asn_receipt_linked", Subject, asn.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await GetAsync(asn.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<RfqFile> DownloadAsync(DownloadAsnDocumentQuery request, CancellationToken cancellationToken)
    {
        var asn = await desk.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await documents.RenderAsync(asn, request.Labels, request.Sscc, cancellationToken).ConfigureAwait(false);
    }
}
