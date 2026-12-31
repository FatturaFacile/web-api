// <copyright file="DeleteAuthorizationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="DeleteAuthorizationCommand"/>.
/// </summary>
/// <param name="authorizations">The authorizations.</param>
/// <param name="lots">The lots.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteAuthorizationCommandHandler(
    IRepository<CustomsWarehouseAuthorization> authorizations,
    IRepository<BondedMrnLot> lots,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAuthorizationCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteAuthorizationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteAuthorizationCommand request, CancellationToken cancellationToken)
    {
        var authorization = await authorizations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw BondedWarehouseErrors.AuthorizationNotFound();
        if (authorization.CguUtilizedAmount > 0m
            || await lots.AnyAsync(l => l.AuthorizationId == request.Id, cancellationToken).ConfigureAwait(false))
        {
            throw BondedWarehouseErrors.AuthorizationInUse();
        }

        authorizations.Remove(authorization);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
