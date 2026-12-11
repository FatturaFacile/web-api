// <copyright file="VerifyPublicQuoteAccessCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Handles <see cref="VerifyPublicQuoteAccessCommand"/> (Laravel "VerifyPublicQuoteAccessHandler"): a wrong PIN answers 422 on the
/// "pin" field and the proposal locks after too many of them.
/// </summary>
/// <param name="gate">The door of the portal.</param>
public sealed class VerifyPublicQuoteAccessCommandHandler(PublicQuoteGate gate) : IRequestHandler<VerifyPublicQuoteAccessCommand, PublicProposalSessionDto>
{
    /// <inheritdoc/>
    public Task<PublicProposalSessionDto> Handle(VerifyPublicQuoteAccessCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PublicProposalSessionDto> HandleCoreAsync(VerifyPublicQuoteAccessCommand request, CancellationToken cancellationToken)
    {
        var session = await gate.VerifyPinAsync(request.Token, request.Pin!, cancellationToken).ConfigureAwait(false);
        return new PublicProposalSessionDto(session);
    }
}
