// <copyright file="IDeliveryNoteDispatchGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>A check another module runs before a delivery note leaves; it refuses by throwing.</summary>
public interface IDeliveryNoteDispatchGuard
{
    /// <summary>Checks a note.</summary>
    /// <param name="note">The note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureDispatchableAsync(DeliveryNote note, CancellationToken cancellationToken);
}
