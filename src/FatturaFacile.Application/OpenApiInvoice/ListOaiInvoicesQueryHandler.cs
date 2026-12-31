// <copyright file="ListOaiInvoicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ListOaiInvoicesQuery"/>.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOaiInvoicesQueryHandler(IRepository<OaiInvoice> invoices, OaiStore store, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListOaiInvoicesQuery, GridResult<OaiInvoiceDto>>
{
    private static readonly GridColumnMap<OaiInvoice> Columns = new GridColumnMap<OaiInvoice>()
        .Add("id", e => e.Id)
        .Add("country", e => e.Country)
        .Add("direction", e => e.Direction)
        .Add("state", e => e.State)
        .Add("fiscal_id", e => e.FiscalId)
        .Add("document_type", e => e.DocumentType)
        .Add("document_number", e => e.DocumentNumber)
        .Add("issue_date", e => e.IssueDate)
        .Add("total_amount_including_tax", e => e.TotalAmountIncludingTax)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<OaiInvoiceDto>> Handle(ListOaiInvoicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OaiInvoiceDto>> HandleCoreAsync(ListOaiInvoicesQuery request, CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var source = invoices.Query().Where(e => e.CompanyId == company);
        if (request.Country is { } country)
        {
            source = source.Where(e => e.Country == country);
        }

        if (request.Direction is { } direction)
        {
            source = source.Where(e => e.Direction == direction);
        }

        if (request.State is { } state)
        {
            var states = state.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            source = source.Where(e => states.Contains(e.State));
        }

        if (request.FiscalId is { } fiscalId)
        {
            source = source.Where(e => e.FiscalId == fiscalId);
        }

        if (request.DocumentNumber is { } number)
        {
            var lowered = number.ToLowerInvariant();
#pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to SQL LOWER(); the providers have no culture overload.
            source = source.Where(e => e.DocumentNumber != null && e.DocumentNumber.ToLower().Contains(lowered));
#pragma warning restore CA1304, CA1311, CA1862, MA0011
        }

        if (request.IssueFrom is { } from)
        {
            source = source.Where(e => e.IssueDate >= from);
        }

        if (request.IssueTo is { } to)
        {
            source = source.Where(e => e.IssueDate <= to);
        }

        var ordered = source.OrderByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id);
        var result = await grid.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OaiInvoiceDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<OaiInvoiceDto>([.. page.Items.Select(mapper.Map<OaiInvoiceDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
