// <copyright file="IVendorRatingNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Delivers the notices about rating downgrades.</summary>
public interface IVendorRatingNotifier
{
    /// <summary>Sends a notice.</summary>
    /// <param name="notice">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task NotifyAsync(VendorRatingDowngradeNotice notice, CancellationToken cancellationToken);
}
