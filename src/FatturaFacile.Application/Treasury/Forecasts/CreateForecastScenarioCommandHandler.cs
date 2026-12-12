// <copyright file="CreateForecastScenarioCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Handles <see cref="CreateForecastScenarioCommand"/>.
/// </summary>
/// <param name="scenarios">The scenarios.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateForecastScenarioCommandHandler(IRepository<ForecastScenario> scenarios, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateForecastScenarioCommand, ForecastScenarioDto>
{
    /// <inheritdoc/>
    public Task<ForecastScenarioDto> Handle(CreateForecastScenarioCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ForecastScenarioDto> HandleCoreAsync(CreateForecastScenarioCommand command, CancellationToken cancellationToken)
    {
        var scenario = new ForecastScenario(command.Code.Value!, command.Name.Value!);
        scenario.Describe(command.Description.Value);
        scenario.SetAssumptions(command.CollectionDelayDays.Value ?? 0, command.DisbursementAccelerationDays.Value ?? 0, command.SalesGrowthFactor.Value ?? 1m);
        await scenarios.AddAsync(scenario, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ForecastPresenter.Present(scenario);
    }
}
