// <copyright file="DeliveryAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Deliveries;

/// <summary>Finds a delivered document for the employee it belongs to, or for who may see pay data.</summary>
/// <param name="deliveries">The deliveries.</param>
/// <param name="employees">The employees.</param>
/// <param name="viewers">The viewer resolution.</param>
/// <param name="currentUser">The current user.</param>
public sealed class DeliveryAccess(IRepository<DocumentDelivery> deliveries, IRepository<Employee> employees, DossierViewerResolver viewers, ICurrentUserService currentUser)
{
    /// <summary>Loads a delivery the current user may see.</summary>
    /// <param name="id">The delivery.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delivery, and whether the current user is its employee.</returns>
    /// <exception cref="EntityNotFoundException">The delivery does not exist.</exception>
    /// <exception cref="ForbiddenAccessException">The document belongs to somebody else and the user may not see it.</exception>
    public async Task<(DocumentDelivery Delivery, bool Own)> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var delivery = await deliveries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.DeliveryNotFound();
        var employeeId = delivery.EmployeeId;
        var userId = currentUser.UserId;
        var own = userId is not null && await employees.AnyAsync(x => x.Id == employeeId && x.UserId == userId, cancellationToken).ConfigureAwait(false);
        var allowed = own || (await viewers.ResolveAsync(cancellationToken).ConfigureAwait(false)).Sensitive;
        return allowed ? (delivery, own) : throw new ForbiddenAccessException();
    }
}
