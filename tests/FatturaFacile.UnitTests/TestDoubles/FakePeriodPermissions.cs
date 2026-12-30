// <copyright file="FakePeriodPermissions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Period permissions that grant everything except what a test revokes.
/// </summary>
public sealed class FakePeriodPermissions : IPeriodPermissions
{
    /// <summary>
    /// Gets the permissions the caller does not hold.
    /// </summary>
    public ISet<string> Revoked { get; } = new HashSet<string>(StringComparer.Ordinal);

    /// <inheritdoc/>
    public Task<bool> HasAsync(string permission, CancellationToken cancellationToken) => Task.FromResult(!Revoked.Contains(permission));

    /// <inheritdoc/>
    public Task RequireAsync(string permission, CancellationToken cancellationToken) =>
        Revoked.Contains(permission) ? Task.FromException(new ForbiddenAccessException()) : Task.CompletedTask;
}
