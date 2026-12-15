// <copyright file="RemittancePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.CollectionRemittances.Unpaids;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Reads the remittances and shapes their answers.</summary>
/// <param name="batches">The remittances.</param>
/// <param name="items">Their receivables.</param>
/// <param name="accounts">The bank accounts.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="returns">The unpaid returns.</param>
/// <param name="unpaids">The presenter of the returns.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RemittancePresenter(
    IRepository<CollectionRemittanceBatch> batches,
    IRepository<CollectionRemittanceItem> items,
    IRepository<BankAccount> accounts,
    IRepository<Contact> contacts,
    IRepository<UnpaidReturn> returns,
    UnpaidPresenter unpaids,
    IMapper mapper)
{
    /// <summary>Gets a remittance or fails.</summary>
    /// <param name="id">The remittance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored remittance.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The remittance does not exist.</exception>
    public async Task<CollectionRemittanceBatch> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await batches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CollectionErrors.BatchNotFound();

    /// <summary>Shapes remittances of a list.</summary>
    /// <param name="rows">The remittances of the list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers.</returns>
    public Task<IReadOnlyList<RemittanceBatchDto>> ListAsync(IReadOnlyList<CollectionRemittanceBatch> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return ListAsyncCoreAsync(rows, cancellationToken);
    }

    /// <summary>Shapes a remittance with its receivables and returns.</summary>
    /// <param name="batch">The remittance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public Task<RemittanceBatchDto> DetailAsync(CollectionRemittanceBatch batch, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return DetailAsyncCoreAsync(batch, cancellationToken);
    }

    /// <summary>Shapes receivables with the name of their customer.</summary>
    /// <param name="rows">The receivables.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers.</returns>
    public Task<IReadOnlyList<RemittanceItemDto>> ItemsAsync(IReadOnlyList<CollectionRemittanceItem> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return ItemsAsyncCoreAsync(rows, cancellationToken);
    }

    private async Task<IReadOnlyList<RemittanceBatchDto>> ListAsyncCoreAsync(IReadOnlyList<CollectionRemittanceBatch> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(r => r.Id).ToList();
        var accountIds = rows.Select(r => r.CompanyBankAccountId).Distinct().ToList();
        var names = (await accounts.ListAsync(a => accountIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id, a => a.BankName);
        var counts = (await items.ListAsync(i => ids.Contains(i.BatchId), cancellationToken).ConfigureAwait(false)).CountBy(i => i.BatchId).ToDictionary(p => p.Key, p => p.Value);
        return
        [
            .. rows.Select(row =>
            {
                var dto = mapper.Map<RemittanceBatchDto>(row);
                dto.BankName = names.GetValueOrDefault(row.CompanyBankAccountId);
                dto.ItemsCount = counts.GetValueOrDefault(row.Id);
                return dto;
            }),
        ];
    }

    private async Task<RemittanceBatchDto> DetailAsyncCoreAsync(CollectionRemittanceBatch batch, CancellationToken cancellationToken)
    {
        var id = batch.Id;
        var dto = (await ListAsync([batch], cancellationToken).ConfigureAwait(false))[0];
        var rows = await items.ListAsync(i => i.BatchId == id, cancellationToken).ConfigureAwait(false);
        dto.Items = await ItemsAsync([.. rows.OrderBy(i => i.EndToEndId, StringComparer.Ordinal)], cancellationToken).ConfigureAwait(false);
        dto.ItemsCount = rows.Count;
        var back = await returns.ListAsync(r => r.BatchId == id, cancellationToken).ConfigureAwait(false);
        dto.UnpaidReturns = await unpaids.PresentAsync([.. back.OrderBy(r => r.ReturnDate).ThenBy(r => r.Id)], cancellationToken).ConfigureAwait(false);
        return dto;
    }

    private async Task<IReadOnlyList<RemittanceItemDto>> ItemsAsyncCoreAsync(IReadOnlyList<CollectionRemittanceItem> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(r => r.CustomerId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);
        return
        [
            .. rows.Select(row =>
            {
                var dto = mapper.Map<RemittanceItemDto>(row);
                dto.CustomerName = names.GetValueOrDefault(row.CustomerId);
                return dto;
            }),
        ];
    }
}
