// <copyright file="CrossDockScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// The shared part of the cross-dock steps: loading the order in an allowed status with its lines and saving it.
/// </summary>
/// <param name="orders">The orders.</param>
/// <param name="lines">The lines.</param>
/// <param name="reader">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CrossDockScope(IRepository<CrossDockOrder> orders, IRepository<CrossDockLine> lines, CrossDockReader reader, IUnitOfWork unitOfWork)
{
    /// <summary>Loads an order whose status allows the step.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="allowed">The allowed statuses.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked order.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such order.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The status does not allow the step.</exception>
    public async Task<CrossDockOrder> LoadAsync(Guid orderId, IReadOnlyList<string> allowed, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false) ?? throw CrossDockErrors.NotFound();
        return allowed.Contains(order.Status, StringComparer.Ordinal) ? order : throw CrossDockErrors.InvalidTransition(order.Status);
    }

    /// <summary>Reads the lines of an order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<CrossDockLine>> LinesAsync(Guid orderId, CancellationToken cancellationToken) =>
        lines.ListAsync(l => l.CrossDockOrderId == orderId, cancellationToken);

    /// <summary>Saves the order (a concurrent change is refused with a conflict) and presents it.</summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented order.</returns>
    public async Task<CrossDockOrderDto> SaveAsync(CrossDockOrder order, CancellationToken cancellationToken)
    {
        orders.Update(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([order], cancellationToken).ConfigureAwait(false))[0];
    }
}
