// <copyright file="GetPagoPaDebtPositionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="GetPagoPaDebtPositionQuery"/>.</summary>
/// <param name="positions">The debt positions.</param>
/// <param name="reader">The reader.</param>
public sealed class GetPagoPaDebtPositionQueryHandler(IRepository<PagoPaDebtPosition> positions, PagoPaDebtPositionReader reader)
    : IRequestHandler<GetPagoPaDebtPositionQuery, PagoPaDebtPositionDto>
{
    /// <inheritdoc/>
    public Task<PagoPaDebtPositionDto> Handle(GetPagoPaDebtPositionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaDebtPositionDto> HandleCoreAsync(GetPagoPaDebtPositionQuery request, CancellationToken cancellationToken)
    {
        var position = await positions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return position is { IsDeleted: false }
            ? await reader.PresentAsync(position, withDetails: true, cancellationToken).ConfigureAwait(false)
            : throw PagoPaErrors.DebtPositionNotFound();
    }
}
