// <copyright file="GetNotificationBrandingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Platform;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="GetNotificationBrandingQuery"/>.</summary>
/// <param name="renderer">The renderer.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetNotificationBrandingQueryHandler(NotificationEmailRenderer renderer, IMapper mapper) : IRequestHandler<GetNotificationBrandingQuery, NotificationBrandingDto>
{
    /// <inheritdoc/>
    public Task<NotificationBrandingDto> Handle(GetNotificationBrandingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<NotificationBrandingDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var branding = await renderer.BrandingAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<NotificationBrandingDto>(branding ?? new NotificationBrandingSetting());
    }
}
