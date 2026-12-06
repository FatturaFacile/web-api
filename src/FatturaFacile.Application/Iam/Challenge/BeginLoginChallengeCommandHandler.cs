// <copyright file="BeginLoginChallengeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Handles <see cref="BeginLoginChallengeCommand"/>.
/// </summary>
/// <param name="accounts">The account gateway (password check).</param>
/// <param name="factors">The second factor facts of the accounts.</param>
/// <param name="policies">The security policies.</param>
/// <param name="store">The challenge store.</param>
/// <param name="devices">The trusted devices.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="tenantProvider">The tenant scope of the request (set to the tenant of the account, because the sign-in is anonymous).</param>
public sealed class BeginLoginChallengeCommandHandler(
    IAccountGateway accounts,
    IFactorAccountGateway factors,
    ISecurityPolicyProvider policies,
    ITwoFactorChallengeStore store,
    IRepository<TrustedDevice> devices,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    ITenantProvider tenantProvider) : IRequestHandler<BeginLoginChallengeCommand, LoginChallengeResult?>
{
    /// <inheritdoc/>
    public Task<LoginChallengeResult?> Handle(BeginLoginChallengeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoginChallengeResult?> HandleCoreAsync(BeginLoginChallengeCommand request, CancellationToken cancellationToken)
    {
        var profile = await factors.FindByEmailAsync(request.Email.Trim(), cancellationToken).ConfigureAwait(false);
        if (profile is not { IsActive: true, EmailConfirmed: true, IsLockedOut: false }
            || !await accounts.CheckPasswordAsync(profile.Id, request.Password, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        if (tenantProvider.TenantId is null)
        {
            tenantProvider.SetTenant(profile.PreferredTenantId);
        }

        var enrolled = profile.EnrolledMethods();
        if (enrolled.Count == 0 || await IsTrustedDeviceAsync(profile.Id, request.TrustedDeviceToken, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        var policy = await policies.ForTenantAsync(profile.PreferredTenantId, cancellationToken).ConfigureAwait(false);
        var methods = policy.AllowedMfaMethods.Count == 0
            ? enrolled
            : [.. enrolled.Where(m => policy.AllowedMfaMethods.Contains(m, StringComparer.Ordinal))];
        if (methods.Count == 0)
        {
            return null;
        }

        var token = OpaqueToken.Generate();
        var challenge = new TwoFactorChallenge(profile.Id, profile.PreferredTenantId, methods, request.UseCookies, clock.UtcNow.Add(ChallengeResolver.Lifetime));
        await store.SaveAsync(OpaqueToken.Hash(token), challenge, cancellationToken).ConfigureAwait(false);
        return new LoginChallengeResult(token, methods, (int)ChallengeResolver.Lifetime.TotalSeconds, request.UseCookies ? "cookie" : "bearer");
    }

    private async Task<bool> IsTrustedDeviceAsync(Guid userId, string? token, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(token))
        {
            return false;
        }

        var hash = OpaqueToken.Hash(token);
        var now = clock.UtcNow;
        var rows = await devices.ListAsync(d => d.UserId == userId && d.TokenHash == hash, cancellationToken).ConfigureAwait(false);
        var device = rows.FirstOrDefault(d => d.IsValid(now));
        if (device is null)
        {
            return false;
        }

        device.Touch(now);
        devices.Update(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
