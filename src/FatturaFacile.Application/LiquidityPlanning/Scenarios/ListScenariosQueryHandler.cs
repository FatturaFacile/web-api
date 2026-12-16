// <copyright file="ListScenariosQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>Handles <see cref="ListScenariosQuery"/>.</summary>
/// <param name="scenarios">The scenarios.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListScenariosQueryHandler(IRepository<WhatIfScenario> scenarios, IMapper mapper)
    : IRequestHandler<ListScenariosQuery, IReadOnlyList<WhatIfScenarioDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WhatIfScenarioDto>> Handle(ListScenariosQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<WhatIfScenarioDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var found = await scenarios.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(s => s.Name, StringComparer.Ordinal).Select(mapper.Map<WhatIfScenarioDto>)];
    }
}
