// <copyright file="GetCashPoolQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Handles <see cref="GetCashPoolQuery"/>.</summary>
/// <param name="reader">The pool reader.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCashPoolQueryHandler(CashPoolReader reader, IMapper mapper) : IRequestHandler<GetCashPoolQuery, CashPoolDetailDto>
{
    /// <inheritdoc/>
    public Task<CashPoolDetailDto> Handle(GetCashPoolQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CashPoolDetailDto> HandleCoreAsync(GetCashPoolQuery request, CancellationToken cancellationToken)
    {
        var pool = await reader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var participants = await reader.ParticipantsAsync(pool.Id, activeOnly: false, cancellationToken).ConfigureAwait(false);
        return new CashPoolDetailDto { Pool = mapper.Map<CashPoolDto>(pool), Participants = [.. participants.Select(mapper.Map<ParticipantDto>)] };
    }
}
