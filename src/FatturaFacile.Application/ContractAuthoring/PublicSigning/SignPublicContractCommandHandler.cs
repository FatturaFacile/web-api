// <copyright file="SignPublicContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Signatures;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.PublicSigning;

/// <summary>
/// Handles <see cref="SignPublicContractCommand"/> (Laravel "PublicSigningService::sign"): the link names the company and the signer,
/// then the signature rules of the authenticated action apply.
/// </summary>
/// <param name="gate">The door of the signing page.</param>
/// <param name="signing">The signature action.</param>
/// <param name="viewer">The viewer of the signing page.</param>
public sealed class SignPublicContractCommandHandler(
    ContractSigningGate gate,
    IRequestHandler<SignContractSignatureRequestCommand, ContractSignatureRequestDto> signing,
    ContractSigningViewer viewer) : IRequestHandler<SignPublicContractCommand, PublicContractSigningDto>
{
    /// <inheritdoc/>
    public Task<PublicContractSigningDto> Handle(SignPublicContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PublicContractSigningDto> HandleCoreAsync(SignPublicContractCommand command, CancellationToken cancellationToken)
    {
        var link = await gate.ResolveAsync(command.Token, cancellationToken).ConfigureAwait(false);
        _ = await signing.Handle(new SignContractSignatureRequestCommand(link.Request.Id, link.Token, command.ClientIp), cancellationToken).ConfigureAwait(false);
        return await viewer.ViewAsync(link.Token, cancellationToken).ConfigureAwait(false);
    }
}
