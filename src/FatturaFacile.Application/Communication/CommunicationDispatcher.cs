// <copyright file="CommunicationDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Communication;

/// <summary>The one place where a message leaves through the driver of a channel and the attempt is logged.</summary>
/// <param name="channels">The configuration rules.</param>
/// <param name="transport">The transport.</param>
/// <param name="logs">The delivery log.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CommunicationDispatcher(
    CommunicationChannelSettings channels,
    ICommunicationTransport transport,
    IRepository<DeliveryLog> logs,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper)
{
    private const int MaxSubjectLength = 255;

    private const int MaxReferenceLength = 255;

    private const int MaxErrorLength = 1000;

    /// <summary>Gets the configuration of a channel.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration, or null when the company never configured it.</returns>
    /// <exception cref="FieldRuleViolationException">The channel is disabled.</exception>
    public async Task<CommunicationChannelSetting?> SettingAsync(string channel, CancellationToken cancellationToken)
    {
        var setting = await channels.FindAsync(channel, cancellationToken).ConfigureAwait(false);
        return setting is { IsEnabled: false } ? throw CommunicationErrors.ChannelDisabled() : setting;
    }

    /// <summary>Sends a message and logs the attempt, successful or not.</summary>
    /// <param name="message">The message.</param>
    /// <param name="setting">The configuration of the channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The log entry.</returns>
    public Task<DeliveryLogDto> DispatchAsync(OutboundMessage message, CommunicationChannelSetting? setting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        return DispatchCoreAsync(message, setting, cancellationToken);
    }

    private static string? Limit(string? value, int length) => value?.Length > length ? value[..length] : value;

    private async Task<DeliveryLogDto> DispatchCoreAsync(OutboundMessage message, CommunicationChannelSetting? setting, CancellationToken cancellationToken)
    {
        var driver = setting?.Driver ?? CommunicationDrivers.DefaultFor(message.Channel);
        var result = await transport.SendAsync(
            new TransportMessage(driver, message.Channel, message.Recipient, message.Subject, message.Body, channels.Credentials(setting).AsReadOnly(), message.Attachment) { IsHtml = message.IsHtml },
            cancellationToken).ConfigureAwait(false);

        DeliveryLog log = new()
        {
            Channel = message.Channel,
            Driver = driver,
            Recipient = message.Recipient,
            Subject = Limit(message.Subject, MaxSubjectLength),
            Status = result.Status,
            ProviderReference = Limit(result.Reference, MaxReferenceLength),
            Error = Limit(result.Error, MaxErrorLength),
            SentBy = currentUser.UserId,
            MessageType = message.MessageType,
            DocumentType = message.DocumentType,
            DocumentId = message.DocumentId,
            TemplateCode = message.TemplateCode,
            Locale = message.Locale,
        };
        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);

        // The message may already be out: the log is written even when the client has gone away.
        _ = await unitOfWork.SaveChangesAsync(CancellationToken.None).ConfigureAwait(false);
        return mapper.Map<DeliveryLogDto>(log);
    }
}
