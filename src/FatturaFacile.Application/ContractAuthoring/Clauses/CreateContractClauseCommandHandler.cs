// <copyright file="CreateContractClauseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Handles <see cref="CreateContractClauseCommand"/>.
/// </summary>
/// <param name="clauses">The clauses.</param>
/// <param name="versions">The clause versions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateContractClauseCommandHandler(
    IRepository<ContractClause> clauses,
    IRepository<ContractClauseVersion> versions,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateContractClauseCommand, ContractClauseDto>
{
    /// <inheritdoc/>
    public Task<ContractClauseDto> Handle(CreateContractClauseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractClauseDto> HandleCoreAsync(CreateContractClauseCommand command, CancellationToken cancellationToken)
    {
        var clause = new ContractClause(command.Code!, command.Title!, command.Category);
        var version = new ContractClauseVersion(clause.Id, 1, command.Body!, command.ChangeNote);
        clause.AdvanceTo(version.VersionNo);
        await clauses.AddAsync(clause, cancellationToken).ConfigureAwait(false);
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentClauseDetail(clause, [version], []);
    }
}
