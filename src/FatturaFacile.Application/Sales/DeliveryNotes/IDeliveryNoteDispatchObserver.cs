// <copyright file="IDeliveryNoteDispatchObserver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>Reacts to a delivery note that has just been issued, inside the unit of work that issues it.</summary>
public interface IDeliveryNoteDispatchObserver
{
    /// <summary>Stages whatever follows from the issue; an observer never fails the dispatch.</summary>
    /// <param name="note">The issued delivery note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task DispatchedAsync(DeliveryNote note, CancellationToken cancellationToken);
}
