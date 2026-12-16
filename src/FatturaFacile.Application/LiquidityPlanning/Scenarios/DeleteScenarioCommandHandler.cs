// <copyright file="DeleteScenarioCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>Handles <see cref="DeleteScenarioCommand"/>.</summary>
/// <param name="scenarios">The scenarios.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteScenarioCommandHandler(IRepository<WhatIfScenario> scenarios, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteScenarioCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteScenarioCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteScenarioCommand request, CancellationToken cancellationToken)
    {
        var scenario = await scenarios.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LiquidityPlanningErrors.ScenarioNotFound();
        scenarios.Remove(scenario);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
