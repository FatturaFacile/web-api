// <copyright file="GetPublicSigningQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="GetPublicSigningQuery"/>.</summary>
/// <param name="gate">The door of the portal.</param>
/// <param name="engine">The signing engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetPublicSigningQueryHandler(SigningGate gate, SigningEngine engine, IUnitOfWork unitOfWork)
    : IRequestHandler<GetPublicSigningQuery, PublicSigningDto>
{
    /// <inheritdoc/>
    public Task<PublicSigningDto> Handle(GetPublicSigningQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PublicSigningDto> HandleCoreAsync(GetPublicSigningQuery request, CancellationToken cancellationToken)
    {
        var link = await gate.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        await engine.MarkViewedAsync(link, request.Ip, request.UserAgent, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PublicSigningPresenter.Build(link);
    }
}
