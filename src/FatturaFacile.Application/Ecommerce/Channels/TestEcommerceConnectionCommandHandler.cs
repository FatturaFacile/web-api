// <copyright file="TestEcommerceConnectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;
using MediatR;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Handles <see cref="TestEcommerceConnectionCommand"/>. A shop that cannot be reached is an answer, not an error.
/// </summary>
/// <param name="catalogue">The channels.</param>
/// <param name="secrets">The secrets of the channels.</param>
/// <param name="drivers">The drivers.</param>
public sealed class TestEcommerceConnectionCommandHandler(EcommerceChannelCatalogue catalogue, EcommerceChannelSecrets secrets, IEcommerceDriverFactory drivers)
    : IRequestHandler<TestEcommerceConnectionCommand, ConnectionTestDto>
{
    /// <inheritdoc/>
    public Task<ConnectionTestDto> Handle(TestEcommerceConnectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ConnectionTestDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var channel = await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        try
        {
            var connected = await drivers.Create(secrets.ContextOf(channel)).TestConnectionAsync(cancellationToken).ConfigureAwait(false);
            return new ConnectionTestDto(connected, channel.Driver);
        }
        catch (EcommerceException)
        {
            return new ConnectionTestDto(Connected: false, channel.Driver);
        }
    }
}
