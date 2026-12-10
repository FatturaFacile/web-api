// <copyright file="DeleteContractClauseFallbackCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Handles <see cref="DeleteContractClauseFallbackCommand"/>.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="fallbacks">The clause fallbacks.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteContractClauseFallbackCommandHandler(ContractAuthoringCatalogue catalogue, IRepository<ContractClauseFallback> fallbacks, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteContractClauseFallbackCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteContractClauseFallbackCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteContractClauseFallbackCommand command, CancellationToken cancellationToken)
    {
        var clause = await catalogue.RequireClauseAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var fallback = await fallbacks.GetByIdAsync(command.FallbackId, cancellationToken).ConfigureAwait(false);
        if (fallback is null || fallback.ClauseId != clause.Id)
        {
            throw ContractAuthoringErrors.FallbackNotFound();
        }

        fallbacks.Remove(fallback);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
