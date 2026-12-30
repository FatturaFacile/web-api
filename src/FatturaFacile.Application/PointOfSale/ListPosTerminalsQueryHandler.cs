// <copyright file="ListPosTerminalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="ListPosTerminalsQuery"/>.</summary>
/// <param name="terminals">The tills.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListPosTerminalsQueryHandler(IRepository<PosTerminal> terminals, PosPresenter presenter) : IRequestHandler<ListPosTerminalsQuery, IReadOnlyList<PosTerminalDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PosTerminalDto>> Handle(ListPosTerminalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PosTerminalDto>> HandleCoreAsync(ListPosTerminalsQuery request, CancellationToken cancellationToken)
    {
        var rows = await terminals.ListAsync(t => !request.ActiveOnly || t.IsActive, cancellationToken).ConfigureAwait(false);
        return await presenter.TerminalsAsync([.. rows.OrderBy(t => t.TerminalCode, StringComparer.Ordinal)], cancellationToken).ConfigureAwait(false);
    }
}
