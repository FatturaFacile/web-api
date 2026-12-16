// <copyright file="CashPoolReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Reads the cash pool aggregate and the accounts it works with (Laravel "CashPoolRepository").</summary>
/// <param name="pools">The pools.</param>
/// <param name="participants">The participants.</param>
/// <param name="ledger">The intercompany ledger.</param>
/// <param name="sweeps">The daily sweeps.</param>
/// <param name="accounts">The bank accounts.</param>
/// <param name="companies">The companies.</param>
/// <param name="executor">The query executor.</param>
public sealed class CashPoolReader(
    IRepository<FxCashPool> pools,
    IRepository<FxCashPoolParticipant> participants,
    IRepository<FxCashPoolScalarEntry> ledger,
    IRepository<FxCashPoolSweep> sweeps,
    IRepository<BankAccount> accounts,
    IRepository<Company> companies,
    IQueryExecutor executor)
{
    /// <summary>Finds a pool.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pool that was found.</returns>
    /// <exception cref="EntityNotFoundException">The pool does not exist.</exception>
    public async Task<FxCashPool> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await pools.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.PoolNotFound();

    /// <summary>Lists the participants of a pool in the order they joined.</summary>
    /// <param name="poolId">The pool.</param>
    /// <param name="activeOnly">Whether only the participants that take part in the sweeps are listed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The participants.</returns>
    public Task<IReadOnlyList<FxCashPoolParticipant>> ParticipantsAsync(Guid poolId, bool activeOnly, CancellationToken cancellationToken)
    {
        var query = participants.Query().Where(p => p.PoolId == poolId && (!activeOnly || p.IsActive)).OrderBy(p => p.CreatedAt).ThenBy(p => p.Id);
        return executor.ToListAsync(query, cancellationToken);
    }

    /// <summary>Finds a bank account of the company.</summary>
    /// <param name="id">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account, or <see langword="null"/> when it does not exist.</returns>
    public Task<BankAccount?> AccountAsync(Guid id, CancellationToken cancellationToken) => accounts.GetByIdAsync(id, cancellationToken);

    /// <summary>Gets the country of a company.</summary>
    /// <param name="companyId">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The country code in capitals.</returns>
    /// <exception cref="EntityNotFoundException">The company does not exist.</exception>
    public async Task<string> CompanyJurisdictionAsync(Guid companyId, CancellationToken cancellationToken)
    {
        var company = await companies.GetByIdAsync(companyId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.CompanyNotFound();
        return company.Country.ToUpperInvariant();
    }

    /// <summary>Gets the balance of the intercompany current account of a participant at the end of a value date.</summary>
    /// <param name="participantId">The participant.</param>
    /// <param name="onOrBefore">The value date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance, positive when the participant lends to the pool; zero when it has no movement.</returns>
    public async Task<decimal> IntercompanyBalanceAsync(Guid participantId, DateOnly onOrBefore, CancellationToken cancellationToken)
    {
        var query = ledger.Query()
            .Where(e => e.ParticipantId == participantId && e.ValueDate <= onOrBefore)
            .OrderByDescending(e => e.ValueDate)
            .ThenByDescending(e => e.Id)
            .Take(1);
        var latest = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return latest.Count == 0 ? 0m : latest[0].BalanceAfter;
    }

    /// <summary>Tells whether the intercompany accounts of a pool have movements.</summary>
    /// <param name="poolId">The pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when at least one movement exists.</returns>
    public Task<bool> HasHistoryAsync(Guid poolId, CancellationToken cancellationToken) => ledger.AnyAsync(e => e.PoolId == poolId, cancellationToken);

    /// <summary>Finds a participant of a pool.</summary>
    /// <param name="poolId">The pool.</param>
    /// <param name="participantId">The participant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The participant that was found.</returns>
    /// <exception cref="EntityNotFoundException">The participant does not exist in the pool.</exception>
    public async Task<FxCashPoolParticipant> FindParticipantAsync(Guid poolId, Guid participantId, CancellationToken cancellationToken)
    {
        var participant = await participants.GetByIdAsync(participantId, cancellationToken).ConfigureAwait(false);
        return participant is not null && participant.PoolId == poolId ? participant : throw FxHedgingErrors.ParticipantNotFound();
    }

    /// <summary>Finds the bank accounts of the company by identifier.</summary>
    /// <param name="ids">The accounts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts that exist, by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, BankAccount>> AccountsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return AccountsCoreAsync(ids, cancellationToken);
    }

    /// <summary>Finds the companies by identifier.</summary>
    /// <param name="ids">The companies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The companies that exist, by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, Company>> CompaniesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return CompaniesCoreAsync(ids, cancellationToken);
    }

    /// <summary>Lists the movements of the intercompany account of a participant in a period, in booking order.</summary>
    /// <param name="participantId">The participant.</param>
    /// <param name="from">The first value date.</param>
    /// <param name="to">The last value date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movements.</returns>
    public Task<IReadOnlyList<FxCashPoolScalarEntry>> MovementsAsync(Guid participantId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var query = ledger.Query()
            .Where(e => e.ParticipantId == participantId && e.ValueDate >= from && e.ValueDate <= to)
            .OrderBy(e => e.ValueDate)
            .ThenBy(e => e.Id);
        return executor.ToListAsync(query, cancellationToken);
    }

    /// <summary>Tells whether the intercompany accounts of a pool have a movement after a day.</summary>
    /// <param name="poolId">The pool.</param>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a movement has a later value date.</returns>
    public Task<bool> HasMovementAfterAsync(Guid poolId, DateOnly date, CancellationToken cancellationToken) =>
        ledger.AnyAsync(e => e.PoolId == poolId && e.ValueDate > date, cancellationToken);

    /// <summary>Tells whether the sweep of a day was executed.</summary>
    /// <param name="poolId">The pool.</param>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when an executed sweep exists.</returns>
    public Task<bool> SweepExecutedAsync(Guid poolId, DateOnly date, CancellationToken cancellationToken) =>
        sweeps.AnyAsync(s => s.PoolId == poolId && s.SweepDate == date && s.Status == FxSweepStatuses.Executed, cancellationToken);

    private async Task<IReadOnlyDictionary<Guid, BankAccount>> AccountsCoreAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var found = await accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(a => a.Id);
    }

    private async Task<IReadOnlyDictionary<Guid, Company>> CompaniesCoreAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var found = await companies.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(c => c.Id);
    }
}
