// <copyright file="UpdateAllocationRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Handles <see cref="UpdateAllocationRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateAllocationRuleCommandHandler(IRepository<CostAllocationRule> rules, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateAllocationRuleCommand, AllocationRuleDto>
{
    /// <inheritdoc/>
    public Task<AllocationRuleDto> Handle(UpdateAllocationRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AllocationRuleDto> HandleCoreAsync(UpdateAllocationRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ControllingErrors.AllocationRuleNotFound();
        AllocationRuleRules.Apply(rule, request);
        rules.Update(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AllocationRuleDto>(rule);
    }
}
