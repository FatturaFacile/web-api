// <copyright file="DeleteEbillBillerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="DeleteEbillBillerCommand"/>; the transmissions already sent keep their history.</summary>
/// <param name="store">The biller profiles.</param>
/// <param name="billers">The biller profiles, to remove one.</param>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteEbillBillerCommandHandler(
    EbillBillerStore store,
    IRepository<EbillBillerProfile> billers,
    IRepository<EbillRecipientSubscription> subscriptions,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteEbillBillerCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteEbillBillerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteEbillBillerCommand request, CancellationToken cancellationToken)
    {
        var profile = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var profileId = profile.Id;
        foreach (var row in await subscriptions.ListAsync(s => s.BillerProfileId == profileId, cancellationToken).ConfigureAwait(false))
        {
            var tracked = await subscriptions.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false);
            if (tracked is not null)
            {
                subscriptions.Remove(tracked);
            }
        }

        billers.Remove(profile);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
