// <copyright file="BulkOperationReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Loads operations and presents them.</summary>
/// <param name="operations">The operations.</param>
/// <param name="members">The member names.</param>
/// <param name="mapper">The mapper.</param>
public sealed class BulkOperationReader(IRepository<BulkOperation> operations, IMemberDirectory members, IMapper mapper)
{
    /// <summary>Loads an operation of the tenant.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The operation.</returns>
    /// <exception cref="EntityNotFoundException">No such operation.</exception>
    public async Task<BulkOperation> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await operations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
        ?? throw new EntityNotFoundException("bulk_operation_not_found", "The bulk operation does not exist.", parameters: null);

    /// <summary>Presents operations with the names of their users.</summary>
    /// <param name="items">The operations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The results.</returns>
    public Task<IReadOnlyList<BulkOperationDto>> PresentAsync(IReadOnlyList<BulkOperation> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return PresentCoreAsync(items, cancellationToken);
    }

    /// <summary>Presents one operation.</summary>
    /// <param name="item">The operation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<BulkOperationDto> PresentAsync(BulkOperation item, CancellationToken cancellationToken) =>
        (await PresentAsync([item], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<BulkOperationDto>> PresentCoreAsync(IReadOnlyList<BulkOperation> items, CancellationToken cancellationToken)
    {
        var ids = items.Where(o => o.UserId is not null).Select(o => o.UserId!.Value).Distinct().ToList();
        var accounts = ids.Count == 0 ? [] : await members.ListAsync(ids, cancellationToken).ConfigureAwait(false);
        var names = accounts.ToDictionary(a => a.Id, a => a.Name);
        return
        [
            .. items.Select(item => mapper.Map<BulkOperationDto>(item) with
            {
                User = item.UserId is { } userId && names.TryGetValue(userId, out var name) ? new BulkUserDto(userId, name) : null,
            }),
        ];
    }
}
