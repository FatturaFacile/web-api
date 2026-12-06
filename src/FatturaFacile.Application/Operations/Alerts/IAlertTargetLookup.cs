// <copyright file="IAlertTargetLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Checks that the target of an alert exists in the active tenant (Laravel "findOrFail" on the target model).
/// </summary>
public interface IAlertTargetLookup
{
    /// <summary>
    /// Determines whether a target exists.
    /// </summary>
    /// <param name="alias">The target alias (see "AlertTargetTypes").</param>
    /// <param name="id">The target identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the target exists and is visible to the tenant.</returns>
    public Task<bool> ExistsAsync(string alias, Guid id, CancellationToken cancellationToken);
}
