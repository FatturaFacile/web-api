// <copyright file="IAccountGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Common;

/// <summary>
/// The account operations of the authentication use cases, implemented over ASP.NET Core Identity.
/// </summary>
public interface IAccountGateway
{
    /// <summary>
    /// Finds an account by e-mail address (case-insensitive).
    /// </summary>
    /// <param name="email">The address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account, or <see langword="null"/>.</returns>
    public Task<AccountInfo?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    /// <summary>
    /// Finds an account by identifier.
    /// </summary>
    /// <param name="userId">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account, or <see langword="null"/>.</returns>
    public Task<AccountInfo?> FindByIdAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Clears the failed sign-in attempts and the lock of an account.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the account is unlocked.</returns>
    public Task UnlockAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks the password of an account.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="password">The password.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when it matches.</returns>
    public Task<bool> CheckPasswordAsync(Guid userId, string password, CancellationToken cancellationToken);

    /// <summary>
    /// Determines whether a password matches the current password or one of the last previous passwords of an account.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="password">The candidate password.</param>
    /// <param name="historyCount">How many previous passwords to compare besides the current one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the password was used before.</returns>
    public Task<bool> WasUsedBeforeAsync(Guid userId, string password, int historyCount, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces the password: validates it with the Identity rules, remembers the old hash, stamps the change, clears
    /// the lockout and rotates the security stamp so that the other sign-ins are refused.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="newPassword">The new password.</param>
    /// <param name="viaReset">Whether the change comes from the reset flow.</param>
    /// <param name="historyCount">How many previous hashes to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<PasswordSetResult> SetPasswordAsync(Guid userId, string newPassword, bool viaReset, int historyCount, CancellationToken cancellationToken);

    /// <summary>
    /// Marks the e-mail address of an account as verified.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the account was updated.</returns>
    public Task ConfirmEmailAsync(Guid userId, CancellationToken cancellationToken);
}
