// <copyright file="ChallengePublicSigningCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="ChallengePublicSigningCommand"/>.</summary>
/// <param name="gate">The door of the portal.</param>
/// <param name="engine">The signing engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChallengePublicSigningCommandHandler(SigningGate gate, SigningEngine engine, IUnitOfWork unitOfWork)
    : IRequestHandler<ChallengePublicSigningCommand, SignatureChallengeDto>
{
    /// <inheritdoc/>
    public Task<SignatureChallengeDto> Handle(ChallengePublicSigningCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureChallengeDto> HandleCoreAsync(ChallengePublicSigningCommand request, CancellationToken cancellationToken)
    {
        var link = await gate.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var result = await engine.ChallengeAsync(link, request.Ip, request.UserAgent, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
