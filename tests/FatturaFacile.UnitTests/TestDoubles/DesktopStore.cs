// <copyright file="DesktopStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.Banking;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Domain.Common;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The desktop unit of work in memory, wired to the real module journal of the <see cref="PostingHarness"/>: the legacy desktop
/// documents (supplier invoices, assets, VAT returns, bank movements) live in the store, their entries in the module journal.
/// </summary>
public sealed class DesktopStore : IUnitOfWork
{
    private readonly Dictionary<Type, object> _repositories = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="DesktopStore"/> class.
    /// </summary>
    public DesktopStore()
    {
        Writer = new LedgerEntryWriter(Posting.Poster, Posting.Journals.PostingAccounts, Posting.Ledger.Accounts);
        Reconciler = new BankReconciler(this, Writer);
    }

    /// <summary>
    /// Gets the module journal harness.
    /// </summary>
    public PostingHarness Posting { get; } = new();

    /// <summary>
    /// Gets the writer under test.
    /// </summary>
    public LedgerEntryWriter Writer { get; }

    /// <summary>
    /// Gets the bank reconciler under test.
    /// </summary>
    public BankReconciler Reconciler { get; }

    /// <summary>
    /// Gets the number of saves.
    /// </summary>
    public int Saves { get; private set; }

    /// <inheritdoc/>
    public IRepository<T> Repository<T>()
        where T : class, IBaseEntity => Typed<T>();

    /// <summary>
    /// Gets the in-memory repository of an entity type.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    /// <returns>The repository.</returns>
    public DesktopStoreRepository<T> Typed<T>()
        where T : class, IBaseEntity
    {
        if (!_repositories.TryGetValue(typeof(T), out var repository))
        {
            repository = new DesktopStoreRepository<T>();
            _repositories[typeof(T)] = repository;
        }

        return (DesktopStoreRepository<T>)repository;
    }

    /// <inheritdoc/>
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(++Saves);

    /// <inheritdoc/>
    public void Dispose()
    {
        // Nothing to release.
    }
}
