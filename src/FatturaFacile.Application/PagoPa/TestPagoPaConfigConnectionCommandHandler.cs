// <copyright file="TestPagoPaConfigConnectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.PagoPa.Gateways;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="TestPagoPaConfigConnectionCommand"/>; nothing is stored.</summary>
/// <param name="store">The configurations.</param>
/// <param name="gateways">The PagoPA gateways.</param>
/// <param name="secrets">The secret protector.</param>
public sealed class TestPagoPaConfigConnectionCommandHandler(PagoPaConfigStore store, IPagoPaGatewayResolver gateways, ISecretProtector secrets)
    : IRequestHandler<TestPagoPaConfigConnectionCommand, PagoPaConnectionDto>
{
    private const int MessageMaxLength = 250;

    /// <inheritdoc/>
    public Task<PagoPaConnectionDto> Handle(TestPagoPaConfigConnectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaConnectionDto> HandleCoreAsync(TestPagoPaConfigConnectionCommand request, CancellationToken cancellationToken)
    {
        var config = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var result = await gateways.For(config.Provider)
            .TestConnectionAsync(PagoPaConfigConnection.Target(config, secrets), cancellationToken)
            .ConfigureAwait(false);
        var message = result.Message.Length > MessageMaxLength ? result.Message[..MessageMaxLength] : result.Message;
        return new PagoPaConnectionDto(result.IsConnected(), result.Reachable, result.Authenticated, result.LatencyMs, message, result.Environment);
    }
}
