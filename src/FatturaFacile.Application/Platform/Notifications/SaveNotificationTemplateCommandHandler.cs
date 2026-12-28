// <copyright file="SaveNotificationTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="SaveNotificationTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveNotificationTemplateCommandHandler(IRepository<NotificationEmailTemplate> templates, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<SaveNotificationTemplateCommand, NotificationTemplateDto>
{
    /// <inheritdoc/>
    public Task<NotificationTemplateDto> Handle(SaveNotificationTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationTemplateDto> HandleCoreAsync(SaveNotificationTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Template", request.Id.ToString());
        if (template.TenantId is null)
        {
            var (eventKey, locale) = (template.EventKey, template.Locale);
            var copies = await templates.ListAsync(t => t.TenantId != null && t.EventKey == eventKey && t.Locale == locale, cancellationToken).ConfigureAwait(false);
            if (copies.Count > 0)
            {
                template = await templates.GetByIdAsync(copies[0].Id, cancellationToken).ConfigureAwait(false) ?? copies[0];
            }
            else
            {
                template = new NotificationEmailTemplate { EventKey = eventKey, Locale = locale };
                await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
            }
        }

        template.Subject = request.Subject!;
        template.BodyHtml = request.BodyHtml!;
        template.BodyText = request.BodyText;
        template.IsActive = request.IsActive ?? template.IsActive;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<NotificationTemplateDto>(template);
    }
}
