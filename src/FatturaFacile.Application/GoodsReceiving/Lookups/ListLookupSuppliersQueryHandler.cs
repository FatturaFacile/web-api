// <copyright file="ListLookupSuppliersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// Handles <see cref="ListLookupSuppliersQuery"/> (Laravel "GoodsReceivingLookupService::suppliers").
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListLookupSuppliersQueryHandler(IRepository<Supplier> suppliers, IQueryExecutor executor)
    : IRequestHandler<ListLookupSuppliersQuery, IReadOnlyList<SupplierLookupDto>>
{
    /// <summary>The most suppliers an answer carries.</summary>
    public const int Limit = 25;

    /// <inheritdoc/>
    public Task<IReadOnlyList<SupplierLookupDto>> Handle(ListLookupSuppliersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var source = suppliers.Query();
        if (!string.IsNullOrWhiteSpace(request.Query))
        {
            var like = request.Query.Trim().ToLowerInvariant();
            source = source.Where(s => s.CompanyName.ToLowerInvariant().Contains(like) || s.SupplierCode.ToLowerInvariant().Contains(like));
        }

        return executor.ToListAsync(
            source.OrderBy(s => s.CompanyName).Take(Limit).Select(s => new SupplierLookupDto(s.Id, s.SupplierCode, s.CompanyName)),
            cancellationToken);
    }
}
