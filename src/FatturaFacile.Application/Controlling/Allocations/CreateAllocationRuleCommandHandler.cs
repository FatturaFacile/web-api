// <copyright file="CreateAllocationRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Handles <see cref="CreateAllocationRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateAllocationRuleCommandHandler(IRepository<CostAllocationRule> rules, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateAllocationRuleCommand, AllocationRuleDto>
{
    /// <inheritdoc/>
    public Task<AllocationRuleDto> Handle(CreateAllocationRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AllocationRuleDto> HandleCoreAsync(CreateAllocationRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = new CostAllocationRule();
        AllocationRuleRules.Apply(rule, request);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AllocationRuleDto>(rule);
    }
}
