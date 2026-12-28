// <copyright file="SaveNotificationBrandingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="SaveNotificationBrandingCommand"/>.</summary>
/// <param name="brandings">The branding.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveNotificationBrandingCommandHandler(IRepository<NotificationBrandingSetting> brandings, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<SaveNotificationBrandingCommand, NotificationBrandingDto>
{
    /// <inheritdoc/>
    public Task<NotificationBrandingDto> Handle(SaveNotificationBrandingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationBrandingDto> HandleCoreAsync(SaveNotificationBrandingCommand request, CancellationToken cancellationToken)
    {
        var rows = await brandings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var branding = rows.Count > 0 ? await brandings.GetByIdAsync(rows[0].Id, cancellationToken).ConfigureAwait(false) ?? rows[0] : null;
        if (branding is null)
        {
            branding = new NotificationBrandingSetting();
            await brandings.AddAsync(branding, cancellationToken).ConfigureAwait(false);
        }

        branding.LogoUrl = request.LogoUrl;
        branding.PrimaryColor = request.PrimaryColor!;
        branding.SecondaryColor = request.SecondaryColor!;
        branding.FooterText = request.FooterText;
        branding.SenderName = request.SenderName;
        branding.SenderEmail = request.SenderEmail;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<NotificationBrandingDto>(branding);
    }
}
