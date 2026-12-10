// <copyright file="TransitionContractClauseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Handles <see cref="TransitionContractClauseCommand"/>.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="clauses">The clauses.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransitionContractClauseCommandHandler(ContractAuthoringCatalogue catalogue, IRepository<ContractClause> clauses, IUnitOfWork unitOfWork)
    : IRequestHandler<TransitionContractClauseCommand, ContractClauseDto>
{
    /// <inheritdoc/>
    public Task<ContractClauseDto> Handle(TransitionContractClauseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractClauseDto> HandleCoreAsync(TransitionContractClauseCommand command, CancellationToken cancellationToken)
    {
        var clause = await catalogue.RequireClauseAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var status = command.Status!;
        if (string.Equals(status, ContractClauseStatuses.Approved, StringComparison.Ordinal) && clause.CurrentVersionNo < 1)
        {
            throw ContractAuthoringErrors.NoVersionToApprove();
        }

        if (string.Equals(clause.Status, ContractClauseStatuses.Retired, StringComparison.Ordinal) && !string.Equals(status, ContractClauseStatuses.Retired, StringComparison.Ordinal))
        {
            throw ContractAuthoringErrors.RetiredNoReuse();
        }

        clause.MoveTo(status);
        clauses.Update(clause);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await catalogue.PresentDetailAsync(clause, cancellationToken).ConfigureAwait(false);
    }
}
