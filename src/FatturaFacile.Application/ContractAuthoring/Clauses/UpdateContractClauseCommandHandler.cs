// <copyright file="UpdateContractClauseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Handles <see cref="UpdateContractClauseCommand"/>.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="clauses">The clauses.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateContractClauseCommandHandler(ContractAuthoringCatalogue catalogue, IRepository<ContractClause> clauses, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateContractClauseCommand, ContractClauseDto>
{
    /// <inheritdoc/>
    public Task<ContractClauseDto> Handle(UpdateContractClauseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractClauseDto> HandleCoreAsync(UpdateContractClauseCommand command, CancellationToken cancellationToken)
    {
        var clause = await catalogue.RequireClauseAsync(command.Id, cancellationToken).ConfigureAwait(false);
        clause.Describe(command.Code.Value, command.Title.Value, command.Category.HasValue, command.Category.Value);
        clauses.Update(clause);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await catalogue.PresentDetailAsync(clause, cancellationToken).ConfigureAwait(false);
    }
}
