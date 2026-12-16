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
/// <param name="accounts">The bank accounts.</param>
/// <param name="companies">The companies.</param>
/// <param name="executor">The query executor.</param>
public sealed class CashPoolReader(
    IRepository<FxCashPool> pools,
    IRepository<FxCashPoolParticipant> participants,
    IRepository<FxCashPoolScalarEntry> ledger,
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
}
