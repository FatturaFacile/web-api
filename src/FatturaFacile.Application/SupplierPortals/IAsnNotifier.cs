// <copyright file="IAsnNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Sends the mail that announces a shipment.
/// </summary>
public interface IAsnNotifier
{
    /// <summary>Sends one notice.</summary>
    /// <param name="notice">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task NotifyAsync(AsnNotice notice, CancellationToken cancellationToken);
}
