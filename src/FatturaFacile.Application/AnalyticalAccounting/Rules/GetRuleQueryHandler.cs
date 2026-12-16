// <copyright file="GetRuleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>Handles <see cref="GetRuleQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetRuleQueryHandler(IRepository<AnalyticalDerivationRule> rules, IMapper mapper)
    : IRequestHandler<GetRuleQuery, DerivationRuleDto>
{
    /// <inheritdoc/>
    public Task<DerivationRuleDto> Handle(GetRuleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DerivationRuleDto> HandleCoreAsync(GetRuleQuery request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.RuleNotFound();
        return mapper.Map<DerivationRuleDto>(rule);
    }
}
