// <copyright file="SupplierReturnAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Builds the views of the returns to the supplier: their lines and the name of the supplier.
/// </summary>
/// <param name="lines">The lines.</param>
/// <param name="suppliers">The suppliers.</param>
public sealed class SupplierReturnAssembler(IRepository<SupplierReturnLine> lines, IRepository<Supplier> suppliers)
{
    /// <summary>
    /// Builds the views of some returns.
    /// </summary>
    /// <param name="returns">The returns.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the returns.</returns>
    public Task<IReadOnlyList<SupplierReturnDto>> BuildAsync(IReadOnlyCollection<SupplierReturn> returns, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(returns);
        return BuildCoreAsync(returns, cancellationToken);
    }

    private static SupplierReturnDto Build(SupplierReturn r, string? supplierName, IReadOnlyList<SupplierReturnLineDto> rows) =>
        new(
            r.Id,
            r.ReturnNumber,
            r.Status,
            r.SupplierId,
            supplierName,
            r.WarehouseId,
            r.RmaId,
            r.ReasonCode,
            r.Carrier,
            r.TrackingNumber,
            r.Currency,
            r.CreditExpected,
            r.CreditReceived,
            r.ShippedAt,
            r.CreditedAt,
            r.ClosedAt,
            r.CancelledAt,
            r.Notes,
            SupplierReturnStatuses.From(r.Status),
            rows,
            r.CreatedAt,
            r.UpdatedAt);

    private async Task<IReadOnlyList<SupplierReturnDto>> BuildCoreAsync(IReadOnlyCollection<SupplierReturn> returns, CancellationToken cancellationToken)
    {
        var ids = returns.Select(r => r.Id).ToList();
        var supplierIds = returns.Select(r => r.SupplierId).Distinct().ToList();
        var lineRows = (await lines.ListAsync(l => ids.Contains(l.SupplierReturnId), cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)
            .GroupBy(l => l.SupplierReturnId)
            .ToDictionary(g => g.Key, g => g.Select(SupplierReturnLineDto.From).ToList());
        var supplierRows = (await suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);
        return
        [
            .. returns.Select(r =>
            {
                _ = supplierRows.TryGetValue(r.SupplierId, out var supplier);
                return Build(r, supplier?.CompanyName, lineRows.GetValueOrDefault(r.Id) ?? []);
            }),
        ];
    }
}
