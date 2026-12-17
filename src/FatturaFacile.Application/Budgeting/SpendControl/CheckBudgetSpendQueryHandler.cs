// <copyright file="CheckBudgetSpendQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Budgeting;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="CheckBudgetSpendQuery"/>.</summary>
/// <param name="guard">The guard.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CheckBudgetSpendQueryHandler(BudgetSpendGuard guard, IDateTimeProvider clock, IMapper mapper)
    : IRequestHandler<CheckBudgetSpendQuery, BudgetSpendDecisionDto>
{
    /// <inheritdoc/>
    public Task<BudgetSpendDecisionDto> Handle(CheckBudgetSpendQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetSpendDecisionDto> HandleCoreAsync(CheckBudgetSpendQuery request, CancellationToken cancellationToken)
    {
        var decision = await guard.EvaluateAsync(
            new SpendRequest
            {
                SourceType = request.SourceType.Value!,
                Stage = request.Stage.Value ?? BudgetSpendStages.Submit,
                Amount = request.Amount.Value!.Value,
                AccountId = request.AccountId.Value,
                CostCenterId = request.CostCenterId.Value,
                ProjectId = request.ProjectId.Value,
                Date = request.Date.Value ?? DateOnly.FromDateTime(clock.UtcNow),
            },
            record: false,
            cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetSpendDecisionDto>(decision);
    }
}
