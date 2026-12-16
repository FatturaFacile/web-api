// <copyright file="LeasePeriodPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Application.LeaseAccounting.Measurement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LeaseAccounting.Posting;

/// <summary>
/// Posts the periods of a lease in order, one transaction and one journal per period, so the periods before a refused one stay
/// posted. The next period is the one after the last posted and a unique index refuses a second posting, so repeating a run
/// never posts twice. The last period closes the lease.
/// </summary>
/// <param name="contracts">The leases.</param>
/// <param name="lines">The schedule rows.</param>
/// <param name="postings">The postings.</param>
/// <param name="ledger">The ledger poster.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LeasePeriodPoster(
    IRepository<LeaseContract> contracts,
    IRepository<LeaseScheduleLine> lines,
    IRepository<LeasePeriodPosting> postings,
    LeaseLedgerPoster ledger,
    IUnitOfWork unitOfWork)
{
    /// <summary>Posts every period that ended on or before a date and was not posted.</summary>
    /// <param name="contractId">The lease.</param>
    /// <param name="through">The last date a period may end on.</param>
    /// <param name="posted">Receives the postings written, also when a later period fails.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task of the postings.</returns>
    /// <exception cref="FieldRuleViolationException">The lease cannot be posted.</exception>
    public Task PostThroughAsync(Guid contractId, DateOnly through, ICollection<LeasePostingDto> posted, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(posted);
        return PostThroughCoreAsync(contractId, through, posted, cancellationToken);
    }

    private async Task PostThroughCoreAsync(Guid contractId, DateOnly through, ICollection<LeasePostingDto> posted, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(contractId, cancellationToken).ConfigureAwait(false) ?? throw LeaseErrors.ContractNotFound();
        if (!string.Equals(contract.Status, LeaseCatalog.Active, StringComparison.Ordinal) || LeaseMeasurer.IsExempt(contract))
        {
            throw LeaseErrors.NotPostable(contract.Status);
        }

        while (await PostNextAsync(contractId, through, cancellationToken).ConfigureAwait(false) is { } posting)
        {
            posted.Add(posting);
        }
    }

    private async Task<LeasePostingDto?> PostNextAsync(Guid contractId, DateOnly through, CancellationToken cancellationToken)
    {
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            try
            {
                var posting = await WriteNextAsync(contractId, through, cancellationToken).ConfigureAwait(false);
                if (posting is not null)
                {
                    _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                    await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
                }

                return posting;
            }
            catch
            {
                unitOfWork.DiscardChanges();
                throw;
            }
        }
    }

    private async Task<LeasePostingDto?> WriteNextAsync(Guid contractId, DateOnly through, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(contractId, cancellationToken).ConfigureAwait(false);
        if (contract is null || !string.Equals(contract.Status, LeaseCatalog.Active, StringComparison.Ordinal))
        {
            return null;
        }

        var next = await postings.CountAsync(p => p.LeaseContractId == contractId, cancellationToken).ConfigureAwait(false) + 1;
        var found = await lines.ListAsync(l => l.LeaseContractId == contractId && l.Status == LeaseCatalog.Scheduled && l.PeriodNumber == next, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || found[0].PeriodEnd > through)
        {
            return null;
        }

        var line = found[0];
        var posting = new LeasePeriodPosting
        {
            LeaseContractId = contractId,
            ScheduleLineId = line.Id,
            PeriodNumber = next,
            PostingDate = line.PeriodEnd,
            JournalEntryId = await ledger.PostPeriodAsync(contract, line, cancellationToken).ConfigureAwait(false),
            Interest = line.Interest,
            Depreciation = line.Depreciation,
            Payment = line.Payment,
        };
        await postings.AddAsync(posting, cancellationToken).ConfigureAwait(false);
        var lineId = line.Id;
        if (!await lines.AnyAsync(l => l.LeaseContractId == contractId && l.Status == LeaseCatalog.Scheduled && l.Id != lineId, cancellationToken).ConfigureAwait(false))
        {
            contract.Status = LeaseCatalog.Expired;
            contracts.Update(contract);
        }

        line.Status = LeaseCatalog.Posted;
        lines.Update(line);
        return new LeasePostingDto(posting.Id, contractId, next, posting.PostingDate, posting.JournalEntryId, LeaseMoney.Text(line.Interest), LeaseMoney.Text(line.Depreciation), LeaseMoney.Text(line.Payment));
    }
}
