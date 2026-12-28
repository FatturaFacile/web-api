// <copyright file="GetRetailTerminalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="GetRetailTerminalQuery"/>.</summary>
/// <param name="terminals">The tills.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetRetailTerminalQueryHandler(IRepository<PosTerminal> terminals, IMapper mapper) : IRequestHandler<GetRetailTerminalQuery, RetailTerminalDto>
{
    /// <inheritdoc/>
    public Task<RetailTerminalDto> Handle(GetRetailTerminalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailTerminalDto> HandleCoreAsync(GetRetailTerminalQuery request, CancellationToken cancellationToken) =>
        mapper.Map<RetailTerminalDto>(
            await terminals.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(PosTerminal), request.Id));
}
