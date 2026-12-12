// <copyright file="ListF24DelegationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="ListF24DelegationsQuery"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListF24DelegationsQueryHandler(IRepository<F24Delegation> delegations, IMapper mapper) : IRequestHandler<ListF24DelegationsQuery, IReadOnlyList<F24DelegationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<F24DelegationDto>> Handle(ListF24DelegationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<F24DelegationDto>> HandleCoreAsync(ListF24DelegationsQuery request, CancellationToken cancellationToken)
    {
        var status = request.Status;
        var rows = await delegations.ListAsync(d => string.IsNullOrEmpty(status) || d.Status == status, cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<F24DelegationDto>>(rows.OrderByDescending(d => d.PaymentDate).ThenByDescending(d => d.Id).ToList());
    }
}
