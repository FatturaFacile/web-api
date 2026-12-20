// <copyright file="RequestPortalLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Portal.Auth;

/// <summary>
/// Handles <see cref="RequestPortalLinkCommand"/>.
/// </summary>
/// <param name="branding">The portal branding resolver.</param>
/// <param name="tenants">The tenant context provider.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="tokenService">The portal token service.</param>
/// <param name="mailer">The portal mailer.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class RequestPortalLinkCommandHandler(
    PortalBrandingResolver branding,
    ITenantProvider tenants,
    IRepository<Contact> contacts,
    PortalTokenService tokenService,
    IPortalMailer mailer,
    TimeProvider timeProvider)
    : IRequestHandler<RequestPortalLinkCommand, Unit>
{
    /// <summary>The magic-link lifetime in minutes.</summary>
    public const int LinkLifetimeMinutes = 15;

    /// <inheritdoc/>
    public Task<Unit> Handle(RequestPortalLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(RequestPortalLinkCommand request, CancellationToken cancellationToken)
    {
        var setting = await branding.ResolveAsync(request.Host, request.Slug, cancellationToken).ConfigureAwait(false);
        if (setting is null || setting.TenantId is not { } tenantId)
        {
            return Unit.Value;
        }

        var tenant = await branding.ResolveTenantAsync(setting, cancellationToken).ConfigureAwait(false);
        if (tenant is null)
        {
            return Unit.Value;
        }

        tenants.SetTenant(tenantId);

        var targetEmail = request.Email!.Trim();
        var candidates = await contacts.ListAsync(
            c => c.Email != null,
            cancellationToken).ConfigureAwait(false);

        var contact = candidates.FirstOrDefault(c => string.Equals(c.Email?.Trim(), targetEmail, StringComparison.OrdinalIgnoreCase));
        if (contact is null || string.IsNullOrWhiteSpace(contact.Email))
        {
            return Unit.Value;
        }

        var expiresAt = timeProvider.GetUtcNow().UtcDateTime.AddMinutes(LinkLifetimeMinutes);
        var (plaintext, _) = await tokenService.CreateTokenAsync(
            contact,
            PortalAccessToken.LoginTokenType,
            expiresAt,
            isSingleUse: true,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        var fallbackHost = string.IsNullOrWhiteSpace(request.Host) ? "localhost" : request.Host;
        var baseUrl = setting.CustomDomain is not null
            ? new UriBuilder(Uri.UriSchemeHttps, setting.CustomDomain).Uri.GetLeftPart(UriPartial.Authority)
            : (request.FallbackBaseUrl ?? new UriBuilder(Uri.UriSchemeHttps, fallbackHost).Uri.GetLeftPart(UriPartial.Authority)).TrimEnd('/');

        var query = string.IsNullOrWhiteSpace(setting.PortalSlug)
            ? $"token={Uri.EscapeDataString(plaintext)}"
            : $"token={Uri.EscapeDataString(plaintext)}&portal={Uri.EscapeDataString(setting.PortalSlug)}";

        var verifyPath = string.Join('/', "portal", "auth", "verify");
        var verifyUri = new Uri($"{baseUrl}/{verifyPath}?{query}", UriKind.Absolute);

        await mailer.SendMagicLinkAsync(
            new PortalMagicLinkMail(
                contact.Email,
                PortalCustomerFormatter.DisplayName(contact),
                verifyUri.ToString(),
                LinkLifetimeMinutes,
                tenant.Name),
            cancellationToken).ConfigureAwait(false);

        return Unit.Value;
    }
}
