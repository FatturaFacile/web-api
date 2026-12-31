// <copyright file="DecideNetworkConsentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>Handles <see cref="DecideNetworkConsentCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="links">The affiliations.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideNetworkConsentCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationNetworkLink> links,
    ICurrentUserService currentUser,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DecideNetworkConsentCommand, NetworkLinkDto>
{
    /// <inheritdoc/>
    public Task<NetworkLinkDto> Handle(DecideNetworkConsentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NetworkLinkDto> HandleCoreAsync(DecideNetworkConsentCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireNetworkAsync(cancellationToken).ConfigureAwait(false);
        var link = await links.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Affiliation not found.");
        var now = timeProvider.GetUtcNow().UtcDateTime;
        if (request.Grant)
        {
            link.Status = AssociationNetworkLink.ActiveStatus;
            link.ConsentGrantedAt = now;
            link.ConsentGrantedBy = currentUser.UserId;
            link.ConsentWithdrawnAt = null;
            link.ConsentWithdrawnBy = null;
        }
        else
        {
            link.Status = AssociationNetworkLink.WithdrawnStatus;
            link.ConsentWithdrawnAt = now;
            link.ConsentWithdrawnBy = currentUser.UserId;
        }

        links.Update(link);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return NetworkLinkDto.From(link);
    }
}
