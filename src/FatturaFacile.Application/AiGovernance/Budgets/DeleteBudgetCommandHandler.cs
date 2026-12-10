// <copyright file="DeleteBudgetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Handles <see cref="DeleteBudgetCommand"/>.
/// </summary>
/// <param name="catalogue">The budgets.</param>
/// <param name="budgets">The budget store.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteBudgetCommandHandler(BudgetCatalogue catalogue, IRepository<AiTokenBudget> budgets, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBudgetCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteBudgetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var budget = await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        budgets.Remove(budget);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
