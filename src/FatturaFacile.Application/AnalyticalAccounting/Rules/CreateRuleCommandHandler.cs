// <copyright file="CreateRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>Handles <see cref="CreateRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateRuleCommandHandler(IRepository<AnalyticalDerivationRule> rules, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateRuleCommand, DerivationRuleDto>
{
    /// <inheritdoc/>
    public Task<DerivationRuleDto> Handle(CreateRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DerivationRuleDto> HandleCoreAsync(CreateRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = new AnalyticalDerivationRule();
        RuleRules.Apply(rule, request);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DerivationRuleDto>(rule);
    }
}
