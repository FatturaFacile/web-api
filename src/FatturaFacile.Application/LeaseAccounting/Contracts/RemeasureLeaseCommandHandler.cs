// <copyright file="RemeasureLeaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Application.LeaseAccounting.Measurement;
using FatturaFacile.Application.LeaseAccounting.Posting;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>
/// Handles <see cref="RemeasureLeaseCommand"/>: the liability is measured again on the remaining payments and the difference
/// adjusts the right-of-use asset; a reduction beyond its carrying amount is a gain. A modification or a reassessment uses the
/// revised rate, an index change keeps the original one. The rows before the effective date stay.
/// </summary>
/// <param name="access">The posting permission.</param>
/// <param name="contracts">The leases.</param>
/// <param name="versions">The versions.</param>
/// <param name="lines">The schedule rows.</param>
/// <param name="postings">The period postings.</param>
/// <param name="ledger">The ledger poster.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RemeasureLeaseCommandHandler(
    LeaseAccess access,
    IRepository<LeaseContract> contracts,
    IRepository<LeaseScheduleVersion> versions,
    IRepository<LeaseScheduleLine> lines,
    IRepository<LeasePeriodPosting> postings,
    LeaseLedgerPoster ledger,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<RemeasureLeaseCommand, LeaseVersionDto>
{
    /// <inheritdoc/>
    public Task<LeaseVersionDto> Handle(RemeasureLeaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static int RemainingTerm(RemeasureLeaseCommand request, int currentRemaining)
    {
        var requested = request.RemainingTermMonths.Value ?? currentRemaining;
        return string.Equals(request.Reason.Value, LeaseCatalog.IndexChange, StringComparison.Ordinal) && requested != currentRemaining
            ? throw LeaseErrors.TermFixedForIndex()
            : requested;
    }

    private static decimal DiscountRate(RemeasureLeaseCommand request, LeaseScheduleVersion current)
    {
        var index = string.Equals(request.Reason.Value, LeaseCatalog.IndexChange, StringComparison.Ordinal);
        var rate = index ? current.DiscountRatePercent : request.NewDiscountRatePercent.Value!.Value;
        return index && request.NewDiscountRatePercent.Value is not null ? throw LeaseErrors.RateNotAllowed() : rate;
    }

    private static decimal Payment(LeaseContract contract, LeaseScheduleVersion current, RemeasureLeaseCommand request, int firstPeriod) =>
        request.NewPaymentAmount.Value
        ?? LeaseCalculator.PaymentInForceAt(LeaseMeasurer.Terms(contract, current.PaymentAmount), current.StartPeriodNumber, firstPeriod);

    private static (LeaseScheduleVersion Version, IReadOnlyList<LeaseScheduleLine> Lines) Measure(
        LeaseContract contract,
        LeaseScheduleVersion current,
        RemeasureLeaseCommand request,
        (LeaseScheduleLine Start, int OldEnd) range)
    {
        var first = range.Start.PeriodNumber;
        var last = first - 1 + RemainingTerm(request, range.OldEnd - first + 1);
        var frequency = LeaseCatalog.FrequencyMonths(contract.PaymentFrequency);
        if (last % frequency != 0)
        {
            throw LeaseErrors.RemainingTermMultiple(frequency);
        }

        if (last > LeaseCatalog.MaxTermMonths)
        {
            throw LeaseErrors.TermTooLong("remaining_term_months", LeaseCatalog.MaxTermMonths);
        }

        var rate = DiscountRate(request, current);
        var payment = Payment(contract, current, request, first);
        var plan = LeaseCalculator.PaymentPlan(LeaseMeasurer.Terms(contract, payment), first, last);
        var liability = LeaseCalculator.PresentValue(plan, rate);
        var assetBefore = range.Start.RouOpening;
        var adjustment = LeaseMoney.Round(liability - range.Start.OpeningLiability);

        // An increase adds to the asset; a decrease reduces it down to zero and the rest is a gain.
        var assetAdjustment = Math.Max(adjustment, -assetBefore);
        var assetAfter = LeaseMoney.Round(assetBefore + assetAdjustment);
        var months = LeaseCalculator.DepreciationMonths(first, last, contract.UsefulLifeMonths, contract.PurchaseOptionReasonablyCertain);
        var version = new LeaseScheduleVersion
        {
            LeaseContractId = contract.Id,
            VersionNumber = current.VersionNumber + 1,
            Reason = request.Reason.Value!,
            EffectiveDate = range.Start.PeriodStart,
            StartPeriodNumber = first,
            EndPeriodNumber = last,
            DiscountRatePercent = rate,
            PaymentAmount = payment,
            LiabilityBefore = range.Start.OpeningLiability,
            LiabilityAfter = liability,
            RouBefore = assetBefore,
            RouAfter = assetAfter,
            LiabilityAdjustment = adjustment,
            RouAdjustment = assetAdjustment,
            ResultAmount = LeaseMoney.Round(assetAdjustment - adjustment),
            TotalUndiscounted = LeaseCalculator.TotalPayments(plan),
            Notes = request.Notes.Value,
        };
        var schedule = LeaseCalculator.BuildLines(plan, new LeaseOpening(contract.CommencementDate, rate, liability, assetAfter, months));
        return (version, schedule);
    }

    private async Task<LeaseVersionDto> HandleCoreAsync(RemeasureLeaseCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureCanPostAsync(cancellationToken).ConfigureAwait(false);
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LeaseErrors.ContractNotFound();
        if (LeaseMeasurer.IsExempt(contract))
        {
            throw LeaseErrors.ExemptNotMeasured("status");
        }

        if (!string.Equals(contract.Status, LeaseCatalog.Active, StringComparison.Ordinal))
        {
            throw LeaseErrors.NotActive(contract.Status);
        }

        var contractId = contract.Id;
        var rows = await lines.ListAsync(l => l.LeaseContractId == contractId && l.Status != LeaseCatalog.Superseded, cancellationToken).ConfigureAwait(false);
        var effective = request.EffectiveDate.Value!.Value;
        var start = rows.FirstOrDefault(l => l.PeriodStart == effective) ?? throw LeaseErrors.EffectiveNotPeriodStart();
        var lastPosted = await postings.CountAsync(p => p.LeaseContractId == contractId, cancellationToken).ConfigureAwait(false);
        if (start.PeriodNumber <= lastPosted)
        {
            throw LeaseErrors.PeriodAlreadyPosted(lastPosted);
        }

        var found = await versions.ListAsync(v => v.LeaseContractId == contractId && v.Status == LeaseCatalog.CurrentVersion, cancellationToken).ConfigureAwait(false);
        var current = found.OrderByDescending(v => v.VersionNumber).FirstOrDefault() ?? throw LeaseErrors.VersionNotFound();
        var (version, schedule) = Measure(contract, current, request, (start, rows.Max(l => l.PeriodNumber)));
        await ReplaceAsync(current, rows.Where(l => l.PeriodNumber >= start.PeriodNumber), version, schedule, cancellationToken).ConfigureAwait(false);
        if (request.PostJournal.Value ?? true)
        {
            version.JournalEntryId = await ledger.PostRemeasurementAsync(contract, version, cancellationToken).ConfigureAwait(false);
            versions.Update(version);
        }

        contract.CurrentVersionNumber = version.VersionNumber;
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LeaseVersionDto>(version);
    }

    private async Task ReplaceAsync(
        LeaseScheduleVersion current,
        IEnumerable<LeaseScheduleLine> replaced,
        LeaseScheduleVersion version,
        IReadOnlyList<LeaseScheduleLine> schedule,
        CancellationToken cancellationToken)
    {
        foreach (var line in replaced)
        {
            line.Status = LeaseCatalog.Superseded;
            lines.Update(line);
        }

        current.Status = LeaseCatalog.Superseded;
        versions.Update(current);
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
        foreach (var line in schedule)
        {
            line.LeaseContractId = version.LeaseContractId;
            line.ScheduleVersionId = version.Id;
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
