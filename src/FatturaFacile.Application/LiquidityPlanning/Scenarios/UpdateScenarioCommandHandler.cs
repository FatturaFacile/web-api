// <copyright file="UpdateScenarioCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>Handles <see cref="UpdateScenarioCommand"/>.</summary>
/// <param name="scenarios">The scenarios.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateScenarioCommandHandler(IRepository<WhatIfScenario> scenarios, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateScenarioCommand, WhatIfScenarioDto>
{
    /// <inheritdoc/>
    public Task<WhatIfScenarioDto> Handle(UpdateScenarioCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WhatIfScenarioDto> HandleCoreAsync(UpdateScenarioCommand request, CancellationToken cancellationToken)
    {
        var scenario = await scenarios.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LiquidityPlanningErrors.ScenarioNotFound();
        ScenarioRules.Apply(scenario, request);
        scenarios.Update(scenario);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WhatIfScenarioDto>(scenario);
    }
}
