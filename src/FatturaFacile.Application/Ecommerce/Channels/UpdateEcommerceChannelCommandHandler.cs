// <copyright file="UpdateEcommerceChannelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Handles <see cref="UpdateEcommerceChannelCommand"/>.
/// </summary>
/// <param name="catalogue">The channels.</param>
/// <param name="writer">The writer of the channel fields.</param>
/// <param name="secrets">The secrets of the channels.</param>
/// <param name="presenter">The channel presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateEcommerceChannelCommandHandler(
    EcommerceChannelCatalogue catalogue,
    EcommerceChannelWriter writer,
    EcommerceChannelSecrets secrets,
    EcommerceChannelPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateEcommerceChannelCommand, EcommerceChannelDto>
{
    /// <inheritdoc/>
    public Task<EcommerceChannelDto> Handle(UpdateEcommerceChannelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EcommerceChannelDto> HandleCoreAsync(UpdateEcommerceChannelCommand command, CancellationToken cancellationToken)
    {
        var channel = await catalogue.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (command.Name.HasValue)
        {
            await catalogue.RequireFreeNameAsync(command.Name.Value!, channel.Id, cancellationToken).ConfigureAwait(false);
        }

        var credentials = EcommerceChannelWriter.MergeCredentials(secrets.RevealCredentials(channel), command.Credentials.Value);
        EcommerceChannelWriter.RequireWorkingConfiguration(
            command.Driver.Value ?? channel.Driver,
            credentials,
            command.ApiUrl.HasValue ? command.ApiUrl.Value : channel.ApiUrl);
        writer.Apply(channel, command, credentials);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(channel);
    }
}
