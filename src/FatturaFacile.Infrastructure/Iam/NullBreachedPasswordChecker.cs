// <copyright file="NullBreachedPasswordChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Passwords;

namespace FatturaFacile.Infrastructure.Iam;

/// <summary>
/// The default <see cref="IBreachedPasswordChecker"/>: no breach corpus is available, so no password is reported as
/// breached.
/// </summary>
public sealed class NullBreachedPasswordChecker : IBreachedPasswordChecker
{
    /// <inheritdoc/>
    public Task<bool> IsBreachedAsync(string password, CancellationToken cancellationToken) => Task.FromResult(false);
}
