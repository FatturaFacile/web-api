// <copyright file="ISupplierBankChangeNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Delivers the notices about bank detail changes, after the change is stored.</summary>
public interface ISupplierBankChangeNotifier
{
    /// <summary>Delivers one notice.</summary>
    /// <param name="notice">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the notice is handed to the transport.</returns>
    public Task NotifyAsync(SupplierBankChangeNotice notice, CancellationToken cancellationToken);
}
