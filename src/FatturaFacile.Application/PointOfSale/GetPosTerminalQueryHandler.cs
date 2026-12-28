// <copyright file="GetPosTerminalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="GetPosTerminalQuery"/>.</summary>
/// <param name="terminals">The tills.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetPosTerminalQueryHandler(IRepository<PosTerminal> terminals, PosPresenter presenter) : IRequestHandler<GetPosTerminalQuery, PosTerminalDto>
{
    /// <inheritdoc/>
    public Task<PosTerminalDto> Handle(GetPosTerminalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosTerminalDto> HandleCoreAsync(GetPosTerminalQuery request, CancellationToken cancellationToken)
    {
        var terminal = await terminals.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosTerminal), request.Id);
        return await presenter.TerminalAsync(terminal, cancellationToken).ConfigureAwait(false);
    }
}
