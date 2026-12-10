// <copyright file="AddContractClauseFallbackCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Handles <see cref="AddContractClauseFallbackCommand"/>: a rank another fallback holds is refused. The rank check has no
/// transaction lock (see the README known gaps).
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="fallbacks">The clause fallbacks.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddContractClauseFallbackCommandHandler(
    ContractAuthoringCatalogue catalogue,
    IRepository<ContractClauseFallback> fallbacks,
    IUnitOfWork unitOfWork) : IRequestHandler<AddContractClauseFallbackCommand, ContractClauseDto>
{
    /// <inheritdoc/>
    public Task<ContractClauseDto> Handle(AddContractClauseFallbackCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractClauseDto> HandleCoreAsync(AddContractClauseFallbackCommand command, CancellationToken cancellationToken)
    {
        var clause = await catalogue.RequireClauseAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var existing = await fallbacks.ListAsync(f => f.ClauseId == clause.Id, cancellationToken).ConfigureAwait(false);
        var rank = command.Rank ?? (existing.Count == 0 ? 1 : existing.Max(f => f.Rank) + 1);
        if (existing.Any(f => f.Rank == rank))
        {
            throw ContractAuthoringErrors.RankUsed();
        }

        await fallbacks.AddAsync(new ContractClauseFallback(clause.Id, rank, command.Title!, command.Body!, command.RequiresApproval ?? false), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await catalogue.PresentDetailAsync(clause, cancellationToken).ConfigureAwait(false);
    }
}
