// <copyright file="GetHoldingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Handles <see cref="GetHoldingQuery"/>.</summary>
/// <param name="holdings">The positions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetHoldingQueryHandler(IRepository<FxSecuritiesHolding> holdings, IMapper mapper) : IRequestHandler<GetHoldingQuery, HoldingDto>
{
    /// <inheritdoc/>
    public Task<HoldingDto> Handle(GetHoldingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<HoldingDto> HandleCoreAsync(GetHoldingQuery request, CancellationToken cancellationToken)
    {
        var holding = await holdings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.HoldingNotFound();
        return mapper.Map<HoldingDto>(holding);
    }
}
