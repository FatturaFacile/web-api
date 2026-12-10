// <copyright file="CreateEcommerceChannelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Handles <see cref="CreateEcommerceChannelCommand"/>.
/// </summary>
/// <param name="catalogue">The channels.</param>
/// <param name="channels">The channel repository.</param>
/// <param name="writer">The writer of the channel fields.</param>
/// <param name="secrets">The secrets of the channels.</param>
/// <param name="presenter">The channel presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateEcommerceChannelCommandHandler(
    EcommerceChannelCatalogue catalogue,
    IRepository<EcommerceChannel> channels,
    EcommerceChannelWriter writer,
    EcommerceChannelSecrets secrets,
    EcommerceChannelPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateEcommerceChannelCommand, EcommerceChannelDto>
{
    /// <inheritdoc/>
    public Task<EcommerceChannelDto> Handle(CreateEcommerceChannelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EcommerceChannelDto> HandleCoreAsync(CreateEcommerceChannelCommand command, CancellationToken cancellationToken)
    {
        var name = command.Name.Value!;
        var driver = command.Driver.Value!;
        await catalogue.RequireFreeNameAsync(name, except: null, cancellationToken).ConfigureAwait(false);
        var credentials = EcommerceChannelWriter.MergeCredentials(new Dictionary<string, string>(StringComparer.Ordinal), command.Credentials.Value);
        EcommerceChannelWriter.RequireWorkingConfiguration(driver, credentials, command.ApiUrl.Value);
        var channel = new EcommerceChannel(name, driver, secrets.ProtectCredentials(credentials));
        writer.Apply(channel, command, credentials);
        channel.SetProtectedWebhookSecret(secrets.ProtectSecret(command.WebhookSecret.Value ?? EcommerceChannelSecrets.GenerateWebhookSecret()));
        await channels.AddAsync(channel, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(channel, revealWebhookSecret: true);
    }
}
