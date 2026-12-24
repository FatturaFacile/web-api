// <copyright file="NotifyPagoPaAppIoCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="NotifyPagoPaAppIoCommand"/>.</summary>
/// <param name="positions">The debt positions.</param>
/// <param name="configs">The configurations.</param>
/// <param name="publisher">The publisher, which tells the debtor and saves.</param>
/// <param name="reader">The reader.</param>
public sealed class NotifyPagoPaAppIoCommandHandler(
    IRepository<PagoPaDebtPosition> positions,
    PagoPaConfigStore configs,
    PagoPaPublisher publisher,
    PagoPaDebtPositionReader reader)
    : IRequestHandler<NotifyPagoPaAppIoCommand, PagoPaDebtPositionDto>
{
    /// <inheritdoc/>
    public Task<PagoPaDebtPositionDto> Handle(NotifyPagoPaAppIoCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaDebtPositionDto> HandleCoreAsync(NotifyPagoPaAppIoCommand request, CancellationToken cancellationToken)
    {
        var position = await positions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (position is not { IsDeleted: false })
        {
            throw PagoPaErrors.DebtPositionNotFound();
        }

        var config = await configs.RequireAsync(position.ConfigId, cancellationToken).ConfigureAwait(false);
        await publisher.NotifyAsync(config, position).ConfigureAwait(false);
        return await reader.PresentAsync(position, withDetails: true, cancellationToken).ConfigureAwait(false);
    }
}
