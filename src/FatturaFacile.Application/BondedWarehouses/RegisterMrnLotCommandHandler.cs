// <copyright file="RegisterMrnLotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="RegisterMrnLotCommand"/>.
/// </summary>
/// <param name="registrar">The lot registrar.</param>
/// <param name="views">The lot views.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="publisher">The publisher.</param>
public sealed class RegisterMrnLotCommandHandler(BondedMrnLotRegistrar registrar, BondedViews views, IUnitOfWork unitOfWork, IPublisher publisher)
    : IRequestHandler<RegisterMrnLotCommand, MrnLotDto>
{
    /// <inheritdoc/>
    public Task<MrnLotDto> Handle(RegisterMrnLotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MrnLotDto> HandleCoreAsync(RegisterMrnLotCommand request, CancellationToken cancellationToken)
    {
        var lot = await registrar.RegisterAsync(request.Lot, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await publisher.Publish(new BondedMrnLotRegisteredNotification(lot.Id, lot.AuthorizationId, lot.MrnNumber, lot.CguEngagedAmount), cancellationToken).ConfigureAwait(false);
        return (await views.LotsAsync([lot], cancellationToken).ConfigureAwait(false))[0];
    }
}
