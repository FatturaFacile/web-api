// <copyright file="F24DelegationStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Reads and presents the F24 delegations.</summary>
/// <param name="delegations">The delegation repository.</param>
/// <param name="lines">The line repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class F24DelegationStore(IRepository<F24Delegation> delegations, IRepository<F24DelegationLine> lines, IMapper mapper)
{
    /// <summary>Gets a delegation.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored delegation.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The delegation does not exist.</exception>
    public async Task<F24Delegation> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await delegations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw F24Errors.NotFound();

    /// <summary>Gets the lines of a delegation, in order.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<F24DelegationLine>> LinesAsync(Guid id, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.F24DelegationId == id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(l => l.Position)];
    }

    /// <summary>Presents a delegation with its lines.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="rows">The lines.</param>
    /// <returns>The DTO.</returns>
    public F24DelegationDto Present(F24Delegation delegation, IReadOnlyList<F24DelegationLine> rows) =>
        mapper.Map<F24DelegationDto>(delegation) with { Lines = mapper.Map<IReadOnlyList<F24DelegationLineDto>>(rows) };
}
