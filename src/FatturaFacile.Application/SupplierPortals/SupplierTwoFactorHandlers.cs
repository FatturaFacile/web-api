// <copyright file="SupplierTwoFactorHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The second factor of supplier portal users: setup, removal and the second step of the sign-in.</summary>
/// <param name="store">The repositories of the sign-in.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="portalTokens">The shared token service.</param>
/// <param name="codes">The one-time codes.</param>
/// <param name="secrets">Encrypts the authenticator secrets.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the second factor.")]
public sealed class SupplierTwoFactorHandlers(
    SupplierPortalAuthStore store,
    SupplierPortalSessions sessions,
    PortalTokenService portalTokens,
    SupplierPortalCodes codes,
    ISecretProtector secrets,
    SupplierActivityRecorder activity,
    TimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VerifySupplierSecondFactorCommand, SupplierPortalSessionDto>,
      IRequestHandler<BeginSupplierTwoFactorCommand, SupplierTwoFactorSetupDto>,
      IRequestHandler<EnableSupplierTwoFactorCommand, PortalUserDto>,
      IRequestHandler<SendSupplierTwoFactorCodeCommand, bool>,
      IRequestHandler<DisableSupplierTwoFactorCommand, PortalUserDto>
{
    /// <summary>The authenticator app method.</summary>
    public const string Totp = "totp";

    /// <summary>The mailed code method.</summary>
    public const string Email = "email";

    /// <inheritdoc/>
    public Task<SupplierPortalSessionDto> Handle(VerifySupplierSecondFactorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return VerifyAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierTwoFactorSetupDto> Handle(BeginSupplierTwoFactorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return BeginAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PortalUserDto> Handle(EnableSupplierTwoFactorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return EnableAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(SendSupplierTwoFactorCodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SendAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PortalUserDto> Handle(DisableSupplierTwoFactorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DisableAsync(request, cancellationToken);
    }

    private static UnauthenticatedException Rejected() =>
        new("supplier_portal.errors.second_factor_rejected", "The second factor code is invalid or has expired.");

    private static RequestValidationException InvalidCode() =>
        SupplierPortalErrors.Invalid("invalid_second_factor", "code", "The code is not valid.");

    private static string RequireMethod(string? method) =>
        SupplierPortalVocabulary.IsOneOf(method, Totp, Email) ? method! : throw SupplierPortalErrors.Invalid("second_factor_method", "method", "The method must be totp or email.");

    private async Task<(SupplierPortalIdentity Identity, SupplierPortalUser User)> UserAsync(string? bearer, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(bearer, cancellationToken).ConfigureAwait(false);
        return identity.User is { } user ? (identity, user) : throw SupplierPortalErrors.PortalUserRequired();
    }

    private async Task<SupplierPortalSessionDto> VerifyAsync(VerifySupplierSecondFactorCommand request, CancellationToken cancellationToken)
    {
        PortalAccessToken challenge;
        try
        {
            challenge = await portalTokens.ResolveTokenAsync(request.SecondFactorToken, SupplierPortalVocabulary.ChallengeTokenType, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is EntityNotFoundException or GoneException)
        {
            throw Rejected();
        }

        if (!string.Equals(challenge.ScopeType, SupplierPortalCodes.SecondFactorScope, StringComparison.Ordinal) || challenge.ScopeId is not { } userId || challenge.OtpAttempts >= SupplierPortalCodes.MaxAttempts)
        {
            throw Rejected();
        }

        var user = await store.Users.GetByIdAsync(userId, cancellationToken).ConfigureAwait(false);
        if (user?.TwoFactorEnabled != true || string.Equals(user.Status, SupplierPortalVocabulary.UserSuspended, StringComparison.Ordinal))
        {
            throw Rejected();
        }

        var supplier = await store.Suppliers.GetByIdAsync(user.SupplierId, cancellationToken).ConfigureAwait(false) ?? throw Rejected();
        var now = clock.GetUtcNow().UtcDateTime;
        challenge.IncrementOtpAttempts();
        long? step = null;
        bool valid;
        if (string.Equals(user.TwoFactorMethod, Totp, StringComparison.Ordinal))
        {
            step = user.TwoFactorSecret is { } secret ? SupplierTotp.Verify(secrets.Unprotect(secret), request.Code ?? string.Empty, now, user.TwoFactorLastStep) : null;
            valid = step is not null;
        }
        else
        {
            valid = SupplierPortalCodes.Matches(challenge, request.Code ?? string.Empty);
        }

        if (!valid)
        {
            if (challenge.OtpAttempts >= SupplierPortalCodes.MaxAttempts)
            {
                challenge.Revoke(now);
            }

            await SaveOrRejectAsync(cancellationToken).ConfigureAwait(false);
            throw Rejected();
        }

        challenge.MarkUsed(now);
        user.TwoFactorLastStep = step ?? user.TwoFactorLastStep;
        user.LastLoginAt = now;
        user.LastLoginIp = request.Client.IpAddress;
        store.Users.Update(user);
        var session = await sessions.OpenAsync(supplier, user, cancellationToken).ConfigureAwait(false);
        await activity.SupplierAsync(new SupplierPortalIdentity(supplier, user, challenge), "PORTAL_SECOND_FACTOR_VERIFIED", "portal_user", user.Id, request.Client, cancellationToken).ConfigureAwait(false);
        await SaveOrRejectAsync(cancellationToken).ConfigureAwait(false);
        return session;
    }

    private async Task<SupplierTwoFactorSetupDto> BeginAsync(BeginSupplierTwoFactorCommand request, CancellationToken cancellationToken)
    {
        var method = RequireMethod(request.Method);
        var (identity, user) = await UserAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        if (user.TwoFactorEnabled)
        {
            throw SupplierPortalErrors.Invalid("two_factor_already_enabled", "method", "A second factor is already enabled.");
        }

        if (string.Equals(method, Totp, StringComparison.Ordinal))
        {
            var secret = SupplierTotp.NewSecret();
            user.TwoFactorPendingSecret = secrets.Protect(secret);
            store.Users.Update(user);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return new SupplierTwoFactorSetupDto(Totp, secret, SupplierTotp.Provisioning(secret, user.Email), Sent: false, ExpiresInSeconds: null);
        }

        _ = await codes.IssueAsync(identity.Supplier, user, SupplierPortalCodes.ManageScope, mailCode: true, cancellationToken).ConfigureAwait(false);
        return new SupplierTwoFactorSetupDto(Email, Secret: null, OtpauthUri: null, Sent: true, SupplierPortalCodes.CodeMinutes * 60);
    }

    private async Task<PortalUserDto> EnableAsync(EnableSupplierTwoFactorCommand request, CancellationToken cancellationToken)
    {
        var method = RequireMethod(request.Method);
        var (identity, user) = await UserAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        if (user.TwoFactorEnabled)
        {
            throw SupplierPortalErrors.Invalid("two_factor_already_enabled", "method", "A second factor is already enabled.");
        }

        if (string.Equals(method, Totp, StringComparison.Ordinal))
        {
            var step = (user.TwoFactorPendingSecret is { } pending ? SupplierTotp.Verify(secrets.Unprotect(pending), request.Code ?? string.Empty, clock.GetUtcNow().UtcDateTime) : null)
                ?? throw InvalidCode();
            user.TwoFactorSecret = user.TwoFactorPendingSecret;
            user.TwoFactorLastStep = step;
        }
        else if (!await codes.ConsumeAsync(user.Id, SupplierPortalCodes.ManageScope, request.Code ?? string.Empty, cancellationToken).ConfigureAwait(false))
        {
            throw InvalidCode();
        }

        user.TwoFactorEnabled = true;
        user.TwoFactorMethod = method;
        user.TwoFactorPendingSecret = null;
        return await SaveFactorAsync(identity, user, "PORTAL_2FA_ENABLED", request.Client, cancellationToken).ConfigureAwait(false);
    }

    private async Task<bool> SendAsync(SendSupplierTwoFactorCodeCommand request, CancellationToken cancellationToken)
    {
        var (identity, user) = await UserAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        if (!user.TwoFactorEnabled || !string.Equals(user.TwoFactorMethod, Email, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("two_factor_code_not_by_email", "method", "The second factor does not use a mailed code.");
        }

        _ = await codes.IssueAsync(identity.Supplier, user, SupplierPortalCodes.ManageScope, mailCode: true, cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task<PortalUserDto> DisableAsync(DisableSupplierTwoFactorCommand request, CancellationToken cancellationToken)
    {
        var (identity, user) = await UserAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        if (!user.TwoFactorEnabled)
        {
            throw SupplierPortalErrors.Invalid("two_factor_not_enabled", "code", "No second factor is enabled.");
        }

        var valid = string.Equals(user.TwoFactorMethod, Totp, StringComparison.Ordinal)
            ? user.TwoFactorSecret is { } secret && SupplierTotp.Verify(secrets.Unprotect(secret), request.Code ?? string.Empty, clock.GetUtcNow().UtcDateTime, user.TwoFactorLastStep) is not null
            : await codes.ConsumeAsync(user.Id, SupplierPortalCodes.ManageScope, request.Code ?? string.Empty, cancellationToken).ConfigureAwait(false);
        if (!valid)
        {
            throw InvalidCode();
        }

        user.TwoFactorEnabled = false;
        user.TwoFactorMethod = null;
        user.TwoFactorSecret = null;
        user.TwoFactorPendingSecret = null;
        user.TwoFactorLastStep = null;
        return await SaveFactorAsync(identity, user, "PORTAL_2FA_DISABLED", request.Client, cancellationToken).ConfigureAwait(false);
    }

    private async Task<PortalUserDto> SaveFactorAsync(SupplierPortalIdentity identity, SupplierPortalUser user, string action, SupplierPortalClient client, CancellationToken cancellationToken)
    {
        store.Users.Update(user);
        await sessions.RevokeAsync(user.Id, identity.Token.Id, cancellationToken).ConfigureAwait(false);
        await activity.SupplierAsync(identity, action, "portal_user", user.Id, client, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PortalUserMapping.ToDto(user);
    }

    private async Task SaveOrRejectAsync(CancellationToken cancellationToken)
    {
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (ConflictException)
        {
            throw Rejected();
        }
    }
}
