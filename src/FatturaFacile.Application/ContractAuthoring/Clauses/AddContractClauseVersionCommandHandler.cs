// <copyright file="AddContractClauseVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Handles <see cref="AddContractClauseVersionCommand"/>: the new version follows the highest number the clause has.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="clauses">The clauses.</param>
/// <param name="versions">The clause versions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddContractClauseVersionCommandHandler(
    ContractAuthoringCatalogue catalogue,
    IRepository<ContractClause> clauses,
    IRepository<ContractClauseVersion> versions,
    IUnitOfWork unitOfWork) : IRequestHandler<AddContractClauseVersionCommand, ContractClauseDto>
{
    /// <inheritdoc/>
    public Task<ContractClauseDto> Handle(AddContractClauseVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractClauseDto> HandleCoreAsync(AddContractClauseVersionCommand command, CancellationToken cancellationToken)
    {
        var clause = await catalogue.RequireClauseAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(clause.Status, ContractClauseStatuses.Retired, StringComparison.Ordinal))
        {
            throw ContractAuthoringErrors.RetiredNoVersions();
        }

        var existing = await versions.ListAsync(v => v.ClauseId == clause.Id, cancellationToken).ConfigureAwait(false);
        var next = Math.Max(clause.CurrentVersionNo, existing.Count == 0 ? 0 : existing.Max(v => v.VersionNo)) + 1;
        await versions.AddAsync(new ContractClauseVersion(clause.Id, next, command.Body!, command.ChangeNote), cancellationToken).ConfigureAwait(false);
        clause.AdvanceTo(next);
        clauses.Update(clause);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await catalogue.PresentDetailAsync(clause, cancellationToken).ConfigureAwait(false);
    }
}
