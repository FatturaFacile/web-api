// <copyright file="RfqLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Reads the records an RFQ shows next to its own data: supplier names, buyer names and the requisition lines converted into
/// the RFQ.
/// </summary>
/// <param name="suppliers">The supplier repository.</param>
/// <param name="users">The user directory.</param>
/// <param name="links">The requisition document links.</param>
/// <param name="requisitions">The requisition repository.</param>
public sealed class RfqLookups(
    IRepository<Supplier> suppliers,
    IUserDirectory users,
    IRepository<RequisitionDocumentLink> links,
    IRepository<PurchaseRequisition> requisitions)
{
    /// <summary>
    /// Loads suppliers by identifier.
    /// </summary>
    /// <param name="ids">The supplier identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suppliers found, by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, Supplier>> SuppliersAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return SuppliersCoreAsync([.. ids.Distinct()], cancellationToken);
    }

    /// <summary>
    /// Loads the names of users.
    /// </summary>
    /// <param name="ids">The user identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names of the users found, by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> UserNamesAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return UserNamesCoreAsync([.. ids.Distinct()], cancellationToken);
    }

    /// <summary>
    /// Loads the requisition lines converted into RFQs.
    /// </summary>
    /// <param name="rfqIds">The RFQ identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The links of each RFQ.</returns>
    public Task<IReadOnlyDictionary<Guid, IReadOnlyList<RfqSourceLinkDto>>> LinksAsync(IReadOnlyList<Guid> rfqIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfqIds);
        return LinksCoreAsync(rfqIds, cancellationToken);
    }

    private static IReadOnlyList<RfqSourceLinkDto> Present(IEnumerable<RequisitionDocumentLink> rows, Dictionary<Guid, string> numbers) =>
        [.. rows.Select(l => new RfqSourceLinkDto(l.Id, l.PurchaseRequisitionId, l.PurchaseRequisitionLineId, numbers.GetValueOrDefault(l.PurchaseRequisitionId), l.TargetDocumentLineId, ProcurementDecimal.Text(l.ConvertedQuantity, 4)))];

    private async Task<IReadOnlyDictionary<Guid, Supplier>> SuppliersCoreAsync(List<Guid> wanted, CancellationToken cancellationToken)
    {
        var rows = await suppliers.ListAsync(s => wanted.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(s => s.Id);
    }

    private async Task<IReadOnlyDictionary<Guid, string>> UserNamesCoreAsync(List<Guid> wanted, CancellationToken cancellationToken)
    {
        var names = new Dictionary<Guid, string>();
        foreach (var id in wanted)
        {
            if (await users.FindAsync(id, cancellationToken).ConfigureAwait(false) is { } user)
            {
                names[id] = user.Name;
            }
        }

        return names;
    }

    private async Task<IReadOnlyDictionary<Guid, IReadOnlyList<RfqSourceLinkDto>>> LinksCoreAsync(IReadOnlyList<Guid> rfqIds, CancellationToken cancellationToken)
    {
        var rows = await links.ListAsync(l => l.TargetDocumentType == RequisitionDocumentLink.RfqTarget && rfqIds.Contains(l.TargetDocumentId), cancellationToken).ConfigureAwait(false);
        var requisitionIds = rows.Select(l => l.PurchaseRequisitionId).Distinct().ToList();
        var numbers = (await requisitions.ListAsync(r => requisitionIds.Contains(r.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(r => r.Id, r => r.RequisitionNumber);
        return rows
            .GroupBy(l => l.TargetDocumentId)
            .ToDictionary(g => g.Key, g => Present(g, numbers));
    }
}
