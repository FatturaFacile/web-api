// <copyright file="NoticeWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Proposals;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>
/// Creates the dunning notices of the proposal (and, in a later slice, the Italian formal notice), moves the dunning case of every item up
/// one level, optionally posts interest and fees to the customer ledger as a charge item, and cancels a notice that was not sent
/// (Laravel "NoticeService").
/// </summary>
/// <param name="builder">The proposal builder.</param>
/// <param name="contacts">The customers.</param>
/// <param name="levels">The policy levels.</param>
/// <param name="composer">The composer of the text.</param>
/// <param name="tracker">The case tracker.</param>
/// <param name="store">The store of the notice records.</param>
/// <param name="history">The history.</param>
public sealed class NoticeWriter(
    ProposalBuilder builder,
    IRepository<Contact> contacts,
    IRepository<DunningPolicyLevel> levels,
    NoticeComposer composer,
    DunningCaseTracker tracker,
    NoticeStore store,
    DunningHistory history)
{
    /// <summary>Picks the language of a notice: the one asked for, else the document language of the customer, else Italian.</summary>
    /// <param name="contact">The customer.</param>
    /// <param name="requested">The language asked for.</param>
    /// <returns>The language.</returns>
    public static string LocaleFor(Contact contact, string? requested)
    {
        ArgumentNullException.ThrowIfNull(contact);
        foreach (var candidate in new[] { requested, contact.DocumentLanguage })
        {
            if (candidate is not null && DunningTemplateCodes.Locales.Contains(candidate, StringComparer.Ordinal))
            {
                return candidate;
            }
        }

        return DunningTemplateCodes.DefaultLocale;
    }

    /// <summary>Creates the notice of a group of the proposal.</summary>
    /// <param name="group">The group.</param>
    /// <param name="asOf">The date of issue.</param>
    /// <param name="options">How the notice is sent and charged.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved notice.</returns>
    public Task<DunningNotice> GenerateAsync(NoticeGroupInput group, DateOnly asOf, NoticeOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(options);
        return GenerateCoreAsync(group, asOf, options, cancellationToken);
    }

    /// <summary>Saves a notice with its lines, moves the cases and optionally posts the charge.</summary>
    /// <param name="draft">The notice to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved notice.</returns>
    public Task<DunningNotice> PersistAsync(NoticeDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return PersistCoreAsync(draft, cancellationToken);
    }

    /// <summary>Cancels a notice that has not been sent and takes its items back to the level they had before.</summary>
    /// <param name="notice">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the notice is cancelled and saved.</returns>
    public Task CancelAsync(DunningNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return CancelCoreAsync(notice, cancellationToken);
    }

    private static Dictionary<string, object?> Payload(string key, object? value) => new(StringComparer.Ordinal) { [key] = value };

    private async Task<DunningNotice> GenerateCoreAsync(NoticeGroupInput group, DateOnly asOf, NoticeOptions options, CancellationToken cancellationToken)
    {
        var proposal = await builder
            .BuildAsync(new ProposalFilters { CustomerId = group.CustomerId, Currency = group.Currency, ItemIds = group.ReceivableItemIds }, asOf, cancellationToken)
            .ConfigureAwait(false);
        var rows = proposal.Items
            .Where(r => string.Equals(r.Status, ProposalItemDto.Proposed, StringComparison.Ordinal) && r.ProposedLevel == group.Level)
            .ToList();
        var wanted = group.ReceivableItemIds.Distinct().ToList();
        if (rows.Count == 0 || rows.Count != wanted.Count)
        {
            throw DebtNoticeErrors.ItemNotProposable();
        }

        var policyId = rows[0].PolicyId;
        var level = (await levels.ListAsync(l => l.PolicyId == policyId && l.Level == group.Level, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw DebtNoticeErrors.InvalidLevel();
        var contact = await contacts.GetByIdAsync(group.CustomerId, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.CustomerNotFound();
        var draft = new NoticeDraft(
            contact,
            DunningNoticeKinds.Reminder,
            rows[0].Jurisdiction,
            group.Currency,
            group.Level,
            [.. rows.Select(r => new NoticeLineDraft(r.ReceivableItemId, r.DocumentNumber, r.DueDate, r.OpenAmount, r.InterestAmount, r.InterestDays, r.InterestRatePercent))],
            InterestCalculator.Round2(level.FeeAmount),
            asOf,
            asOf.AddDays(level.DeadlineDays),
            options.Channel,
            LocaleFor(contact, options.Locale),
            DunningTemplateCodes.ForLevel(group.Level),
            options.PostCharges);
        return await PersistCoreAsync(draft, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DunningNotice> PersistCoreAsync(NoticeDraft draft, CancellationToken cancellationToken)
    {
        var principal = InterestCalculator.Round2(draft.Lines.Sum(l => l.Principal));
        var interest = InterestCalculator.Round2(draft.Lines.Sum(l => l.Interest));
        var total = InterestCalculator.Round2(principal + interest + draft.Fee);
        var (number, subject, body) = await composer.ComposeAsync(draft, new NoticeTotals(principal, interest, total), cancellationToken).ConfigureAwait(false);
        var notice = new DunningNotice
        {
            Number = number,
            Kind = draft.Kind,
            Level = draft.Level,
            CustomerId = draft.Customer.Id,
            Jurisdiction = draft.Jurisdiction,
            Currency = draft.Currency,
            Principal = principal,
            Interest = interest,
            Fee = draft.Fee,
            Total = total,
            IssuedOn = draft.IssuedOn,
            NewDueDate = draft.NewDueDate,
            Channel = draft.Channel,
            Status = DunningNoticeStatuses.Draft,
            Locale = draft.Locale,
            Subject = subject,
            Body = body,
        };
        await store.AddAsync(notice, cancellationToken).ConfigureAwait(false);
        await store.AddLinesAsync(notice, draft.Lines, cancellationToken).ConfigureAwait(false);
        foreach (var line in draft.Lines)
        {
            await tracker.AdvanceAsync(notice, line.ReceivableItemId, cancellationToken).ConfigureAwait(false);
        }

        if (draft.PostCharges && interest + draft.Fee > 0m)
        {
            notice.ChargeReceivableItemId = await store.PostChargeAsync(notice, InterestCalculator.Round2(interest + draft.Fee), cancellationToken).ConfigureAwait(false);
            store.Update(notice);
        }

        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["kind"] = draft.Kind, ["items"] = draft.Lines.Count };
        await history
            .RecordAsync(new DunningHistoryEntry(draft.Customer.Id, "notice_generated", "notice", notice.Id, draft.Level, total, draft.Currency, details), cancellationToken)
            .ConfigureAwait(false);
        await store.SaveAsync(cancellationToken).ConfigureAwait(false);
        return notice;
    }

    private async Task CancelCoreAsync(DunningNotice notice, CancellationToken cancellationToken)
    {
        if (!DunningNoticeStatuses.Cancellable.Contains(notice.Status, StringComparer.Ordinal))
        {
            throw DebtNoticeErrors.NoticeNotCancellable();
        }

        notice.Status = DunningNoticeStatuses.Cancelled;
        store.Update(notice);
        foreach (var line in await store.LinesOfAsync(notice.Id, cancellationToken).ConfigureAwait(false))
        {
            await tracker.RewindAsync(line.ReceivableItemId, notice.Id, cancellationToken).ConfigureAwait(false);
        }

        if (notice.ChargeReceivableItemId is { } chargeId)
        {
            await store.WriteOffChargeAsync(chargeId, cancellationToken).ConfigureAwait(false);
        }

        await history
            .RecordAsync(new DunningHistoryEntry(notice.CustomerId, "notice_cancelled", "notice", notice.Id, notice.Level, notice.Total, notice.Currency, Payload("number", notice.Number)), cancellationToken)
            .ConfigureAwait(false);
        await store.SaveAsync(cancellationToken).ConfigureAwait(false);
    }
}
