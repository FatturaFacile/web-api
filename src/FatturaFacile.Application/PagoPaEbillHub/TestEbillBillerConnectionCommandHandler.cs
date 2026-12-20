// <copyright file="TestEbillBillerConnectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="TestEbillBillerConnectionCommand"/>; nothing is stored.</summary>
/// <param name="store">The biller profiles.</param>
/// <param name="gateways">The eBill gateways.</param>
/// <param name="secrets">The secret protector.</param>
public sealed class TestEbillBillerConnectionCommandHandler(EbillBillerStore store, IEbillGatewayResolver gateways, ISecretProtector secrets)
    : IRequestHandler<TestEbillBillerConnectionCommand, EbillBillerConnectionDto>
{
    private const int MessageMaxLength = 250;

    /// <inheritdoc/>
    public Task<EbillBillerConnectionDto> Handle(TestEbillBillerConnectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillBillerConnectionDto> HandleCoreAsync(TestEbillBillerConnectionCommand request, CancellationToken cancellationToken)
    {
        var profile = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var result = await gateways.For(profile.Provider)
            .TestConnectionAsync(EbillBillerConnection.Target(profile, secrets), cancellationToken)
            .ConfigureAwait(false);
        var message = result.Message.Length > MessageMaxLength ? result.Message[..MessageMaxLength] : result.Message;
        return new EbillBillerConnectionDto(result.IsConnected(), result.Reachable, result.Authenticated, result.LatencyMs, message, result.Environment);
    }
}
