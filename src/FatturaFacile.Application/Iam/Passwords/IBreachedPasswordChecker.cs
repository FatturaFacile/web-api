// <copyright file="IBreachedPasswordChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Tells whether a password appears in a known data breach. The default implementation reports nothing as breached,
/// because the platform has no breach corpus; register a k-anonymity range lookup (for example Pwned Passwords) to
/// make the "check_breached" policy effective.
/// </summary>
public interface IBreachedPasswordChecker
{
    /// <summary>
    /// Checks a password.
    /// </summary>
    /// <param name="password">The candidate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the password is known to be breached.</returns>
    public Task<bool> IsBreachedAsync(string password, CancellationToken cancellationToken);
}
