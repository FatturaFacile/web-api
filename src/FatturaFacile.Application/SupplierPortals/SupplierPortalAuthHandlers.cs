// <copyright file="SupplierPortalAuthHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The anonymous sign-in of suppliers and their session.</summary>
/// <param name="store">The repositories.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="tenants">The tenant selection.</param>
/// <param name="codes">The one-time codes.</param>
/// <param name="mailer">The mailer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the sign-in.")]
public sealed class SupplierPortalAuthHandlers(
    SupplierPortalAuthStore store,
    SupplierPortalSessions sessions,
    SupplierActivityRecorder activity,
    ITenantProvider tenants,
    SupplierPortalCodes codes,
    IPortalMailer mailer,
    TimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RedeemSupplierLinkCommand, SupplierPortalSessionDto>,
      IRequestHandler<RequestSupplierLoginCommand, LoginRequestedDto>,
      IRequestHandler<VerifySupplierLoginCommand, SupplierPortalSessionDto>,
      IRequestHandler<GetSupplierSessionQuery, SupplierPortalSessionDto>,
      IRequestHandler<LogoutSupplierCommand, bool>
{
    /// <summary>The lifetime of a sign-in code in minutes.</summary>
    public const int CodeMinutes = 10;

    /// <summary>The wrong codes that revoke a challenge.</summary>
    public const int MaxAttempts = 5;

    private const int MaxAccounts = 5;

    private static readonly TimeSpan AnswerFloor = TimeSpan.FromMilliseconds(1200);

    /// <inheritdoc/>
    public Task<SupplierPortalSessionDto> Handle(RedeemSupplierLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RedeemAsync(request.Token, request.Client, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<LoginRequestedDto> Handle(RequestSupplierLoginCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierPortalSessionDto> Handle(VerifySupplierLoginCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return string.IsNullOrEmpty(request.Token)
            ? VerifyCodeAsync(request.Email!, request.Code!, request.Client, cancellationToken)
            : RedeemAsync(request.Token, request.Client, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierPortalSessionDto> Handle(GetSupplierSessionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(LogoutSupplierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static UnauthenticatedException Rejected() =>
        new("supplier_portal.errors.credentials_rejected", "The link or code is invalid or has expired.");

    private async Task<LoginRequestedDto> HandleCoreAsync(RequestSupplierLoginCommand request, CancellationToken cancellationToken)
    {
        var started = clock.GetTimestamp();
        var normalized = SupplierPortalVocabulary.NormalizeEmail(request.Email);
        var accounts = await store.AccountsAsync(normalized, request.TenantId, MaxAccounts, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        foreach (var account in accounts)
        {
            tenants.SetTenant(account.TenantId);
            var supplier = await store.Suppliers.GetByIdAsync(account.SupplierId, cancellationToken).ConfigureAwait(false);
            if (supplier is null)
            {
                continue;
            }

            var previous = await OpenChallengesAsync(account.Id, cancellationToken).ConfigureAwait(false);
            foreach (var old in previous)
            {
                old.Revoke(now);
                store.Tokens.Update(old);
            }

            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
            var challenge = new PortalAccessToken(
                supplier.ContactId ?? supplier.Id,
                PortalTokenService.HashToken(Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32))),
                SupplierPortalVocabulary.ChallengeTokenType,
                now.AddMinutes(CodeMinutes),
                isSingleUse: true);
            challenge.AssignTenant(account.TenantId);
            challenge.LimitTo(SupplierPortalVocabulary.UserScope, account.Id);
            challenge.SetOtp(SupplierPortalCodes.Hash(challenge.Id, code), now.AddMinutes(CodeMinutes));
            await store.Tokens.AddAsync(challenge, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            var company = account.TenantId is { } tenantId ? await store.Companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;

            // Only the code is mailed: an anonymous request never builds a link, so its headers cannot redirect the supplier.
            await mailer.SendOtpAsync(new PortalOtpMail(account.Email, account.Name, code, CodeMinutes, company?.Name ?? string.Empty), cancellationToken).ConfigureAwait(false);
        }

        // Known and unknown addresses are answered after the same minimum time.
        var remaining = AnswerFloor - clock.GetElapsedTime(started);
        if (remaining > TimeSpan.Zero)
        {
            await Task.Delay(remaining, clock, cancellationToken).ConfigureAwait(false);
        }

        return new LoginRequestedDto("CODE_SENT_IF_ACCOUNT_EXISTS", CodeMinutes * 60);
    }

    private async Task<SupplierPortalSessionDto> HandleCoreAsync(GetSupplierSessionQuery request, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        return SupplierPortalSessions.ToDto(plaintext: null, identity);
    }

    private async Task<bool> HandleCoreAsync(LogoutSupplierCommand request, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        identity.Token.Revoke(clock.GetUtcNow().UtcDateTime);
        store.Tokens.Update(identity.Token);
        await activity.SupplierAsync(identity, "PORTAL_LOGOUT", "session", identity.Token.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task<SupplierPortalSessionDto> RedeemAsync(string token, SupplierPortalClient client, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var found = await store.FindLinkAsync(PortalTokenService.HashToken(token.Trim()), cancellationToken).ConfigureAwait(false);
        if (found?.TenantId is not { } tenantId || found.RedeemedAt is not null || found.RevokedAt is not null || found.ExpiresAt <= now)
        {
            throw Rejected();
        }

        tenants.SetTenant(tenantId);
        var link = await store.Links.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false) ?? throw Rejected();
        if (link.RedeemedAt is not null || link.RevokedAt is not null)
        {
            throw Rejected();
        }

        var supplier = await store.Suppliers.GetByIdAsync(link.SupplierId, cancellationToken).ConfigureAwait(false) ?? throw Rejected();
        var normalized = SupplierPortalVocabulary.NormalizeEmail(link.SentTo);
        var matches = await store.Users.ListAsync(u => u.SupplierId == supplier.Id && u.NormalizedEmail == normalized, cancellationToken).ConfigureAwait(false);

        // The redemption time is a concurrency token and is saved with the session: of two parallel requests only one gets one.
        link.RedeemedAt = now;
        var session = await SignInAsync(supplier, matches.Count > 0 ? matches[0] : null, "PORTAL_LINK_REDEEMED", client, cancellationToken).ConfigureAwait(false);
        var subjectType = link.SubjectId is null ? null : link.Purpose;
        return session.SecondFactor is { } step
            ? session with { SecondFactor = step with { Purpose = link.Purpose, SubjectId = link.SubjectId } }
            : session with { Purpose = link.Purpose, SubjectType = subjectType, SubjectId = link.SubjectId };
    }

    private async Task<IReadOnlyList<PortalAccessToken>> OpenChallengesAsync(Guid userId, CancellationToken cancellationToken)
    {
        var pending = await store.Tokens.ListAsync(t => t.ScopeId == userId && t.ScopeType == SupplierPortalVocabulary.UserScope && t.TokenType == SupplierPortalVocabulary.ChallengeTokenType && t.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        return [.. pending.Where(t => t.UsedAt == null)];
    }

    private async Task<SupplierPortalSessionDto> VerifyCodeAsync(string email, string code, SupplierPortalClient client, CancellationToken cancellationToken)
    {
        var normalized = SupplierPortalVocabulary.NormalizeEmail(email);
        var digits = code.Replace(" ", string.Empty, StringComparison.Ordinal);
        var accounts = await store.AccountsAsync(normalized, tenantId: null, MaxAccounts, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        foreach (var account in accounts)
        {
            tenants.SetTenant(account.TenantId);
            var open = await OpenChallengesAsync(account.Id, cancellationToken).ConfigureAwait(false);
            var candidate = open.FirstOrDefault(t => t.IsValid(now) && t.OtpHash is not null && t.OtpAttempts < MaxAttempts);
            if (candidate is null)
            {
                continue;
            }

            // The attempt is counted with every code, right or wrong, and the counter is a concurrency token: of the parallel
            // requests that read the same count only one is saved and answered, so a code is never compared more than five times.
            var challenge = await store.Tokens.GetByIdAsync(candidate.Id, cancellationToken).ConfigureAwait(false) ?? throw Rejected();
            if (!challenge.IsValid(now) || challenge.OtpAttempts >= MaxAttempts)
            {
                throw Rejected();
            }

            challenge.IncrementOtpAttempts();
            if (!SupplierPortalCodes.Matches(challenge, digits))
            {
                if (challenge.OtpAttempts >= MaxAttempts)
                {
                    challenge.Revoke(now);
                }

                await SaveOrRejectAsync(cancellationToken).ConfigureAwait(false);
                continue;
            }

            var user = await store.Users.GetByIdAsync(account.Id, cancellationToken).ConfigureAwait(false) ?? throw Rejected();
            var supplier = await store.Suppliers.GetByIdAsync(user.SupplierId, cancellationToken).ConfigureAwait(false) ?? throw Rejected();
            challenge.MarkUsed(now);
            return await SignInAsync(supplier, user, "PORTAL_CODE_VERIFIED", client, cancellationToken).ConfigureAwait(false);
        }

        throw Rejected();
    }

    private async Task<SupplierPortalSessionDto> SignInAsync(Supplier supplier, SupplierPortalUser? user, string action, SupplierPortalClient client, CancellationToken cancellationToken)
    {
        if (user is { TwoFactorEnabled: true })
        {
            return await AskSecondFactorAsync(supplier, user, cancellationToken).ConfigureAwait(false);
        }

        var session = await sessions.OpenAsync(supplier, user, cancellationToken).ConfigureAwait(false);
        if (user is not null)
        {
            user.Status = SupplierPortalVocabulary.UserActive;
            user.LastLoginAt = clock.GetUtcNow().UtcDateTime;
            user.LastLoginIp = client.IpAddress;
            store.Users.Update(user);
        }

        var log = new SupplierActivityLog { SupplierId = supplier.Id, ActorType = "supplier", ActorId = user?.Id, Action = action, SubjectType = "supplier", SubjectId = supplier.Id, IpAddress = client.IpAddress };
        log.AssignTenant(supplier.TenantId);
        await store.Logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        await SaveOrRejectAsync(cancellationToken).ConfigureAwait(false);
        return session;
    }

    private async Task<SupplierPortalSessionDto> AskSecondFactorAsync(Supplier supplier, SupplierPortalUser user, CancellationToken cancellationToken)
    {
        // A suspended user or a blocked supplier is refused before any code is sent.
        if (string.Equals(user.Status, SupplierPortalVocabulary.UserSuspended, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.SessionRequired();
        }

        await SaveOrRejectAsync(cancellationToken).ConfigureAwait(false);
        var mailed = string.Equals(user.TwoFactorMethod, SupplierTwoFactorHandlers.Email, StringComparison.Ordinal);
        var token = await codes.IssueAsync(supplier, user, SupplierPortalCodes.SecondFactorScope, mailed, cancellationToken).ConfigureAwait(false);
        var expiresAt = clock.GetUtcNow().UtcDateTime.AddMinutes(CodeMinutes);
        return new SupplierPortalSessionDto(Token: null, expiresAt, supplier.Id, supplier.CompanyName, UserId: null, UserName: null, SupplierPortalVocabulary.GuestRole)
        {
            SecondFactor = new SupplierSecondFactorDto(token, user.TwoFactorMethod!, CodeMinutes * 60),
        };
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
