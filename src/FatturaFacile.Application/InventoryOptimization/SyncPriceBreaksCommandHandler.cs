// <copyright file="SyncPriceBreaksCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The sync price breaks command handler.</summary>
/// <param name="priceBreaks">The price breaks.</param>
/// <param name="views">The views.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncPriceBreaksCommandHandler(
    IRepository<ConsortiumPriceBreak> priceBreaks,
    ConsortiumViews views,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<SyncPriceBreaksCommand, ConsortiumDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ConsortiumDto> Handle(SyncPriceBreaksCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsortiumDto> HandleCoreAsync(SyncPriceBreaksCommand request, CancellationToken cancellationToken)
    {
        var consortium = await views.RequireAsync(request.ConsortiumId, cancellationToken).ConfigureAwait(false);
        foreach (var old in await priceBreaks.ListAsync(b => b.ConsortiumId == consortium.Id, cancellationToken).ConfigureAwait(false))
        {
            priceBreaks.Remove(old);
        }

        foreach (var input in request.Breaks!)
        {
            await priceBreaks.AddAsync(
                new ConsortiumPriceBreak
                {
                    CreatedAt = clock.UtcNow,
                    ConsortiumId = consortium.Id,
                    ItemSku = string.IsNullOrWhiteSpace(input.ItemSku) ? null : input.ItemSku,
                    MinQuantity = input.MinQuantity!.Value,
                    UnitPrice = input.UnitPrice!.Value,
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ConsortiumAsync(consortium, withPriceBreaks: true, cancellationToken).ConfigureAwait(false);
    }
}
