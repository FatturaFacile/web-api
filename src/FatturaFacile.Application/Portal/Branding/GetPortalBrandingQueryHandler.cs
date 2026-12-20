// <copyright file="GetPortalBrandingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using MediatR;

namespace FatturaFacile.Application.Portal.Branding;

/// <summary>
/// Handles <see cref="GetPortalBrandingQuery"/>.
/// </summary>
/// <param name="branding">The portal branding resolver.</param>
public sealed class GetPortalBrandingQueryHandler(PortalBrandingResolver branding)
    : IRequestHandler<GetPortalBrandingQuery, PortalBrandingDto>
{
    /// <inheritdoc/>
    public Task<PortalBrandingDto> Handle(GetPortalBrandingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalBrandingDto> HandleCoreAsync(GetPortalBrandingQuery request, CancellationToken cancellationToken)
    {
        var setting = await branding.ResolveAsync(request.Host, request.Slug, cancellationToken).ConfigureAwait(false)
            ?? throw PortalErrors.PortalNotFound();

        var tenant = await branding.ResolveTenantAsync(setting, cancellationToken).ConfigureAwait(false);

        return new PortalBrandingDto(
            tenant?.Name,
            setting.PortalSlug,
            setting.LogoUrl,
            setting.FaviconUrl,
            setting.PrimaryColor,
            setting.SecondaryColor,
            setting.SupportEmail,
            setting.PrivacyPolicyUrl,
            tenant?.Country);
    }
}
