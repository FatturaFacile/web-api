// <copyright file="DeclinePublicContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Signatures;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.PublicSigning;

/// <summary>
/// Handles <see cref="DeclinePublicContractCommand"/> (Laravel "PublicSigningService::decline").
/// </summary>
/// <param name="gate">The door of the signing page.</param>
/// <param name="declining">The decline action.</param>
/// <param name="viewer">The viewer of the signing page.</param>
public sealed class DeclinePublicContractCommandHandler(
    ContractSigningGate gate,
    IRequestHandler<DeclineContractSignatureRequestCommand, ContractSignatureRequestDto> declining,
    ContractSigningViewer viewer) : IRequestHandler<DeclinePublicContractCommand, PublicContractSigningDto>
{
    /// <inheritdoc/>
    public Task<PublicContractSigningDto> Handle(DeclinePublicContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PublicContractSigningDto> HandleCoreAsync(DeclinePublicContractCommand command, CancellationToken cancellationToken)
    {
        var link = await gate.ResolveAsync(command.Token, cancellationToken).ConfigureAwait(false);
        _ = await declining.Handle(new DeclineContractSignatureRequestCommand(link.Request.Id, link.Token, command.Reason), cancellationToken).ConfigureAwait(false);
        return await viewer.ViewAsync(link.Token, cancellationToken).ConfigureAwait(false);
    }
}
