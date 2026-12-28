// <copyright file="PreviewNotificationTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="PreviewNotificationTemplateCommand"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="templates">The templates.</param>
/// <param name="renderer">The renderer.</param>
/// <param name="directory">The member accounts.</param>
public sealed class PreviewNotificationTemplateCommandHandler(NotificationUser user, IRepository<NotificationEmailTemplate> templates, NotificationEmailRenderer renderer, IMemberDirectory directory) : IRequestHandler<PreviewNotificationTemplateCommand, NotificationEmail>
{
    /// <inheritdoc/>
    public Task<NotificationEmail> Handle(PreviewNotificationTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationEmail> HandleCoreAsync(PreviewNotificationTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Template", request.Id.ToString());
        var accounts = await directory.ListAsync([user.RequireId()], cancellationToken).ConfigureAwait(false);
        var variables = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["user_name"] = accounts.Count > 0 ? accounts[0].Name : "Demo User",
            ["title"] = "Sample Notification",
            ["message"] = "This is a preview of your branded transactional email.",
            ["deep_link"] = "/notifications",
        };
        foreach (var pair in request.Variables ?? new Dictionary<string, string>(StringComparer.Ordinal))
        {
            variables[pair.Key] = pair.Value;
        }

        var branding = await renderer.BrandingAsync(cancellationToken).ConfigureAwait(false);
        return NotificationEmailRenderer.Render(template, branding, variables);
    }
}
