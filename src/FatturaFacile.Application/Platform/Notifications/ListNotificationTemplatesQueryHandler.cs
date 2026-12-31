// <copyright file="ListNotificationTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="ListNotificationTemplatesQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListNotificationTemplatesQueryHandler(IRepository<NotificationEmailTemplate> templates, IMapper mapper) : IRequestHandler<ListNotificationTemplatesQuery, IReadOnlyList<NotificationTemplateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<NotificationTemplateDto>> Handle(ListNotificationTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<NotificationTemplateDto>> HandleCoreAsync(ListNotificationTemplatesQuery request, CancellationToken cancellationToken)
    {
        var (eventKey, locale) = (request.EventKey, request.Locale);
        var rows = await templates.ListAsync(t => (eventKey == null || t.EventKey == eventKey) && (locale == null || t.Locale == locale), cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(t => t.EventKey, StringComparer.Ordinal).ThenBy(t => t.Locale, StringComparer.Ordinal).Select(mapper.Map<NotificationTemplateDto>)];
    }
}
