// <copyright file="ChangeOrderStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Loads change orders with their steps and links, and applies the form to them.</summary>
/// <param name="orders">The orders.</param>
/// <param name="approvals">The approval steps.</param>
/// <param name="items">The affected items.</param>
/// <param name="boms">The affected bills.</param>
public sealed class ChangeOrderStore(
    IRepository<ChangeOrder> orders,
    IRepository<ChangeApproval> approvals,
    IRepository<AffectedItem> items,
    IRepository<AffectedBom> boms)
{
    /// <summary>Reads an order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The found record.</returns>
    /// <exception cref="EntityNotFoundException">The order does not exist.</exception>
    public async Task<ChangeOrder> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.ChangeOrderNotFound();

    /// <summary>Lists the steps and sign-offs of an order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows in the order of the flow.</returns>
    public async Task<IReadOnlyList<ChangeApproval>> ListApprovalsAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var rows = await approvals.ListAsync(a => a.ChangeOrderId == orderId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(a => a.Sequence).ThenBy(a => a.Department, StringComparer.Ordinal)];
    }

    /// <summary>Lists the affected items of an order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items.</returns>
    public async Task<IReadOnlyList<AffectedItem>> ListItemsAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(a => a.ChangeOrderId == orderId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(a => a.Id)];
    }

    /// <summary>Lists the affected bills of an order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bills.</returns>
    public async Task<IReadOnlyList<AffectedBom>> ListBomsAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var rows = await boms.ListAsync(a => a.ChangeOrderId == orderId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(a => a.Id)];
    }

    /// <summary>Fails unless the order affects at least one item or bill.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The order affects nothing.</exception>
    public async Task EnsureAffectsSomethingAsync(Guid orderId, CancellationToken cancellationToken)
    {
        if (!await items.AnyAsync(a => a.ChangeOrderId == orderId, cancellationToken).ConfigureAwait(false)
            && !await boms.AnyAsync(a => a.ChangeOrderId == orderId, cancellationToken).ConfigureAwait(false))
        {
            throw PlmErrors.OrderAffectedRequired();
        }
    }

    /// <summary>Fails when another order has the code.</summary>
    /// <param name="code">The code.</param>
    /// <param name="ignoreId">The order being changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The code is taken.</exception>
    public async Task EnsureCodeFreeAsync(string code, Guid ignoreId, CancellationToken cancellationToken)
    {
        if (await orders.AnyAsync(o => o.Code == code && o.Id != ignoreId, cancellationToken).ConfigureAwait(false))
        {
            throw PlmErrors.ChangeOrderCodeTaken(code);
        }
    }

    /// <summary>Replaces the approvers, affected items and affected bills that were sent.</summary>
    /// <param name="order">The order.</param>
    /// <param name="form">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReplaceLinksAsync(ChangeOrder order, ChangeOrderFields form, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(form);
        return ReplaceCoreAsync(order, form, cancellationToken);
    }

    /// <summary>Removes the steps and links of an order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RemoveLinksAsync(Guid orderId, CancellationToken cancellationToken)
    {
        await RemoveAsync(approvals, a => a.ChangeOrderId == orderId, cancellationToken).ConfigureAwait(false);
        await RemoveAsync(items, a => a.ChangeOrderId == orderId, cancellationToken).ConfigureAwait(false);
        await RemoveAsync(boms, a => a.ChangeOrderId == orderId, cancellationToken).ConfigureAwait(false);
    }

    private static async Task RemoveAsync<T>(IRepository<T> repository, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken)
        where T : class, IEntity
    {
        foreach (var row in await repository.ListAsync(predicate, cancellationToken).ConfigureAwait(false))
        {
            repository.Remove(row);
        }
    }

    private async Task ReplaceCoreAsync(ChangeOrder order, ChangeOrderFields form, CancellationToken cancellationToken)
    {
        var orderId = order.Id;
        if (form.Approvers.Value is { } approvers)
        {
            await RemoveAsync(approvals, a => a.ChangeOrderId == orderId, cancellationToken).ConfigureAwait(false);
            for (var index = 0; index < approvers.Count; index++)
            {
                var step = new ChangeApproval { ChangeOrderId = orderId, ApproverId = Guid.Parse(approvers[index]), Sequence = index + 1 };
                await approvals.AddAsync(step, cancellationToken).ConfigureAwait(false);
            }
        }

        if (form.AffectedItems.Value is { } lines)
        {
            await RemoveAsync(items, a => a.ChangeOrderId == orderId, cancellationToken).ConfigureAwait(false);
            foreach (var line in lines)
            {
                var item = new AffectedItem
                {
                    ChangeOrderId = orderId,
                    ItemId = line.MfgItemId.Value!.Value,
                    ToRevision = line.ToRevision.Value!,
                    ChangeSummary = line.ChangeSummary.Value,
                    DispositionRule = line.DispositionRule.Value,
                    CutoverMode = line.CutoverMode.Value ?? PlmVocabulary.PhaseOutUseUpStock,
                    EffectiveDate = line.EffectiveDate.Value,
                    LotSerialCutover = line.LotSerialCutover.Value,
                };
                await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            }
        }

        if (form.AffectedBoms.Value is { } bills)
        {
            await RemoveAsync(boms, a => a.ChangeOrderId == orderId, cancellationToken).ConfigureAwait(false);
            foreach (var bill in bills)
            {
                await boms.AddAsync(new AffectedBom { ChangeOrderId = orderId, BomId = bill.BomId.Value!.Value, Note = bill.Note.Value }, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
