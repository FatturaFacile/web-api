// <copyright file="DeniedPeriodPermissions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// The period permissions of a host without role based access control (the desktop postings): nobody is privileged.
/// </summary>
public sealed class DeniedPeriodPermissions : IPeriodPermissions
{
    /// <inheritdoc/>
    public Task<bool> HasAsync(string permission, CancellationToken cancellationToken) => Task.FromResult(false);

    /// <inheritdoc/>
    public Task RequireAsync(string permission, CancellationToken cancellationToken) => Task.FromException(new ForbiddenAccessException());
}
