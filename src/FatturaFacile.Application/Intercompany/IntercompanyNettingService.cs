// <copyright file="IntercompanyNettingService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Netting of the open intercompany items of two entities. The documents each issued to the other offset each other up to
/// the smaller side; the rest is what one entity still pays. A proposal is a draft that changes nothing; confirming it
/// settles the offset on the oldest documents first, on both sides.
/// </summary>
/// <param name="repositories">The netting records.</param>
/// <param name="settings">The group settings.</param>
/// <param name="rates">The exchange rates.</param>
/// <param name="mirrors">The writer of the mirrors.</param>
/// <param name="log">The synchronisation log.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class IntercompanyNettingService(
    IntercompanyNettingRepositories repositories,
    IntercompanySettingsStore settings,
    ConsolidationRates rates,
    IntercompanyMirrorPayments mirrors,
    IntercompanySyncLog log,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    /// <summary>Proposes the netting of two entities of a group.</summary>
    /// <param name="group">The group.</param>
    /// <param name="command">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft run.</returns>
    /// <exception cref="BusinessRuleViolationException">When netting is off, the entities are the same or a rate is missing.</exception>
    public Task<IntercompanyNettingRun> ProposeAsync(ConsolidationGroup group, ProposeIntercompanyNettingCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(command);
        return ProposeCoreAsync(group, command, cancellationToken);
    }

    /// <summary>Applies a draft netting.</summary>
    /// <param name="run">The tracked run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the offset is applied.</returns>
    /// <exception cref="ConflictException">When the run is not a draft or its documents changed.</exception>
    public Task ConfirmAsync(IntercompanyNettingRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return ConfirmCoreAsync(run, cancellationToken);
    }

    /// <summary>Cancels a draft netting.</summary>
    /// <param name="run">The tracked run.</param>
    /// <param name="reason">Why.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the run is cancelled.</returns>
    /// <exception cref="ConflictException">When the run is not a draft.</exception>
    public Task CancelAsync(IntercompanyNettingRun run, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(reason);
        EnsureDraft(run);
        run.Status = IntercompanyVocabulary.Cancelled;
        run.CancelReason = reason;
        run.Version++;
        return unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static void EnsureDraft(IntercompanyNettingRun run)
    {
        if (!string.Equals(run.Status, IntercompanyVocabulary.Draft, StringComparison.Ordinal))
        {
            throw IntercompanyErrors.NettingNotDraft();
        }
    }

    private static decimal OpenAmount(IntercompanyTransactionLink link)
    {
        var open = Math.Abs(link.GrossAmount) - link.SyncedPaidAmount;
        return string.Equals(link.DocumentType, IntercompanyVocabulary.CreditNote, StringComparison.Ordinal) ? -open : open;
    }

    private static string Direction(decimal net, bool rounding)
    {
        var owing = net > 0m ? IntercompanyVocabulary.BPaysA : IntercompanyVocabulary.APaysB;
        return rounding ? IntercompanyVocabulary.Balanced : owing;
    }

    private static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    private static bool IsOpen(IntercompanyTransactionLink link) =>
        (string.Equals(link.Status, IntercompanyVocabulary.Drafted, StringComparison.Ordinal) || string.Equals(link.Status, IntercompanyVocabulary.Confirmed, StringComparison.Ordinal))
        && !string.Equals(link.PaymentStatus, IntercompanyVocabulary.Paid, StringComparison.Ordinal);

    private async Task<IReadOnlyList<IntercompanyTransactionLink>> OpenLinksAsync(Guid groupId, Guid source, Guid mirror, DateOnly asOf, CancellationToken cancellationToken)
    {
        var rows = await repositories.Links.ListAsync(
            l => l.GroupId == groupId && l.SourceTenantId == source && l.MirrorTenantId == mirror && l.DocumentDate <= asOf,
            cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(l => IsOpen(l) && OpenAmount(l) != 0m).OrderBy(l => l.DocumentDate).ThenBy(l => l.SourceDocumentNumber, StringComparer.Ordinal)];
    }

    private async Task<decimal> RateAsync(string from, string to, DateOnly date, CancellationToken cancellationToken)
    {
        try
        {
            return await rates.RateAsync(from, to, date, cancellationToken).ConfigureAwait(false);
        }
        catch (BusinessRuleViolationException exception) when (string.Equals(exception.Code, InvoiceExchangeRateFreezer.MissingCode, StringComparison.Ordinal))
        {
            throw IntercompanyErrors.RateMissing(exception.Message);
        }
    }

    private async Task<IntercompanyNettingRun> ProposeCoreAsync(ConsolidationGroup group, ProposeIntercompanyNettingCommand command, CancellationToken cancellationToken)
    {
        var entityA = command.EntityATenantId!.Value;
        var entityB = command.EntityBTenantId!.Value;
        var asOf = command.AsOfDate!.Value;
        var options = await settings.ForGroupAsync(group, cancellationToken).ConfigureAwait(false);
        if (!options.NettingEnabled)
        {
            throw IntercompanyErrors.NettingDisabled();
        }

        var sideA = await OpenLinksAsync(group.Id, entityA, entityB, asOf, cancellationToken).ConfigureAwait(false);
        var sideB = await OpenLinksAsync(group.Id, entityB, entityA, asOf, cancellationToken).ConfigureAwait(false);
        var currency = (command.Currency ?? sideA.Concat(sideB).FirstOrDefault()?.Currency ?? group.GroupCurrency).ToUpperInvariant();
        var run = new IntercompanyNettingRun
        {
            GroupId = group.Id,
            EntityATenantId = entityA,
            EntityBTenantId = entityB,
            AsOfDate = asOf,
            Currency = currency,
        };
        run.AssignTenant(group.TenantId);
        run.EnsureIdentity();

        var (totalA, varianceA) = await AddItemsAsync(run, IntercompanyVocabulary.SideA, sideA, cancellationToken).ConfigureAwait(false);
        var (totalB, varianceB) = await AddItemsAsync(run, IntercompanyVocabulary.SideB, sideB, cancellationToken).ConfigureAwait(false);
        var net = totalA - totalB;
        var rounding = Math.Abs(net) <= options.AmountTolerance;
        run.ReceivableTotal = totalA;
        run.PayableTotal = totalB;
        run.NetAmount = rounding ? 0m : Math.Abs(net);
        run.NetDirection = Direction(net, rounding);
        run.FxVariance = varianceA + varianceB;
        run.AmountVariance = rounding ? Math.Abs(net) : 0m;
        await repositories.Runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return run;
    }

    private async Task<(decimal Total, decimal Variance)> AddItemsAsync(IntercompanyNettingRun run, string side, IReadOnlyList<IntercompanyTransactionLink> links, CancellationToken cancellationToken)
    {
        var total = 0m;
        var variance = 0m;
        for (var position = 0; position < links.Count; position++)
        {
            var link = links[position];
            var open = OpenAmount(link);
            var rate = await RateAsync(link.Currency, run.Currency, run.AsOfDate, cancellationToken).ConfigureAwait(false);
            var converted = Round(open * rate);
            var difference = string.Equals(link.Currency, run.Currency, StringComparison.OrdinalIgnoreCase) ? 0m : converted - open;
            var item = new IntercompanyNettingItem
            {
                NettingRunId = run.Id,
                Position = position,
                TransactionId = link.Id,
                Side = side,
                DocumentNumber = link.SourceDocumentNumber,
                Currency = link.Currency,
                OpenAmount = open,
                FxRate = rate,
                Variance = difference,
            };
            item.AssignTenant(run.TenantId);
            await repositories.Items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            total += converted;
            variance += difference;
        }

        return (total, variance);
    }

    private async Task ConfirmCoreAsync(IntercompanyNettingRun run, CancellationToken cancellationToken)
    {
        EnsureDraft(run);
        var stored = await repositories.Items.ListAsync(i => i.NettingRunId == run.Id, cancellationToken).ConfigureAwait(false);
        await EnsureCurrentAsync(stored, cancellationToken).ConfigureAwait(false);
        var offset = Math.Min(run.ReceivableTotal, run.PayableTotal);
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            foreach (var side in new[] { IntercompanyVocabulary.SideA, IntercompanyVocabulary.SideB })
            {
                var remaining = offset;
                foreach (var row in stored.Where(i => string.Equals(i.Side, side, StringComparison.Ordinal)).OrderBy(i => i.Position))
                {
                    var capacity = Round(row.OpenAmount * row.FxRate);
                    if (capacity <= 0m || remaining <= 0m)
                    {
                        continue;
                    }

                    var applied = Math.Min(capacity, remaining);
                    remaining -= applied;
                    var native = applied == capacity ? row.OpenAmount : Round(applied / row.FxRate);
                    await SettleAsync(row, applied, native, cancellationToken).ConfigureAwait(false);
                }
            }

            run.Status = IntercompanyVocabulary.Confirmed;
            run.ConfirmedAt = clock.UtcNow;
            run.Version++;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Refuses a document paid, reversed or netted elsewhere since the proposal, which would be settled twice.</summary>
    /// <param name="stored">The items of the proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the documents are still as proposed.</returns>
    /// <exception cref="ConflictException">When a document changed.</exception>
    private async Task EnsureCurrentAsync(IReadOnlyList<IntercompanyNettingItem> stored, CancellationToken cancellationToken)
    {
        var ids = stored.Where(i => i.TransactionId is not null).Select(i => i.TransactionId!.Value).ToArray();
        var links = ids.Length == 0
            ? []
            : await repositories.Links.ListAsync(l => ids.Contains(l.Id), cancellationToken).ConfigureAwait(false);
        var byId = links.ToDictionary(l => l.Id);
        if (stored.Any(i => i.TransactionId is not { } id || !byId.TryGetValue(id, out var link) || !IsOpen(link) || OpenAmount(link) != i.OpenAmount))
        {
            throw IntercompanyErrors.StaleVersion();
        }
    }

    private async Task SettleAsync(IntercompanyNettingItem row, decimal applied, decimal native, CancellationToken cancellationToken)
    {
        var link = await repositories.Links.GetByIdAsync(row.TransactionId!.Value, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        var item = await repositories.Items.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        var gross = Math.Abs(link.GrossAmount);
        var paid = Math.Min(link.SyncedPaidAmount + native, gross);
        await mirrors.ApplyAsync(link.MirrorTenantId, link.MirrorDocumentId ?? throw IntercompanyErrors.MirrorNotAvailable(), paid, cancellationToken).ConfigureAwait(false);
        item.AppliedAmount = applied;
        link.SyncedPaidAmount = paid;
        link.PaymentStatus = IntercompanyPaymentRules.StateOf(paid, gross);
        link.Version++;
        var context = new Dictionary<string, object?>(StringComparer.Ordinal) { ["netting_item_id"] = item.Id, ["applied_native"] = IntercompanyNumbers.Amount(native) };
        await log.RecordAsync(link, IntercompanyVocabulary.NettingApplied, context, cancellationToken, applied).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
