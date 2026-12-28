// <copyright file="TestNotificationTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="TestNotificationTemplateCommand"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="templates">The templates.</param>
/// <param name="renderer">The renderer.</param>
/// <param name="directory">The member accounts.</param>
/// <param name="dispatcher">The e-mail channel of the company.</param>
public sealed class TestNotificationTemplateCommandHandler(NotificationUser user, IRepository<NotificationEmailTemplate> templates, NotificationEmailRenderer renderer, IMemberDirectory directory, CommunicationDispatcher dispatcher) : IRequestHandler<TestNotificationTemplateCommand, NotificationTestSendDto>
{
    /// <inheritdoc/>
    public Task<NotificationTestSendDto> Handle(TestNotificationTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationTestSendDto> HandleCoreAsync(TestNotificationTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Template", request.Id.ToString());
        var accounts = await directory.ListAsync([user.RequireId()], cancellationToken).ConfigureAwait(false);
        var own = accounts.Count > 0 ? accounts[0].Email : null;
        var recipient = string.IsNullOrWhiteSpace(request.Email) ? own : request.Email;
        if (string.IsNullOrWhiteSpace(recipient))
        {
            throw new FieldRuleViolationException("recipient_required", "email", "A recipient address is required.");
        }

        var branding = await renderer.BrandingAsync(cancellationToken).ConfigureAwait(false);
        var mail = NotificationEmailRenderer.Render(template, branding, new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["user_name"] = accounts.Count > 0 ? accounts[0].Name : "Test User",
            ["title"] = "[TEST] " + template.Subject,
            ["message"] = "Test email dispatched from Notification Center.",
            ["deep_link"] = "/notifications",
        });
        var setting = await dispatcher.SettingAsync(CommunicationChannelCodes.Email, cancellationToken).ConfigureAwait(false);
        var message = new OutboundMessage(CommunicationChannelCodes.Email, recipient, "[TEST] " + mail.Subject, mail.Html, template.EventKey, template.Locale) { IsHtml = true };
        var log = await dispatcher.DispatchAsync(message, setting, cancellationToken).ConfigureAwait(false);
        return new NotificationTestSendDto(log.Status, recipient);
    }
}
