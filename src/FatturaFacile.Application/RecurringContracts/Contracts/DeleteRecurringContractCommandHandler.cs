// <copyright file="DeleteRecurringContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Handles <see cref="DeleteRecurringContractCommand"/>: the contract is soft deleted and keeps its lines for the history.
/// </summary>
/// <param name="catalogue">The contracts.</param>
/// <param name="contracts">The contract repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRecurringContractCommandHandler(
    RecurringContractCatalogue catalogue,
    IRepository<RecurringContract> contracts,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteRecurringContractCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRecurringContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        contracts.Remove(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
