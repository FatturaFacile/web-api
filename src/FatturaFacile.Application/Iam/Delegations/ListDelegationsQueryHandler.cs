// <copyright file="ListDelegationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Delegations;

/// <summary>
/// Handles <see cref="ListDelegationsQuery"/>.
/// </summary>
/// <param name="delegations">The delegation repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class ListDelegationsQueryHandler(IRepository<AccessDelegation> delegations, DelegationAssembler assembler)
    : IRequestHandler<ListDelegationsQuery, IReadOnlyList<DelegationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DelegationDto>> Handle(ListDelegationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DelegationDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await delegations.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync([.. rows.OrderByDescending(d => d.StartsAt)], cancellationToken).ConfigureAwait(false);
    }
}
