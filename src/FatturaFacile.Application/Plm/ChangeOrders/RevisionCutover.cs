// <copyright file="RevisionCutover.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Application.Plm.Revisions;
using FatturaFacile.Application.Plm.WhereUsed;
using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Releases the revisions of a change order and applies the stock disposition.</summary>
/// <param name="store">The store.</param>
/// <param name="lifecycle">The revision changes.</param>
/// <param name="stock">The stock effects.</param>
/// <param name="gate">The release conditions.</param>
/// <param name="production">The open production orders.</param>
/// <param name="bomActivator">The activation of the bills of materials.</param>
/// <param name="clock">The clock.</param>
public sealed class RevisionCutover(
    ChangeOrderStore store,
    RevisionLifecycle lifecycle,
    CutoverStock stock,
    IRevisionReleaseGate gate,
    IPlmOpenProductionOrders production,
    AffectedBomActivator bomActivator,
    IDateTimeProvider clock)
{
    /// <summary>Marks the order implemented and numbers the change notice.</summary>
    /// <param name="order">The order.</param>
    /// <param name="now">The time.</param>
    public static void Release(ChangeOrder order, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(order);
        order.Status = ChangeOrderVocabulary.Implemented;
        order.WorkflowStage = ChangeOrderVocabulary.StageReleased;
        order.ImplementedAt = now;
        order.EcnNumber ??= NoticeNumber(order, now);
        order.EcnReleasedAt = now;
    }

    /// <summary>Releases a new revision per affected item; an existing label is refused.</summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ImplementAsync(ChangeOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return ImplementCoreAsync(order, cancellationToken);
    }

    /// <summary>
    /// Releases the revisions, drawing on an existing draft when there is one, disposes of the old stock and activates the
    /// draft bills of materials of the order.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="immediate">Whether the old stock is blocked at once.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ExecuteAsync(ChangeOrder order, bool immediate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return ExecuteCoreAsync(order, immediate, cancellationToken);
    }

    private static string NoticeNumber(ChangeOrder order, DateTime now) =>
        string.Create(CultureInfo.InvariantCulture, $"ECN-{now:yyyyMMdd}-{order.Id.ToString("N")[^6..].ToUpperInvariant()}");

    private async Task ImplementCoreAsync(ChangeOrder order, CancellationToken cancellationToken)
    {
        foreach (var affected in await store.ListItemsAsync(order.Id, cancellationToken).ConfigureAwait(false))
        {
            if (await lifecycle.FindAsync(affected.ItemId, affected.ToRevision, cancellationToken).ConfigureAwait(false) is not null)
            {
                throw PlmErrors.RevisionExists(affected.ToRevision);
            }

            var previous = await lifecycle.RetireAsync(affected.ItemId, keepInUse: false, immediate: true, cancellationToken).ConfigureAwait(false);
            var revision = await lifecycle.ReleaseTargetAsync(order, affected, target: null, previous, cancellationToken).ConfigureAwait(false);
            await lifecycle.LinkAsync(affected, previous, revision, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task ExecuteCoreAsync(ChangeOrder order, bool immediate, CancellationToken cancellationToken)
    {
        var released = new List<object>();
        var quarantined = 0;
        var obsoleted = 0;
        foreach (var affected in await store.ListItemsAsync(order.Id, cancellationToken).ConfigureAwait(false))
        {
            var rule = affected.DispositionRule ?? order.ExistingStockDispositionRule;
            var blockNow = immediate || string.Equals(rule, ChangeOrderVocabulary.ScrapImmediately, StringComparison.Ordinal);
            var stockItemId = await lifecycle.StockItemOfAsync(affected.ItemId, cancellationToken).ConfigureAwait(false);
            var onHand = await stock.OnHandAsync(stockItemId, cancellationToken).ConfigureAwait(false);
            var target = await lifecycle.FindAsync(affected.ItemId, affected.ToRevision, cancellationToken).ConfigureAwait(false);
            if (target is not null)
            {
                if (!string.Equals(target.Status, PlmVocabulary.Draft, StringComparison.Ordinal))
                {
                    throw PlmErrors.RevisionNotDraft();
                }

                await gate.EnsureReleasableAsync(target.Id, cancellationToken).ConfigureAwait(false);
            }

            var useUp = !blockNow && string.Equals(rule, ChangeOrderVocabulary.UseUpStock, StringComparison.Ordinal) && onHand > 0m;
            var previous = await lifecycle.RetireAsync(affected.ItemId, useUp, blockNow, cancellationToken).ConfigureAwait(false);
            var mes = useUp ? 0 : previous.Count;
            var lots = 0;
            if (blockNow)
            {
                lots = await stock.BlockAsync(stockItemId, order.Code, cancellationToken).ConfigureAwait(false);
                mes += (await production.ListAsync([affected.ItemId], cancellationToken).ConfigureAwait(false)).Count;
            }

            var revision = await lifecycle.ReleaseTargetAsync(order, affected, target, previous, cancellationToken).ConfigureAwait(false);
            affected.CutoverMode = blockNow ? "ImmediateSafetyCutover" : PlmVocabulary.PhaseOutUseUpStock;
            affected.LotSerialCutover ??= order.LotSerialCutoverCode;
            affected.QuarantinedLotsCount = lots;
            affected.MesDrawingsObsoletedCount = mes;
            await lifecycle.LinkAsync(affected, previous, revision, cancellationToken).ConfigureAwait(false);
            quarantined += lots;
            obsoleted += mes;
            released.Add(new
            {
                MfgItemId = affected.ItemId,
                RevisionId = revision.Id,
                revision.Revision,
                DispositionRule = rule,
                OnHandAtCutover = onHand,
                ReworkRequired = string.Equals(rule, ChangeOrderVocabulary.ReworkInHouse, StringComparison.Ordinal),
            });
        }

        await bomActivator.ActivateAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        order.EcnNumber ??= NoticeNumber(order, now);
        order.CutoverSummaryJson = JsonSerializer.Serialize(
            new
            {
                order.EcnNumber,
                ImmediateSafetyCutover = immediate,
                QuarantinedLotsCount = quarantined,
                MesDrawingsObsoletedCount = obsoleted,
                ReleasedRevisions = released,
                DepartmentsVerified = PlmVocabulary.ApprovalDepartments,
                ExecutedAt = DateTime.SpecifyKind(now, DateTimeKind.Utc),
            },
            PlmJson.Options);
    }
}
