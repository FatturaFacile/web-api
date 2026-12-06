// <copyright file="VerifyTwoFactorChallengeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Handles <see cref="VerifyTwoFactorChallengeCommand"/>.
/// </summary>
/// <param name="resolver">The challenge resolver.</param>
/// <param name="store">The challenge store.</param>
/// <param name="verifiers">The verifiers of the second factor methods.</param>
/// <param name="factors">The second factor facts of the accounts.</param>
/// <param name="policies">The security policies.</param>
/// <param name="devices">The trusted devices.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="client">The client information.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="tenantProvider">The tenant scope of the request (set to the tenant of the challenge, because the request is anonymous).</param>
public sealed class VerifyTwoFactorChallengeCommandHandler(
    ChallengeResolver resolver,
    ITwoFactorChallengeStore store,
    IEnumerable<IFactorVerifier> verifiers,
    IFactorAccountGateway factors,
    ISecurityPolicyProvider policies,
    IRepository<TrustedDevice> devices,
    ISecurityAuditWriter audit,
    IClientInfo client,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    ITenantProvider tenantProvider) : IRequestHandler<VerifyTwoFactorChallengeCommand, ChallengeOutcome>
{
    /// <summary>The error code returned when the failed answers exhausted the challenge.</summary>
    public const string ExhaustedCode = "two_factor_challenge_exhausted";

    /// <summary>The error code returned when the tenant policy refuses the method.</summary>
    public const string MethodNotAllowedCode = "two_factor_method_not_allowed";

    /// <summary>The number of wrong answers after which the challenge is discarded.</summary>
    public const int MaxFailedAttempts = 5;

    /// <summary>The validity of a trusted device.</summary>
    public static readonly TimeSpan TrustedDeviceLifetime = TimeSpan.FromDays(30);

    /// <inheritdoc/>
    public Task<ChallengeOutcome> Handle(VerifyTwoFactorChallengeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string FieldOf(string method) => method switch
    {
        FactorMethods.Recovery => "recovery_code",
        FactorMethods.Email => "email_code",
        FactorMethods.Sms => "sms_code",
        FactorMethods.Push => "push.request_id",
        _ => "code",
    };

    private async Task<ChallengeOutcome> HandleCoreAsync(VerifyTwoFactorChallengeCommand request, CancellationToken cancellationToken)
    {
        var resolved = await resolver.RequireAsync(request.ChallengeToken!, cancellationToken).ConfigureAwait(false);
        var challenge = resolved.Challenge;
        if (tenantProvider.TenantId is null)
        {
            tenantProvider.SetTenant(challenge.TenantId);
        }

        var profile = await factors.FindAsync(challenge.UserId, cancellationToken).ConfigureAwait(false);
        if (profile is not { IsActive: true, EmailConfirmed: true })
        {
            await store.ForgetAsync(resolved.TokenHash, cancellationToken).ConfigureAwait(false);
            throw RequestValidationException.ForField("challenge_token", "The challenge is invalid or has expired. Sign in again.");
        }

        var answer = new ChallengeAnswer(request.Code, request.RecoveryCode, request.EmailCode, request.SmsCode, request.PushRequestId);
        var method = answer.Method ?? throw RequestValidationException.ForField("code", "The code field is required.");
        await EnsureAllowedAsync(challenge, method, cancellationToken).ConfigureAwait(false);
        var verifier = verifiers.FirstOrDefault(v => string.Equals(v.Method, method, StringComparison.Ordinal))
            ?? throw RequestValidationException.ForField(FieldOf(method), "The selected second factor method is not available.");
        if (!await verifier.VerifyAsync(challenge.UserId, answer.Secret, cancellationToken).ConfigureAwait(false))
        {
            await FailAsync(resolved, method, cancellationToken).ConfigureAwait(false);
        }

        await store.ForgetAsync(resolved.TokenHash, cancellationToken).ConfigureAwait(false);
        var deviceToken = request.RememberDevice ? await RememberAsync(challenge.UserId, request.DeviceName, cancellationToken).ConfigureAwait(false) : null;
        await audit.RecordAsync(
            new SecurityAuditRecord { EventType = SecurityAuditEvents.TwoFactorChallengePassed, SubjectUserId = challenge.UserId, TenantId = challenge.TenantId, AuthMethod = "password", MfaMethod = method },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ChallengeOutcome(challenge.UserId, challenge.UseCookies, deviceToken);
    }

    [SuppressMessage("Major Code Smell", "S2302:\"nameof\" should be used", Justification = "The literals are user-facing messages that merely mention the word method, not parameter names.")]
    private async Task EnsureAllowedAsync(TwoFactorChallenge challenge, string method, CancellationToken cancellationToken)
    {
        if (string.Equals(method, FactorMethods.Recovery, StringComparison.Ordinal))
        {
            return;
        }

        if (!challenge.Methods.Contains(method, StringComparer.Ordinal))
        {
            throw RequestValidationException.ForField(FieldOf(method), "The selected second factor method is not available for this sign-in.");
        }

        var policy = await policies.ForTenantAsync(challenge.TenantId, cancellationToken).ConfigureAwait(false);
        if (policy.AllowedMfaMethods.Count > 0 && !policy.AllowedMfaMethods.Contains(method, StringComparer.Ordinal))
        {
            throw new ForbiddenAccessException(MethodNotAllowedCode, "The security policy of the tenant does not allow this second factor method.");
        }
    }

    private async Task FailAsync(ResolvedChallenge resolved, string method, CancellationToken cancellationToken)
    {
        var challenge = resolved.Challenge;
        var failures = await store.RecordFailureAsync(resolved.TokenHash, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(
            new SecurityAuditRecord { EventType = SecurityAuditEvents.TwoFactorChallengeFailed, Success = false, SubjectUserId = challenge.UserId, TenantId = challenge.TenantId, AuthMethod = "password", MfaMethod = method, Reason = "invalid_code" },
            cancellationToken).ConfigureAwait(false);
        var exhausted = failures >= MaxFailedAttempts;
        if (exhausted)
        {
            await store.ForgetAsync(resolved.TokenHash, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        DomainException error = exhausted
            ? new ForbiddenAccessException(ExhaustedCode, "Too many wrong answers. Sign in again.")
            : RequestValidationException.ForField(FieldOf(method), "The two-factor code is invalid.");
        throw error;
    }

    private async Task<string> RememberAsync(Guid userId, string? deviceName, CancellationToken cancellationToken)
    {
        var token = OpaqueToken.Generate();
        var device = new TrustedDevice(userId, OpaqueToken.Hash(token), clock.UtcNow.Add(TrustedDeviceLifetime));
        device.Describe(deviceName ?? client.UserAgent, client.IpAddress);
        await devices.AddAsync(device, cancellationToken).ConfigureAwait(false);
        return token;
    }
}
