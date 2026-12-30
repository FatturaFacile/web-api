// <copyright file="SendCampaignTestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Communication;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="SendCampaignTestCommand"/>.</summary>
/// <param name="rules">The campaign rules.</param>
/// <param name="messages">Writes the messages of a list.</param>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="currentUser">The signed-in user.</param>
public sealed class SendCampaignTestCommandHandler(
    CommunicationCampaigns rules, CampaignListMessages messages, CommunicationDispatcher dispatcher, ICurrentUserService currentUser)
    : IRequestHandler<SendCampaignTestCommand, DeliveryLogDto>
{
    /// <inheritdoc/>
    public Task<DeliveryLogDto> Handle(SendCampaignTestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DeliveryLogDto> HandleCoreAsync(SendCampaignTestCommand request, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var address = currentUser.Email;
        if (!CommunicationRules.IsRecipient(CommunicationChannelCodes.Email, address))
        {
            throw CommunicationErrors.NoRecipient();
        }

        var message = await messages.WriteAsync(campaign, request.Position, cancellationToken).ConfigureAwait(false);
        var setting = await dispatcher.SettingAsync(campaign.Channel, cancellationToken).ConfigureAwait(false);
        return await dispatcher.DispatchAsync(new OutboundMessage(campaign.Channel, address!, message.Subject, message.Body), setting, cancellationToken)
            .ConfigureAwait(false);
    }
}
