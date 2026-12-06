// <copyright file="IFactorAccountGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Reads and changes the second factor facts of the accounts (implemented over the Identity store).
/// </summary>
public interface IFactorAccountGateway
{
    /// <summary>
    /// Finds an account by identifier.
    /// </summary>
    /// <param name="userId">The account identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile, or <see langword="null"/> when the account does not exist or was deleted.</returns>
    public Task<FactorProfile?> FindAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Finds an account by e-mail address.
    /// </summary>
    /// <param name="email">The address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile, or <see langword="null"/> when no account matches.</returns>
    public Task<FactorProfile?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    /// <summary>
    /// Stores a phone number as the pending SMS factor (a previous confirmation is cleared).
    /// </summary>
    /// <param name="userId">The account identifier.</param>
    /// <param name="phoneNumber">The number in international format.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the number is stored.</returns>
    public Task StartSmsEnrolmentAsync(Guid userId, string phoneNumber, CancellationToken cancellationToken);

    /// <summary>
    /// Confirms a code-channel factor.
    /// </summary>
    /// <param name="userId">The account identifier.</param>
    /// <param name="method">The method ("email" or "sms").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the factor is confirmed.</returns>
    public Task ConfirmAsync(Guid userId, string method, CancellationToken cancellationToken);

    /// <summary>
    /// Removes a code-channel factor.
    /// </summary>
    /// <param name="userId">The account identifier.</param>
    /// <param name="method">The method ("email" or "sms").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the factor is removed.</returns>
    public Task RemoveAsync(Guid userId, string method, CancellationToken cancellationToken);
}
