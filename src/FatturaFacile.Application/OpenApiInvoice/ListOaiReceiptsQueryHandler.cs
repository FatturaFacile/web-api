// <copyright file="ListOaiReceiptsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ListOaiReceiptsQuery"/>.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOaiReceiptsQueryHandler(IRepository<OaiReceipt> receipts, OaiStore store, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListOaiReceiptsQuery, GridResult<OaiReceiptDto>>
{
    private static readonly GridColumnMap<OaiReceipt> Columns = new GridColumnMap<OaiReceipt>()
        .Add("id", e => e.Id)
        .Add("type", e => e.Type)
        .Add("status", e => e.Status)
        .Add("fiscal_id", e => e.FiscalId)
        .Add("store_id", e => e.StoreId)
        .Add("document_number", e => e.DocumentNumber)
        .Add("document_date", e => e.DocumentDate)
        .Add("total_amount", e => e.TotalAmount)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<OaiReceiptDto>> Handle(ListOaiReceiptsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OaiReceiptDto>> HandleCoreAsync(ListOaiReceiptsQuery request, CancellationToken cancellationToken)
    {
        var kind = OaiReceiptKinds.FromSegment(request.Segment) ?? throw OaiErrors.ReceiptNotFound();
        var company = store.CompanyId;
        var source = receipts.Query().Where(e => e.CompanyId == company && e.Kind == kind);
        if (request.Type is { } type)
        {
            var types = type.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            source = source.Where(e => types.Contains(e.Type));
        }

        if (request.Status is { } status)
        {
            var statuses = status.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            source = source.Where(e => statuses.Contains(e.Status));
        }

        if (request.FiscalId is { } fiscalId)
        {
            source = source.Where(e => e.FiscalId == fiscalId);
        }

        if (request.StoreId is { } storeId)
        {
            source = source.Where(e => e.StoreId == storeId);
        }

        if (request.DocumentNumber is { } number)
        {
            var lowered = number.ToLowerInvariant();
#pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to SQL LOWER(); the providers have no culture overload.
            source = source.Where(e => e.DocumentNumber != null && e.DocumentNumber.ToLower().Contains(lowered));
#pragma warning restore CA1304, CA1311, CA1862, MA0011
        }

        var ordered = source.OrderByDescending(e => e.DocumentDate).ThenByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id);
        var result = await grid.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OaiReceiptDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<OaiReceiptDto>([.. page.Items.Select(mapper.Map<OaiReceiptDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
