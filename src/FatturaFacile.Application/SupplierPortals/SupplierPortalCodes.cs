// <copyright file="SupplierPortalCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The one-time codes of suppliers: the second factor and its setup. Stored as hashed tokens.</summary>
/// <param name="tokens">The tokens.</param>
/// <param name="companies">The tenants.</param>
/// <param name="mailer">The mailer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SupplierPortalCodes(
    IRepository<PortalAccessToken> tokens,
    IRepository<Tenant> companies,
    IPortalMailer mailer,
    TimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>The lifetime of a code in minutes.</summary>
    public const int CodeMinutes = 10;

    /// <summary>The wrong codes that revoke a challenge.</summary>
    public const int MaxAttempts = 5;

    /// <summary>The scope of the second factor asked at sign-in.</summary>
    public const string SecondFactorScope = "supplier_portal_2fa";

    /// <summary>The scope of the codes that turn the email second factor on or off.</summary>
    public const string ManageScope = "supplier_portal_2fa_manage";

    /// <summary>The hash under which a code of a challenge is stored.</summary>
    /// <param name="challengeId">The challenge.</param>
    /// <param name="code">The code.</param>
    /// <returns>The hash.</returns>
    public static string Hash(Guid challengeId, string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        return Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes($"{challengeId:N}|supplier-portal-code-v1"), Encoding.UTF8.GetBytes(code)));
    }

    /// <summary>Whether a typed code is the one of a challenge.</summary>
    /// <param name="challenge">The challenge.</param>
    /// <param name="code">The code typed.</param>
    /// <returns>Whether it is.</returns>
    public static bool Matches(PortalAccessToken challenge, string code)
    {
        ArgumentNullException.ThrowIfNull(challenge);
        ArgumentNullException.ThrowIfNull(code);
        return challenge.OtpHash is not null
            && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(challenge.OtpHash), Encoding.UTF8.GetBytes(Hash(challenge.Id, code.Replace(" ", string.Empty, StringComparison.Ordinal))));
    }

    /// <summary>Opens a challenge for a user, ends the open ones of the same purpose, saves, and mails the code when there is one.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="user">The portal user.</param>
    /// <param name="scope">The purpose.</param>
    /// <param name="mailCode">Whether a code is made and mailed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plaintext token that names the challenge.</returns>
    public Task<string> IssueAsync(Supplier supplier, SupplierPortalUser user, string scope, bool mailCode, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(user);
        return IssueCoreAsync(supplier, user, scope, mailCode, cancellationToken);
    }

    /// <summary>Uses a mailed code of a purpose once; every try counts.</summary>
    /// <param name="userId">The portal user.</param>
    /// <param name="scope">The purpose.</param>
    /// <param name="code">The code typed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the code was right.</returns>
    public async Task<bool> ConsumeAsync(Guid userId, string scope, string code, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var open = await tokens.ListAsync(t => t.ScopeId == userId && t.ScopeType == scope && t.RevokedAt == null && t.UsedAt == null, cancellationToken).ConfigureAwait(false);
        var candidate = open.FirstOrDefault(t => t.IsValid(now) && t.OtpHash is not null && t.OtpAttempts < MaxAttempts);
        if (candidate is null)
        {
            return false;
        }

        var challenge = await tokens.GetByIdAsync(candidate.Id, cancellationToken).ConfigureAwait(false);
        if (challenge?.IsValid(now) != true || challenge.OtpAttempts >= MaxAttempts)
        {
            return false;
        }

        challenge.IncrementOtpAttempts();
        var right = Matches(challenge, code);
        if (right)
        {
            challenge.MarkUsed(now);
        }
        else if (challenge.OtpAttempts >= MaxAttempts)
        {
            challenge.Revoke(now);
        }

        // The attempt counter is a concurrency token and is saved with every try.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return right;
    }

    private async Task<string> IssueCoreAsync(Supplier supplier, SupplierPortalUser user, string scope, bool mailCode, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var previous = await tokens.ListAsync(t => t.ScopeId == user.Id && t.ScopeType == scope && t.RevokedAt == null && t.UsedAt == null, cancellationToken).ConfigureAwait(false);
        foreach (var old in previous)
        {
            old.Revoke(now);
            tokens.Update(old);
        }

        var plaintext = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
        var challenge = new PortalAccessToken(
            supplier.ContactId ?? supplier.Id,
            PortalTokenService.HashToken(plaintext),
            SupplierPortalVocabulary.ChallengeTokenType,
            now.AddMinutes(CodeMinutes),
            isSingleUse: true);
        challenge.AssignTenant(supplier.TenantId);
        challenge.LimitTo(scope, user.Id);
        string? code = null;
        if (mailCode)
        {
            code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
            challenge.SetOtp(Hash(challenge.Id, code), now.AddMinutes(CodeMinutes));
        }

        await tokens.AddAsync(challenge, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (code is not null)
        {
            var company = supplier.TenantId is { } tenantId ? await companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;

            // Only the code is mailed, never a link built from request headers.
            await mailer.SendOtpAsync(new PortalOtpMail(user.Email, user.Name, code, CodeMinutes, company?.Name ?? string.Empty), cancellationToken).ConfigureAwait(false);
        }

        return plaintext;
    }
}
