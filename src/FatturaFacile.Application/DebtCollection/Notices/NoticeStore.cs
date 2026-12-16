// <copyright file="NoticeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Proposals;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Saves the records of a notice: the notice, its lines and the charge item it posts to the customer ledger.</summary>
/// <param name="notices">The notices.</param>
/// <param name="lines">The notice lines.</param>
/// <param name="items">The open items.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class NoticeStore(
    IRepository<DunningNotice> notices,
    IRepository<DunningNoticeLine> lines,
    IRepository<ReceivableOpenItem> items,
    IUnitOfWork unitOfWork)
{
    /// <summary>Adds a notice and saves it, so that it has its identifier.</summary>
    /// <param name="notice">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the notice is saved.</returns>
    public async Task AddAsync(DunningNotice notice, CancellationToken cancellationToken)
    {
        await notices.AddAsync(notice, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Adds the lines of a notice; the caller saves.</summary>
    /// <param name="notice">The notice, already saved.</param>
    /// <param name="drafts">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are added.</returns>
    public Task AddLinesAsync(DunningNotice notice, IReadOnlyList<NoticeLineDraft> drafts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        ArgumentNullException.ThrowIfNull(drafts);
        return AddLinesCoreAsync(notice, drafts, cancellationToken);
    }

    /// <summary>Lists the lines of a notice.</summary>
    /// <param name="noticeId">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<DunningNoticeLine>> LinesOfAsync(Guid noticeId, CancellationToken cancellationToken) =>
        lines.ListAsync(l => l.NoticeId == noticeId, cancellationToken);

    /// <summary>Posts the interest and the fee of a notice to the customer ledger as an open item of its own, and saves it.</summary>
    /// <param name="notice">The notice.</param>
    /// <param name="amount">The interest plus the fee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open item that carries the charge.</returns>
    public Task<Guid> PostChargeAsync(DunningNotice notice, decimal amount, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return PostChargeCoreAsync(notice, amount, cancellationToken);
    }

    /// <summary>Writes off the charge item of a notice that was cancelled; the caller saves.</summary>
    /// <param name="chargeId">The charge item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the item is written off.</returns>
    public async Task WriteOffChargeAsync(Guid chargeId, CancellationToken cancellationToken)
    {
        var charge = await items.GetByIdAsync(chargeId, cancellationToken).ConfigureAwait(false);
        if (charge is null)
        {
            return;
        }

        charge.ApplyBalance(0m, ReceivableStatus.WrittenOff, valueDate: null);
        items.Update(charge);
    }

    /// <summary>Marks a notice as changed; the caller saves.</summary>
    /// <param name="notice">The notice.</param>
    public void Update(DunningNotice notice) => notices.Update(notice);

    /// <summary>Saves the changes.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are saved.</returns>
    public async Task SaveAsync(CancellationToken cancellationToken) => _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    private async Task AddLinesCoreAsync(DunningNotice notice, IReadOnlyList<NoticeLineDraft> drafts, CancellationToken cancellationToken)
    {
        foreach (var draft in drafts)
        {
            var line = new DunningNoticeLine
            {
                NoticeId = notice.Id,
                ReceivableItemId = draft.ReceivableItemId,
                DocumentNumber = draft.DocumentNumber,
                DueDate = draft.DueDate,
                Principal = draft.Principal,
                Interest = draft.Interest,
                InterestDays = draft.InterestDays,
                RatePercent = draft.RatePercent,
            };
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<Guid> PostChargeCoreAsync(DunningNotice notice, decimal amount, CancellationToken cancellationToken)
    {
        var charge = new ReceivableOpenItem(notice.CustomerId, invoiceId: null, sequence: 1);
        charge.Describe(notice.CustomerId, ProposalDataLoader.ChargeDocumentType, notice.Number, notice.Currency, amount, notice.IssuedOn, notice.NewDueDate ?? notice.IssuedOn);
        await items.AddAsync(charge, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return charge.Id;
    }
}
