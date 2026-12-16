// <copyright file="UpdateRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>Handles <see cref="UpdateRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateRuleCommandHandler(IRepository<AnalyticalDerivationRule> rules, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateRuleCommand, DerivationRuleDto>
{
    /// <inheritdoc/>
    public Task<DerivationRuleDto> Handle(UpdateRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DerivationRuleDto> HandleCoreAsync(UpdateRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.RuleNotFound();
        RuleRules.Apply(rule, request);
        rules.Update(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DerivationRuleDto>(rule);
    }
}
