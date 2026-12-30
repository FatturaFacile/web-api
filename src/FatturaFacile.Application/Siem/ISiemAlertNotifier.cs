// <copyright file="ISiemAlertNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>Tells the owners and administrators of a tenant about a security alert. It never fails the caller.</summary>
public interface ISiemAlertNotifier
{
    /// <summary>Sends an alert.</summary>
    /// <param name="alert">The alert.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task NotifyAsync(SiemAlert alert, CancellationToken cancellationToken);
}
