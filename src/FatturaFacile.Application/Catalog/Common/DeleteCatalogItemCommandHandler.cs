// <copyright file="DeleteCatalogItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.Common;

/// <summary>
/// Handles <see cref="DeleteCatalogItemCommand{TEntity}"/> (soft delete through the audit interceptor; a shared row
/// is rejected by the tenant guard of the unit of work).
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <param name="items">The repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCatalogItemCommandHandler<TEntity>(IRepository<TEntity> items, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCatalogItemCommand<TEntity>, bool>
    where TEntity : class, IEntity
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteCatalogItemCommand<TEntity> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(typeof(TEntity).Name, id);
        items.Remove(item);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
