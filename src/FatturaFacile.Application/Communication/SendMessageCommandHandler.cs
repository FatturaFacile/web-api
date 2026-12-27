// <copyright file="SendMessageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="SendMessageCommand"/>.</summary>
/// <param name="templates">The template rules.</param>
/// <param name="dispatcher">The dispatcher.</param>
public sealed class SendMessageCommandHandler(CommunicationTemplates templates, CommunicationDispatcher dispatcher)
    : IRequestHandler<SendMessageCommand, DeliveryLogDto>
{
    /// <inheritdoc/>
    public Task<DeliveryLogDto> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private async Task<DeliveryLogDto> HandleCoreAsync(SendMessageInput input, CancellationToken cancellationToken)
    {
        var setting = await dispatcher.SettingAsync(input.Channel!, cancellationToken).ConfigureAwait(false);
        var template = await templates.ResolveAsync(input.TemplateCode!, input.Channel!, CommunicationRules.NormalizeLocale(input.Locale), cancellationToken).ConfigureAwait(false)
            ?? throw CommunicationErrors.NoActiveTemplate();
        var values = CommunicationText.Values(input.Variables);
        var missing = CommunicationText.Placeholders(template.Subject, template.Body).Where(n => !values.ContainsKey(n)).ToList();
        if (missing.Count > 0)
        {
            throw CommunicationErrors.MissingVariables(missing);
        }

        var subject = template.Subject is null ? input.TemplateCode! : CommunicationText.Fill(template.Subject, values, singleLine: true);
        var message = new OutboundMessage(
            input.Channel!, input.Recipient!, subject, CommunicationText.Fill(template.Body, values, singleLine: false), input.TemplateCode, template.Locale);
        return await dispatcher.DispatchAsync(message, setting, cancellationToken).ConfigureAwait(false);
    }
}
