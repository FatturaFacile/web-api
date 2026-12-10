// <copyright file="ContractIndexationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.RecurringContracts.Indexation;

/// <summary>
/// Applies a published index rate to a contract (Laravel "IndexationAdjustmentEngine::applyIndexation"): the unit price of every
/// line follows the change, the clause moves its base to the rate, and the change is logged. The caller saves.
/// </summary>
/// <param name="lines">The contract lines.</param>
/// <param name="clauses">The indexation clauses.</param>
/// <param name="logs">The indexation logs.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="currentUser">The current user.</param>
public sealed class ContractIndexationService(
    IRepository<RecurringContractLine> lines,
    IRepository<ContractIndexationClause> clauses,
    IRepository<ContractIndexationLog> logs,
    ITenantCalendar calendar,
    ICurrentUserService currentUser)
{
    /// <summary>The error key of a contract without a clause.</summary>
    public const string ClauseField = "indexation_clause";

    /// <summary>The error key of a rate of another index.</summary>
    public const string RateField = "price_index_rate_id";

    /// <summary>Applies a rate to a contract.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="rate">The published rate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The log row that was added.</returns>
    /// <exception cref="RequestValidationException">The contract has no active clause, or the rate is of another index.</exception>
    public Task<ContractIndexationLog> ApplyAsync(RecurringContract contract, PriceIndexRate rate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(rate);
        return ApplyCoreAsync(contract, rate, cancellationToken);
    }

    private async Task<ContractIndexationLog> ApplyCoreAsync(RecurringContract contract, PriceIndexRate rate, CancellationToken cancellationToken)
    {
        var clause = (await clauses.ListAsync(c => c.RecurringContractId == contract.Id && c.IsActive, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw RequestValidationException.ForField(ClauseField, $"Contract {contract.ContractNumber} has no active indexation clause.");
        if (!string.Equals(clause.IndexType, rate.IndexType, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(RateField, $"Index type mismatch: clause uses {clause.IndexType}, rate provides {rate.IndexType}.");
        }

        if (clause.BaseIndexValue <= 0m)
        {
            throw RequestValidationException.ForField(ClauseField, "Base index value must be greater than zero.");
        }

        var delta = IndexationMath.Compute(clause, rate.IndexValue);
        var contractLines = await lines.ListAsync(l => l.RecurringContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        var oldTotal = ContractAmounts.Total(contractLines);
        var factor = IndexationMath.Factor(delta.AppliedPercent);
        foreach (var line in contractLines)
        {
            line.Reprice(IndexationMath.Reprice(line.UnitPrice, factor));
            lines.Update(line);
        }

        var newTotal = ContractAmounts.Total(contractLines);
        var now = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        var oldPeriod = clause.BaseIndexPeriod;
        clause.RecordAdjustment(rate.IndexValue, rate.Period, clause.NextAdjustmentDate.AddMonths(clause.AdjustmentFrequencyMonths), now);
        clauses.Update(clause);
        var log = new ContractIndexationLog(contract.Id, clause.Id)
        {
            PeriodFrom = oldPeriod,
            PeriodTo = rate.Period,
            OldIndexValue = delta.OldBase,
            NewIndexValue = delta.TargetValue,
            RawDeltaPercent = delta.RawPercent,
            AppliedDeltaPercent = delta.AppliedPercent,
            OldRecurringTotal = oldTotal,
            NewRecurringTotal = newTotal,
            AppliedAt = now,
            AppliedByUserId = currentUser.UserId,
        };
        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        return log;
    }
}
