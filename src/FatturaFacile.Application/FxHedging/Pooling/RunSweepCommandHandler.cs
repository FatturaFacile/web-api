// <copyright file="RunSweepCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Accounting;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>
/// Handles <see cref="RunSweepCommand"/> (Laravel "ExecuteDailyCashPoolSweepAndInterestCalcHandler"). The plan comes from the pooling technique; the
/// intercompany current account of a participant moves with the transfer (a participant that pays up becomes a creditor of the pool, one that is funded
/// down a debtor; notional pooling records the virtual offset as the position). Every participant rate is validated against the ESTV safe harbour: a
/// breach is a warning and written to the audit trail, or with the "block" enforcement of the pool refuses the execution (422) before anything moves.
/// The daily interest accrual is the position x the rate of its direction / divisor.
/// </summary>
/// <param name="reader">The pool reader.</param>
/// <param name="checker">The safe harbour checker.</param>
/// <param name="sweeps">The daily sweeps.</param>
/// <param name="ledger">The intercompany ledger.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RunSweepCommandHandler(
    CashPoolReader reader,
    FxSafeHarbourChecker checker,
    IRepository<FxCashPoolSweep> sweeps,
    IRepository<FxCashPoolScalarEntry> ledger,
    IRepository<BankAccount> bankAccounts,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    IMapper mapper) : IRequestHandler<RunSweepCommand, SweepResultDto>
{
    private const string SubjectType = "cash_pool_participant";
    private const decimal Hundred = 100m;

    /// <inheritdoc/>
    public Task<SweepResultDto> Handle(RunSweepCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal? RateFor(decimal position, decimal lending, decimal borrowing) =>
        position switch
        {
            0m => null,
            > 0m => lending,
            _ => borrowing,
        };

    private async Task<SweepResultDto> HandleCoreAsync(RunSweepCommand request, CancellationToken cancellationToken)
    {
        var pool = await reader.FindAsync(request.PoolId, cancellationToken).ConfigureAwait(false);
        var date = request.SweepDate.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        var simulate = request.Simulate.Value ?? false;
        if (string.Equals(pool.Status, FxPoolStatuses.Closed, StringComparison.Ordinal) || (!simulate && !string.Equals(pool.Status, FxPoolStatuses.Active, StringComparison.Ordinal)))
        {
            throw FxHedgingErrors.PoolNotActive(pool.Status);
        }

        var participants = await reader.ParticipantsAsync(pool.Id, activeOnly: true, cancellationToken).ConfigureAwait(false);
        if (participants.Count == 0)
        {
            throw FxHedgingErrors.PoolWithoutParticipants();
        }

        var accounts = await reader.AccountsAsync([pool.HeaderMasterAccountId, .. participants.Select(p => p.SubsidiaryBankAccountId)], cancellationToken).ConfigureAwait(false);
        var inputs = new List<FxSweepInput>();
        foreach (var participant in participants)
        {
            var account = accounts.GetValueOrDefault(participant.SubsidiaryBankAccountId) ?? throw FxHedgingErrors.BankAccountNotFound();
            var currency = account.Currency.ToUpperInvariant();
            if (!string.Equals(currency, pool.Currency, StringComparison.Ordinal))
            {
                throw FxHedgingErrors.ParticipantCurrencyMismatch(pool.Currency, currency);
            }

            inputs.Add(new FxSweepInput(participant.Id, account.CurrentBalance, participant.TargetFloor, participant.TargetCeiling));
        }

        var plan = FxSweepCalculator.Plan(pool.PoolingType, pool.TargetBalanceAmount, inputs);
        var masterBefore = FxFormat.Money(accounts[pool.HeaderMasterAccountId].CurrentBalance);
        var rows = await BuildRowsAsync(pool, participants, accounts, plan, date, cancellationToken).ConfigureAwait(false);
        var breaches = rows.Where(r => string.Equals(r.Status, FxSafeHarbourStatuses.Breach, StringComparison.Ordinal)).ToList();
        var block = string.Equals(pool.SafeHarbourEnforcement, FxSafeHarbourEnforcements.Block, StringComparison.Ordinal) && breaches.Count > 0;
        Guid? runId = null;
        if (!simulate)
        {
            foreach (var breach in breaches)
            {
                var detail = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["pool_id"] = pool.Id,
                    ["event"] = "daily_sweep",
                    ["sweep_date"] = date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
                };
                _ = await checker.RecordAsync(SubjectType, breach.Transfer.ParticipantId, breach.Verdict!, block, detail, cancellationToken).ConfigureAwait(false);
            }

            // The audit trail stays whatever happens next: the findings are saved before the sweep is refused or fails.
            if (breaches.Count > 0)
            {
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }

            if (block)
            {
                throw FxHedgingErrors.SafeHarbourBreachBlocked(breaches.Count);
            }

            runId = await PersistAsync(pool, participants, date, rows, plan, accounts, cancellationToken).ConfigureAwait(false);
        }

        return Result(pool, date, runId, rows, plan, masterBefore, breaches.Count);
    }

    private async Task<IReadOnlyList<SweepRow>> BuildRowsAsync(
        FxCashPool pool,
        IReadOnlyList<FxCashPoolParticipant> participants,
        IReadOnlyDictionary<Guid, BankAccount> accounts,
        FxSweepPlan plan,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var divisor = FxHamburgCalculator.Divisor(pool.DayCountConvention);
        var lending = FxRateRule.Parse(pool.LendingRateRule).Effective();
        var borrowing = FxRateRule.Parse(pool.BorrowingRateRule).Effective();
        var rows = new List<SweepRow>();
        foreach (var transfer in plan.Transfers)
        {
            var participant = participants.Single(p => p.Id == transfer.ParticipantId);
            var last = await reader.IntercompanyBalanceAsync(participant.Id, date, cancellationToken).ConfigureAwait(false);
            var after = transfer.IsVirtual ? transfer.TransferAmount : last + transfer.TransferAmount;
            var leg = await checker.CheckLegAsync(pool, participant, after, FxHedgingDefaults.DayYearFraction, date, cancellationToken).ConfigureAwait(false);
            var rate = RateFor(after, lending, borrowing);
            rows.Add(new SweepRow(
                transfer,
                accounts[participant.SubsidiaryBankAccountId].Iban,
                last,
                after - last,
                after,
                rate,
                rate is null ? 0m : FxFormat.Money(after * rate.Value / (Hundred * divisor)),
                leg?.Verdict.Status ?? FxSafeHarbourStatuses.NotApplicable,
                leg?.Verdict));
        }

        return rows;
    }

    private async Task<Guid> PersistAsync(
        FxCashPool pool,
        IReadOnlyList<FxCashPoolParticipant> participants,
        DateOnly date,
        IReadOnlyList<SweepRow> rows,
        FxSweepPlan plan,
        IReadOnlyDictionary<Guid, BankAccount> accounts,
        CancellationToken cancellationToken)
    {
        if (await reader.SweepExecutedAsync(pool.Id, date, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.SweepAlreadyExecuted(date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
        }

        if (await reader.HasMovementAfterAsync(pool.Id, date, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.SweepBeforeLastMovement();
        }

        var run = Guid.CreateVersion7();
        foreach (var row in rows)
        {
            var transfer = row.Transfer;
            var sweep = new FxCashPoolSweep
            {
                PoolId = pool.Id,
                ParticipantId = transfer.ParticipantId,
                RunId = run,
                SweepDate = date,
                Status = FxSweepStatuses.Executed,
                Direction = transfer.Direction,
                IsVirtual = transfer.IsVirtual,
                BalanceBefore = transfer.BalanceBefore,
                TransferAmount = transfer.TransferAmount,
                BalanceAfter = transfer.BalanceAfter,
                AppliedRate = row.Rate,
                SafeHarbourStatus = row.Status,
            };
            sweep.EnsureIdentity();
            await sweeps.AddAsync(sweep, cancellationToken).ConfigureAwait(false);
            if (row.Movement != 0m)
            {
                await ledger.AddAsync(
                    new FxCashPoolScalarEntry
                    {
                        PoolId = pool.Id,
                        ParticipantId = transfer.ParticipantId,
                        SweepId = sweep.Id,
                        ValueDate = date,
                        MovementAmount = FxFormat.Money(row.Movement),
                        BalanceAfter = FxFormat.Money(row.After),
                        EntryType = "sweep",
                    },
                    cancellationToken).ConfigureAwait(false);
            }

            if (!transfer.IsVirtual && transfer.TransferAmount != 0m)
            {
                Move(accounts[participants.Single(p => p.Id == transfer.ParticipantId).SubsidiaryBankAccountId], -transfer.TransferAmount);
            }
        }

        if (!string.Equals(pool.PoolingType, FxPoolingTypes.NotionalPooling, StringComparison.Ordinal) && plan.NetToMaster != 0m)
        {
            Move(accounts[pool.HeaderMasterAccountId], plan.NetToMaster);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return run;
    }

    private void Move(BankAccount account, decimal delta)
    {
        account.ApplyMovement(delta);
        bankAccounts.Update(account);
    }

    private SweepResultDto Result(
        FxCashPool pool,
        DateOnly date,
        Guid? runId,
        IReadOnlyList<SweepRow> rows,
        FxSweepPlan plan,
        decimal masterBefore,
        int breaches)
    {
        var virtualOffset = string.Equals(pool.PoolingType, FxPoolingTypes.NotionalPooling, StringComparison.Ordinal);
        return new SweepResultDto
        {
            RunId = runId,
            PoolId = pool.Id,
            SweepDate = date,
            Simulated = runId is null,
            Status = runId is null ? FxSweepStatuses.Simulated : FxSweepStatuses.Executed,
            PoolingType = pool.PoolingType,
            Currency = pool.Currency,
            Transfers = [.. rows.Select(ToDto)],
            Totals = new SweepTotalsDto
            {
                UpstreamTotal = plan.UpstreamTotal,
                DownstreamTotal = plan.DownstreamTotal,
                NetToMaster = plan.NetToMaster,
                MasterBalanceBefore = masterBefore,
                MasterBalanceAfter = virtualOffset ? masterBefore : FxFormat.Money(masterBefore + plan.NetToMaster),
                DailyInterestNet = FxFormat.Money(rows.Sum(r => r.DailyInterest)),
            },
            SafeHarbourBreaches = breaches,
        };
    }

    private SweepTransferDto ToDto(SweepRow row) => new()
    {
        ParticipantId = row.Transfer.ParticipantId,
        BalanceBefore = row.Transfer.BalanceBefore,
        TransferAmount = row.Transfer.TransferAmount,
        BalanceAfter = row.Transfer.BalanceAfter,
        Direction = row.Transfer.Direction,
        IsVirtual = row.Transfer.IsVirtual,
        AccountIban = row.Iban,
        IntercompanyBalanceBefore = FxFormat.Money(row.Last),
        IntercompanyMovement = FxFormat.Money(row.Movement),
        IntercompanyBalanceAfter = FxFormat.Money(row.After),
        AppliedRate = row.Rate,
        DailyInterest = row.DailyInterest,
        SafeHarbourStatus = row.Status,
        SafeHarbour = row.Verdict is null ? null : mapper.Map<SafeHarbourVerdictDto>(row.Verdict),
    };

    private sealed record SweepRow(
        FxSweepTransfer Transfer,
        string Iban,
        decimal Last,
        decimal Movement,
        decimal After,
        decimal? Rate,
        decimal DailyInterest,
        string Status,
        FxSafeHarbourVerdict? Verdict);
}
