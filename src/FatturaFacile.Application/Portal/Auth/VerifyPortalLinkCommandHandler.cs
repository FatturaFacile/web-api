// <copyright file="VerifyPortalLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Portal.Auth;

/// <summary>
/// Handles <see cref="VerifyPortalLinkCommand"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="settings">The portal setting repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="mailer">The portal mailer.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyPortalLinkCommandHandler(
    PortalTokenService tokenService,
    IRepository<Contact> contacts,
    IRepository<PortalSetting> settings,
    IRepository<Tenant> tenants,
    IPortalMailer mailer,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyPortalLinkCommand, PortalAuthVerifyResultDto>
{
    /// <summary>The OTP lifetime in minutes.</summary>
    public const int OtpLifetimeMinutes = 10;

    /// <summary>The maximum number of failed OTP attempts before the link is revoked.</summary>
    public const int OtpMaxAttempts = 5;

    /// <summary>The bearer session lifetime in hours.</summary>
    public const int SessionLifetimeHours = 8;

    private static readonly IReadOnlyList<string> PortalAbilities = ["portal:customer"];

    /// <inheritdoc/>
    public Task<PortalAuthVerifyResultDto> Handle(VerifyPortalLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string HashOtp(Guid loginId, string code)
    {
        var key = Encoding.UTF8.GetBytes($"{loginId:N}|portal-otp-v1");
        var data = Encoding.UTF8.GetBytes(code);
        return Convert.ToHexStringLower(HMACSHA256.HashData(key, data));
    }

    private static bool OtpMatches(string storedHash, Guid loginId, string otp)
    {
        var expected = Encoding.UTF8.GetBytes(storedHash);
        var actual = Encoding.UTF8.GetBytes(HashOtp(loginId, otp));
        return expected.Length == actual.Length && CryptographicOperations.FixedTimeEquals(expected, actual);
    }

    private async Task<PortalAuthVerifyResultDto> HandleCoreAsync(VerifyPortalLinkCommand request, CancellationToken cancellationToken)
    {
        var login = await tokenService.ResolveTokenAsync(request.Token, PortalAccessToken.LoginTokenType, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(login.ContactId, cancellationToken).ConfigureAwait(false)
            ?? throw PortalErrors.LinkNotFound();

        var tenantSettings = await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var setting = tenantSettings.FirstOrDefault();

        if (setting?.RequireOtp == true)
        {
            if (string.IsNullOrEmpty(request.Otp))
            {
                await IssueOtpAsync(login, contact, cancellationToken).ConfigureAwait(false);
                return new PortalAuthVerifyResultDto("otp_required");
            }

            await CheckOtpAsync(login, request.Otp, cancellationToken).ConfigureAwait(false);
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        login.MarkUsed(now);

        if (request.AcceptPrivacy && contact.PortalConsentAt is null)
        {
            contact.RecordPortalConsent(now);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var sessionExpiresAt = now.AddHours(SessionLifetimeHours);
        var (sessionToken, sessionModel) = await tokenService.CreateTokenAsync(
            contact,
            PortalAccessToken.SessionTokenType,
            sessionExpiresAt,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["method"] = "magic_link",
            ["consent_recorded"] = contact.PortalConsentAt is not null,
        };

        _ = await tokenService.LogActivityAsync(
            sessionModel,
            "portal_login",
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            metadata: metadata,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return new PortalAuthVerifyResultDto(
            "authenticated",
            sessionToken,
            "Bearer",
            PortalAbilities,
            sessionModel.ExpiresAt,
            PortalCustomerFormatter.ToDto(contact));
    }

    private async Task IssueOtpAsync(PortalAccessToken login, Contact contact, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        if (login.OtpHash is not null && login.OtpExpiresAt is { } expires && expires > now)
        {
            return;
        }

        var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
        login.SetOtp(HashOtp(login.Id, code), now.AddMinutes(OtpLifetimeMinutes));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        if (string.IsNullOrWhiteSpace(contact.Email))
        {
            return;
        }

        var tenant = login.TenantId is { } tid
            ? await tenants.GetByIdAsync(tid, cancellationToken).ConfigureAwait(false)
            : null;

        await mailer.SendOtpAsync(
            new PortalOtpMail(
                contact.Email,
                PortalCustomerFormatter.DisplayName(contact),
                code,
                OtpLifetimeMinutes,
                tenant?.Name ?? string.Empty),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckOtpAsync(PortalAccessToken login, string otp, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        if (login.OtpHash is null || login.OtpExpiresAt is not { } expires || expires <= now)
        {
            login.ClearOtp();
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw PortalErrors.OtpInvalid();
        }

        if (login.OtpAttempts >= OtpMaxAttempts)
        {
            login.Revoke(now);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw PortalErrors.OtpLocked();
        }

        if (!OtpMatches(login.OtpHash, login.Id, otp))
        {
            login.IncrementOtpAttempts();
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw PortalErrors.OtpInvalid();
        }
    }
}
