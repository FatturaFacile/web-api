// <copyright file="TestChannelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="TestChannelCommand"/>.</summary>
/// <param name="dispatcher">The dispatcher.</param>
public sealed class TestChannelCommandHandler(CommunicationDispatcher dispatcher) : IRequestHandler<TestChannelCommand, DeliveryLogDto>
{
    private const string Subject = "Test message";

    private const string Body = "This is a test message sent from your ERP to check the channel configuration.";

    private const string Code = "channel.test";

    /// <inheritdoc/>
    public Task<DeliveryLogDto> Handle(TestChannelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DeliveryLogDto> HandleCoreAsync(TestChannelCommand request, CancellationToken cancellationToken)
    {
        if (!CommunicationChannelCodes.All.Contains(request.Channel, StringComparer.Ordinal))
        {
            throw CommunicationErrors.UnknownChannel();
        }

        if (!CommunicationRules.IsRecipient(request.Channel, request.Recipient))
        {
            throw CommunicationErrors.InvalidRecipient();
        }

        var setting = await dispatcher.SettingAsync(request.Channel, cancellationToken).ConfigureAwait(false);
        return setting is null && !string.Equals(request.Channel, CommunicationChannelCodes.Email, StringComparison.Ordinal)
            ? throw CommunicationErrors.ChannelNotConfigured()
            : await dispatcher.DispatchAsync(new OutboundMessage(request.Channel, request.Recipient!, Subject, Body, Code), setting, cancellationToken).ConfigureAwait(false);
    }
}
