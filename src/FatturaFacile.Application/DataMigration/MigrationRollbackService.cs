// <copyright file="MigrationRollbackService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Removes the records of a commit, unless they were posted, settled or are used elsewhere since.</summary>
/// <param name="adapters">The record adapters of the bulk operations.</param>
/// <param name="references">The reference finder of the bulk operations.</param>
/// <param name="addresses">The addresses.</param>
/// <param name="employees">The employees.</param>
/// <param name="journals">The journals.</param>
/// <param name="journalLines">The journal lines.</param>
/// <param name="receivables">The receivables.</param>
/// <param name="payables">The payables.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="invoiceLines">The sales invoice lines.</param>
/// <param name="purchases">The purchase invoices.</param>
/// <param name="purchaseLines">The purchase invoice lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One repository per written table.")]
public sealed class MigrationRollbackService(
    BulkRecordAdapters adapters,
    IBulkReferenceInspector references,
    IRepository<ContactAddress> addresses,
    IRepository<Employee> employees,
    IRepository<JournalEntry> journals,
    IRepository<JournalLine> journalLines,
    IRepository<ReceivableOpenItem> receivables,
    IRepository<PayableOpenItem> payables,
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceLines,
    IRepository<PassiveInvoice> purchases,
    IRepository<PassiveInvoiceLine> purchaseLines,
    IUnitOfWork unitOfWork)
{
    /// <summary>Removes the records, newest first. The caller provides the transaction.</summary>
    /// <param name="manifest">The created records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of removed records.</returns>
    public Task<int> RevertAsync(MigrationManifest manifest, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        return RevertCoreAsync(manifest, cancellationToken);
    }

    private static ConflictException Blocked() => new(
        "data_migration_rollback_blocked",
        "Some imported records were posted, settled or are used elsewhere and cannot be removed.");

    private static async Task<bool> RemoveAsync<T>(IRepository<T> repository, Guid id, Func<T, bool>? untouched, CancellationToken cancellationToken)
        where T : class, IEntity
    {
        var record = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (record is null)
        {
            return false;
        }

        if (untouched?.Invoke(record) == false)
        {
            throw Blocked();
        }

        repository.Remove(record);
        return true;
    }

    private async Task<bool> RemoveAsync(MigrationManifestEntry entry, CancellationToken cancellationToken)
    {
        switch (entry.Kind)
        {
            case MigrationRecordKinds.Account:
                await adapters.For("chart_of_accounts").RemoveAsync(entry.Id, cancellationToken).ConfigureAwait(false);
                return true;
            case MigrationRecordKinds.Contact:
                await adapters.For("customers").RemoveAsync(entry.Id, cancellationToken).ConfigureAwait(false);
                return true;
            case MigrationRecordKinds.Product:
                await adapters.For("products").RemoveAsync(entry.Id, cancellationToken).ConfigureAwait(false);
                return true;
            case MigrationRecordKinds.Address:
                return await RemoveAsync(addresses, entry.Id, untouched: null, cancellationToken).ConfigureAwait(false);
            case MigrationRecordKinds.Employee:
                return await RemoveAsync(employees, entry.Id, untouched: null, cancellationToken).ConfigureAwait(false);
            case MigrationRecordKinds.Journal:
                return await RemoveAsync(journals, entry.Id, j => j.IsDraft, cancellationToken).ConfigureAwait(false);
            case MigrationRecordKinds.JournalLine:
                return await RemoveAsync(journalLines, entry.Id, untouched: null, cancellationToken).ConfigureAwait(false);
            case MigrationRecordKinds.Receivable:
                return await RemoveAsync(receivables, entry.Id, r => r.OpenAmount == entry.Amount, cancellationToken).ConfigureAwait(false);
            case MigrationRecordKinds.Payable:
                return await RemoveAsync(payables, entry.Id, p => p.OpenAmount == entry.Amount && string.Equals(p.Status, PayableItemStatuses.Open, StringComparison.Ordinal), cancellationToken).ConfigureAwait(false);
            case MigrationRecordKinds.Invoice:
                return await RemoveAsync(invoices, entry.Id, i => string.Equals(i.Status, InvoiceStatuses.Draft, StringComparison.Ordinal) && i.TotalPaid == 0m, cancellationToken).ConfigureAwait(false);
            case MigrationRecordKinds.InvoiceLine:
                return await RemoveAsync(invoiceLines, entry.Id, untouched: null, cancellationToken).ConfigureAwait(false);
            case MigrationRecordKinds.PassiveInvoice:
                return await RemoveAsync(purchases, entry.Id, p => p.TotalPaid == 0m && p.GlJournalEntryId is null, cancellationToken).ConfigureAwait(false);
            case MigrationRecordKinds.PassiveLine:
                return await RemoveAsync(purchaseLines, entry.Id, untouched: null, cancellationToken).ConfigureAwait(false);
            default:
                return false;
        }
    }

    private async Task<int> RevertCoreAsync(MigrationManifest manifest, CancellationToken cancellationToken)
    {
        var reverted = 0;
        foreach (var entry in manifest.CreatedRecords.Reverse())
        {
            reverted += await RemoveAsync(entry, cancellationToken).ConfigureAwait(false) ? 1 : 0;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        // With the own records gone, any remaining reference belongs to somebody else's work; the transaction is then undone.
        await EnsureUnusedAsync(manifest, MigrationRecordKinds.Contact, "customers", typeof(Contact), cancellationToken).ConfigureAwait(false);
        await EnsureUnusedAsync(manifest, MigrationRecordKinds.Product, "products", typeof(CatalogProduct), cancellationToken).ConfigureAwait(false);
        await EnsureUnusedAsync(manifest, MigrationRecordKinds.Account, "chart_of_accounts", typeof(LedgerAccount), cancellationToken).ConfigureAwait(false);
        return reverted;
    }

    private async Task EnsureUnusedAsync(MigrationManifest manifest, string kind, string bulkEntity, Type type, CancellationToken cancellationToken)
    {
        var ids = manifest.CreatedRecords.Where(r => string.Equals(r.Kind, kind, StringComparison.Ordinal)).Select(r => r.Id).ToList();
        if (ids.Count > 0
            && (await references.FindReferencedAsync(type, adapters.For(bulkEntity).ReferenceSuffixes, ids, cancellationToken).ConfigureAwait(false)).Count > 0)
        {
            throw Blocked();
        }
    }
}
