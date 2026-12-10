// <copyright file="CreateBudgetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Handles <see cref="CreateBudgetCommand"/>.
/// </summary>
/// <param name="catalogue">The budgets.</param>
/// <param name="budgets">The budget store.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="calculator">The consumption calculator.</param>
public sealed class CreateBudgetCommandHandler(BudgetCatalogue catalogue, IRepository<AiTokenBudget> budgets, IUnitOfWork unitOfWork, IDateTimeProvider clock, BudgetUsageCalculator calculator)
    : IRequestHandler<CreateBudgetCommand, BudgetDto>
{
    /// <inheritdoc/>
    public Task<BudgetDto> Handle(CreateBudgetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetDto> HandleCoreAsync(CreateBudgetCommand command, CancellationToken cancellationToken)
    {
        await catalogue.RequireMemberAsync(command.UserId.Value, cancellationToken).ConfigureAwait(false);
        var budget = new AiTokenBudget();
        command.ApplyTo(budget);
        await budgets.AddAsync(budget, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var presented = await calculator.PresentAsync([budget], AiGovernanceDefaults.ResolvePeriod(period: null, clock.UtcNow), cancellationToken).ConfigureAwait(false);
        return presented[0];
    }
}
