// <copyright file="ListSuppliersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Lists the suppliers with their category (Laravel "SupplierController::index").
/// </summary>
/// <param name="suppliers">The suppliers (tenant and company scoped).</param>
/// <param name="categories">The supplier categories.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListSuppliersQueryHandler(IRepository<Supplier> suppliers, IRepository<SupplierCategory> categories, IGridQuery gridQuery)
    : IRequestHandler<ListSuppliersQuery, GridResult<SupplierDto>>
{
    private const string DefaultSort = "company_name";

    /// <inheritdoc />
    public Task<GridResult<SupplierDto>> Handle(ListSuppliersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<Supplier> Filter(IQueryable<Supplier> query, ListSuppliersQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            query = query.Where(s =>
                s.CompanyName.ToLowerInvariant().Contains(term, StringComparison.Ordinal)
                || s.SupplierCode.ToLowerInvariant().Contains(term, StringComparison.Ordinal)
                || (s.VatNumber != null && s.VatNumber.ToLowerInvariant().Contains(term, StringComparison.Ordinal)));
        }

        if (request.AvlOnly)
        {
            query = query.Where(s => s.IsApprovedVendor);
        }

        if (request.CategoryId is { } category)
        {
            query = query.Where(s => s.SupplierCategoryId == category);
        }

        return query;
    }

    private static IOrderedQueryable<Supplier> Order(IQueryable<Supplier> query, string? sort)
    {
        var requested = string.IsNullOrWhiteSpace(sort) ? DefaultSort : sort.Trim();
        var descending = requested.StartsWith('-', StringComparison.Ordinal);
        return requested.TrimStart('-') switch
        {
            "supplier_code" => descending ? query.OrderByDescending(s => s.SupplierCode) : query.OrderBy(s => s.SupplierCode),
            "created_at" => descending ? query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt),
            "rating" => descending ? query.OrderByDescending(s => s.Rating) : query.OrderBy(s => s.Rating),
            "credit_limit" => descending ? query.OrderByDescending(s => (double)s.CreditLimit) : query.OrderBy(s => (double)s.CreditLimit),
            "company_name" => descending ? query.OrderByDescending(s => s.CompanyName) : query.OrderBy(s => s.CompanyName),
            _ => query.OrderBy(s => s.CompanyName),
        };
    }

    private async Task<GridResult<SupplierDto>> HandleCoreAsync(ListSuppliersQuery request, CancellationToken cancellationToken)
    {
        var ordered = Order(Filter(suppliers.Query(), request), request.Sort).ThenBy(s => s.Id);
        var page = await gridQuery.ExecuteAsync(ordered, SupplierListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var ids = page.Page?.Items.Select(s => s.SupplierCategoryId).OfType<Guid>().Distinct().ToList() ?? [];
        var found = ids.Count == 0 ? [] : await categories.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var byId = found.ToDictionary(c => c.Id);
        return page.Map(s => SupplierPresenter.Map(s, s.SupplierCategoryId is { } id ? byId.GetValueOrDefault(id) : null));
    }
}
