// <copyright file="SetBudgetCapCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AiOrchestrator.Policies;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiOrchestrator.Budget;

/// <summary>
/// Handles <see cref="SetBudgetCapCommand"/> (Laravel "SetTenantAiBudgetCapHandler"): the cap, its currency and the degrade switch
/// are written on the policy of every capability, creating the missing policies first.
/// </summary>
/// <param name="bootstrapper">The policy bootstrapper.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SetBudgetCapCommandHandler(
    RoutingPolicyBootstrapper bootstrapper,
    RoutingPolicyPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SetBudgetCapCommand, IReadOnlyList<RoutingPolicyDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RoutingPolicyDto>> Handle(SetBudgetCapCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RoutingPolicyDto>> HandleCoreAsync(SetBudgetCapCommand command, CancellationToken cancellationToken)
    {
        var cap = command.MonthlyTokenBudgetCapAmount.Value is { } amount ? Math.Round(amount, 2, MidpointRounding.AwayFromZero) : (decimal?)null;
        if (cap is { } value && (value < SetBudgetCapCommandValidator.Minimum || value > SetBudgetCapCommandValidator.Maximum))
        {
            throw AiOrchestratorErrors.BudgetCap();
        }

        var all = await bootstrapper.EnsureAllAsync(cancellationToken).ConfigureAwait(false);
        var degrade = command.DegradeToLocalOnBudgetExceeded.Or(fallback: true) != false;
        foreach (var policy in all)
        {
            policy.MonthlyTokenBudgetCapAmount = cap;
            policy.BudgetCurrency = command.BudgetCurrency.Value!;
            policy.DegradeToLocalOnBudgetExceeded = degrade;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(all);
    }
}
