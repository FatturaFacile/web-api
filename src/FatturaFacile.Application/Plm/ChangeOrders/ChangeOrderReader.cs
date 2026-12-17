// <copyright file="ChangeOrderReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Builds the responses of change orders.</summary>
/// <param name="store">The store.</param>
/// <param name="items">The items.</param>
/// <param name="boms">The bills of materials.</param>
/// <param name="users">The users.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ChangeOrderReader(
    ChangeOrderStore store,
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IUserDirectory users,
    IMapper mapper)
{
    /// <summary>Describes one order.</summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    public Task<ChangeOrderDto> DescribeAsync(ChangeOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return DescribeCoreAsync(order, [], cancellationToken);
    }

    /// <summary>Describes orders.</summary>
    /// <param name="orders">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The responses in the same order.</returns>
    public Task<IReadOnlyList<ChangeOrderDto>> DescribeAllAsync(IReadOnlyCollection<ChangeOrder> orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orders);
        return DescribeAllCoreAsync(orders, cancellationToken);
    }

    private static JsonElement Matrix(IReadOnlyList<ChangeApproval> rows)
    {
        var matrix = PlmVocabulary.ApprovalDepartments.ToDictionary(
            department => department,
            department =>
            {
                var row = rows.FirstOrDefault(a => string.Equals(a.Department, department, StringComparison.Ordinal));
                return new DepartmentSignoffDto
                {
                    Department = department,
                    Status = row?.Status ?? ChangeOrderVocabulary.StepPending,
                    ActorId = row?.ApproverId,
                    ActorRole = row?.ActorRole,
                    DecidedAt = row?.DecidedAt,
                    Comment = row?.Comment,
                    SignOffHash = row?.SignOffHash,
                };
            },
            StringComparer.Ordinal);
        return JsonSerializer.SerializeToElement(matrix, PlmJson.Options);
    }

    private async Task<IReadOnlyList<ChangeOrderDto>> DescribeAllCoreAsync(IReadOnlyCollection<ChangeOrder> orders, CancellationToken cancellationToken)
    {
        var names = new Dictionary<Guid, string?>();
        var result = new List<ChangeOrderDto>(orders.Count);
        foreach (var order in orders)
        {
            result.Add(await DescribeCoreAsync(order, names, cancellationToken).ConfigureAwait(false));
        }

        return result;
    }

    private async Task<ChangeOrderDto> DescribeCoreAsync(ChangeOrder order, Dictionary<Guid, string?> names, CancellationToken cancellationToken)
    {
        var rows = await store.ListApprovalsAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var approvals = new List<ChangeApprovalDto>(rows.Count);
        foreach (var row in rows)
        {
            if (!names.TryGetValue(row.ApproverId, out var name))
            {
                name = (await users.FindAsync(row.ApproverId, cancellationToken).ConfigureAwait(false))?.Name;
                names[row.ApproverId] = name;
            }

            approvals.Add(mapper.Map<ChangeApprovalDto>(row) with { ApproverName = name });
        }

        var affected = await store.ListItemsAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var itemIds = affected.Select(a => a.ItemId).ToList();
        var foundItems = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var links = await store.ListBomsAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var bomIds = links.Select(a => a.BomId).ToList();
        var foundBoms = (await boms.ListAsync(b => bomIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id);
        return mapper.Map<ChangeOrderDto>(order) with
        {
            ApprovalsMatrixJson = Matrix(rows),
            Approvals = approvals,
            AffectedItems =
            [
                .. affected.Select(a => mapper.Map<AffectedItemDto>(a) with
                {
                    ItemCode = foundItems.GetValueOrDefault(a.ItemId)?.ItemCode,
                    ItemName = foundItems.GetValueOrDefault(a.ItemId)?.Name,
                }),
            ],
            AffectedBoms =
            [
                .. links.Select(a =>
                {
                    var bom = foundBoms.GetValueOrDefault(a.BomId);
                    return mapper.Map<AffectedBomDto>(a) with { BomNumber = bom?.BomNumber, BomName = bom?.Name, BomRevision = bom?.Revision, BomStatus = bom?.Status };
                }),
            ],
        };
    }
}
