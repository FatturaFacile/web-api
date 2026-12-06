// <copyright file="PasswordAcceptanceGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Applies the security policy of a user to a new password: composition rules, reuse of previous passwords and known
/// breaches. A refusal is a validation error on the "password" field.
/// </summary>
/// <param name="policies">The policy provider.</param>
/// <param name="accounts">The account gateway.</param>
/// <param name="breached">The breached password lookup.</param>
public sealed class PasswordAcceptanceGuard(ISecurityPolicyProvider policies, IAccountGateway accounts, IBreachedPasswordChecker breached)
{
    /// <summary>
    /// Gets the policy that governs the password of an account: the one of its preferred tenant.
    /// </summary>
    /// <param name="account">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    public Task<SecurityPolicyValues> PolicyOfAsync(AccountInfo account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        return policies.ForTenantAsync(account.PreferredTenantId, cancellationToken);
    }

    /// <summary>
    /// Refuses a password that the policy does not accept.
    /// </summary>
    /// <param name="account">The account.</param>
    /// <param name="candidate">The candidate password.</param>
    /// <param name="policy">The policy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the password is acceptable.</returns>
    /// <exception cref="RequestValidationException">The password is refused (HTTP 422).</exception>
    public Task EnsureAcceptableAsync(AccountInfo account, string candidate, SecurityPolicyValues policy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(policy);
        return EnsureAcceptableCoreAsync(account, candidate, policy, cancellationToken);
    }

    private async Task EnsureAcceptableCoreAsync(AccountInfo account, string candidate, SecurityPolicyValues policy, CancellationToken cancellationToken)
    {
        if (!PasswordPolicyEvaluator.Evaluate(candidate, policy).Valid)
        {
            throw RequestValidationException.ForField("password", "The password does not satisfy the security rules of the tenant.");
        }

        if (await accounts.WasUsedBeforeAsync(account.Id, candidate, policy.PasswordHistoryCount, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("password", "The password was used before and cannot be reused.");
        }

        if (policy.PasswordCheckBreached && await breached.IsBreachedAsync(candidate, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("password", "The password appears in a known data breach.");
        }
    }
}
