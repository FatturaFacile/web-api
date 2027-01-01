// <copyright file="RtiViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Shared lookups: paging, references and names.</summary>
/// <param name="executor">Runs the queries.</param>
/// <param name="contacts">Contacts of the company.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="types">Container types of the company.</param>
public sealed class RtiViews(
    IQueryExecutor executor,
    IRepository<Contact> contacts,
    IRepository<Warehouse> warehouses,
    IRepository<RtiContainerType> types)
{
    /// <summary>One page of an ordered query.</summary>
    /// <param name="query">The query.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="perPage">Rows per page.</param>
    /// <param name="map">The map.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with one page of rows.</returns>
    /// <typeparam name="TSource">The stored row.</typeparam>
    /// <typeparam name="TResult">The view.</typeparam>
    public async Task<GridPagedResult<TResult>> PageAsync<TSource, TResult>(
        IQueryable<TSource> query,
        int page,
        int perPage,
        Func<TSource, TResult> map,
        CancellationToken cancellationToken)
    {
        var current = Math.Max(1, page);
        var size = perPage <= 0 ? 25 : Math.Min(perPage, 200);
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(query.Skip((current - 1) * size).Take(size), cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<TResult>([.. rows.Select(map)], total, current, size);
    }

    /// <summary>Refuses a contact that is not in the active company.</summary>
    /// <param name="id">Identifier of the record.</param>
    /// <param name="field">The field.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the contact.</returns>
    /// <exception cref="RequestValidationException">Thrown when the operation is refused.</exception>
    public Task<Contact?> ContactAsync(Guid? id, string field, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(field);
        return ContactCoreAsync(id, field, cancellationToken);
    }

    /// <summary>Refuses a warehouse that is not in the active company.</summary>
    /// <param name="id">Identifier of the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that ends when the work is done.</returns>
    /// <exception cref="RequestValidationException">Thrown when the operation is refused.</exception>
    public async Task EnsureWarehouseAsync(Guid? id, CancellationToken cancellationToken)
    {
        if (id is { } warehouseId && await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw RequestValidationException.ForField("warehouse_id", "The selected warehouse id is invalid.");
        }
    }

    /// <summary>A container type of the active company.</summary>
    /// <param name="id">Identifier of the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the container type.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when the operation is refused.</exception>
    public async Task<RtiContainerType> TypeAsync(Guid id, CancellationToken cancellationToken) =>
        await types.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RtiViolations.NotFound("TYPE_NOT_FOUND");

    /// <summary>Every container type by id.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the container types by identifier.</returns>
    public async Task<IReadOnlyDictionary<Guid, RtiContainerType>> TypesAsync(CancellationToken cancellationToken) =>
        (await types.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);

    /// <summary>The display names of some contacts.</summary>
    /// <param name="ids">The ids.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the counterparty names by identifier.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToList();
        var rows = await contacts.ListAsync(c => wanted.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(c => c.Id, c => c.DisplayName);
    }

    private async Task<Contact?> ContactCoreAsync(Guid? id, string field, CancellationToken cancellationToken)
    {
        var contact = id is { } contactId ? await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false) : null;
        return contact is null && id is not null
            ? throw RequestValidationException.ForField(field, "The selected " + field.Replace('_', ' ') + " is invalid.")
            : contact;
    }
}
