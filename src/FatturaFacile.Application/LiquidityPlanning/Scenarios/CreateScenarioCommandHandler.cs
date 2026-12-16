// <copyright file="CreateScenarioCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>Handles <see cref="CreateScenarioCommand"/>.</summary>
/// <param name="scenarios">The scenarios.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateScenarioCommandHandler(IRepository<WhatIfScenario> scenarios, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateScenarioCommand, WhatIfScenarioDto>
{
    /// <inheritdoc/>
    public Task<WhatIfScenarioDto> Handle(CreateScenarioCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WhatIfScenarioDto> HandleCoreAsync(CreateScenarioCommand request, CancellationToken cancellationToken)
    {
        var scenario = new WhatIfScenario();
        ScenarioRules.Apply(scenario, request);
        await scenarios.AddAsync(scenario, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WhatIfScenarioDto>(scenario);
    }
}
