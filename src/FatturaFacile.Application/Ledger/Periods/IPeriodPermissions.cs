// <copyright file="IPeriodPermissions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// The permissions of the accounting period operations, answered by the role and attribute based access control.
/// </summary>
public interface IPeriodPermissions
{
    /// <summary>
    /// Tells whether the current user holds a permission. A request without user holds none.
    /// </summary>
    /// <param name="permission">The permission, as "finance.period.lock".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the permission is granted.</returns>
    public Task<bool> HasAsync(string permission, CancellationToken cancellationToken);

    /// <summary>
    /// Requires a permission of the current user.
    /// </summary>
    /// <param name="permission">The permission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the permission is granted.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user does not hold the permission.</exception>
    public Task RequireAsync(string permission, CancellationToken cancellationToken);
}
