// <copyright file="UpdateCoProductRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>Handles <see cref="UpdateCoProductRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateCoProductRuleCommandHandler(IRepository<CoProductAllocationRule> rules, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateCoProductRuleCommand, CoProductRuleDto>
{
    /// <inheritdoc/>
    public Task<CoProductRuleDto> Handle(UpdateCoProductRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CoProductRuleDto> HandleCoreAsync(UpdateCoProductRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CostingErrors.RuleNotFound();
        CoProductRuleRules.Apply(rule, request);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CoProductRuleDto>(rule);
    }
}
