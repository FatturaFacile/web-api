// <copyright file="ITwoFactorGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// The TOTP and recovery code operations of an account, implemented over ASP.NET Core Identity: the authenticator key
/// and the recovery code hashes are protected at rest.
/// </summary>
public interface ITwoFactorGateway
{
    /// <summary>
    /// Gets the second factor state of an account.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state.</returns>
    public Task<TwoFactorState> GetStateAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Generates a new authenticator secret; it stays pending until confirmed.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The enrolment material.</returns>
    public Task<TotpSetup> BeginTotpSetupAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Confirms the pending authenticator with a code, enables the second factor and issues the recovery codes.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="code">The code shown by the authenticator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recovery codes, or <see langword="null"/> when the code does not match.</returns>
    public Task<IReadOnlyList<string>?> ConfirmTotpAsync(Guid userId, string code, CancellationToken cancellationToken);

    /// <summary>
    /// Verifies a TOTP code or redeems a recovery code.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="code">The TOTP code.</param>
    /// <param name="recoveryCode">The recovery code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a valid code was presented.</returns>
    public Task<bool> VerifyAsync(Guid userId, string? code, string? recoveryCode, CancellationToken cancellationToken);

    /// <summary>
    /// Disables the second factor and forgets the authenticator and the recovery codes.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the account was updated.</returns>
    public Task DisableAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces the recovery codes.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new recovery codes.</returns>
    public Task<IReadOnlyList<string>> RegenerateRecoveryCodesAsync(Guid userId, CancellationToken cancellationToken);
}
