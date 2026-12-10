// <copyright file="UpdateBudgetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Handles <see cref="UpdateBudgetCommand"/>.
/// </summary>
/// <param name="catalogue">The budgets.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="calculator">The consumption calculator.</param>
public sealed class UpdateBudgetCommandHandler(BudgetCatalogue catalogue, IUnitOfWork unitOfWork, IDateTimeProvider clock, BudgetUsageCalculator calculator)
    : IRequestHandler<UpdateBudgetCommand, BudgetDto>
{
    /// <inheritdoc/>
    public Task<BudgetDto> Handle(UpdateBudgetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetDto> HandleCoreAsync(UpdateBudgetCommand command, CancellationToken cancellationToken)
    {
        var budget = await catalogue.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await catalogue.RequireMemberAsync(command.UserId.Value, cancellationToken).ConfigureAwait(false);
        command.ApplyTo(budget);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var presented = await calculator.PresentAsync([budget], AiGovernanceDefaults.ResolvePeriod(period: null, clock.UtcNow), cancellationToken).ConfigureAwait(false);
        return presented[0];
    }
}
