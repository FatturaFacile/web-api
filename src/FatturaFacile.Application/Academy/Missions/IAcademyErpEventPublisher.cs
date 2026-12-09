// <copyright file="IAcademyErpEventPublisher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// Port through which the business flows tell the Academy that an ERP event happened, so that started missions waiting
/// for it complete. Publishing never throws into the business flow and does nothing without an active tenant.
/// </summary>
public interface IAcademyErpEventPublisher
{
    /// <summary>
    /// Publishes an ERP event for the active tenant after the business operation saved its changes.
    /// </summary>
    /// <param name="eventName">The event name, one of <see cref="AcademyErpEvents"/>.</param>
    /// <param name="payload">The event payload; the tenant and the user are added.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event was offered to the Academy.</returns>
    public Task PublishAsync(string eventName, IReadOnlyDictionary<string, object?>? payload, CancellationToken cancellationToken);
}
