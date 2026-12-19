// <copyright file="DeclinePublicSigningCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="DeclinePublicSigningCommand"/>.</summary>
/// <param name="gate">The door of the portal.</param>
/// <param name="engine">The signing engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeclinePublicSigningCommandHandler(SigningGate gate, SigningEngine engine, IUnitOfWork unitOfWork)
    : IRequestHandler<DeclinePublicSigningCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeclinePublicSigningCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeclinePublicSigningCommand request, CancellationToken cancellationToken)
    {
        var link = await gate.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        await engine.DeclineAsync(link, request.Reason, request.Ip, request.UserAgent, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
