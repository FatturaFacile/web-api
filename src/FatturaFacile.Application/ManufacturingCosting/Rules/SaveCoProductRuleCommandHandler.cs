// <copyright file="SaveCoProductRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>Handles <see cref="SaveCoProductRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveCoProductRuleCommandHandler(IRepository<CoProductAllocationRule> rules, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveCoProductRuleCommand, CoProductRuleDto>
{
    /// <inheritdoc/>
    public Task<CoProductRuleDto> Handle(SaveCoProductRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CoProductRuleDto> HandleCoreAsync(SaveCoProductRuleCommand request, CancellationToken cancellationToken)
    {
        var bomId = request.BomId.Value!.Value;
        var itemId = request.ProductItemId.Value!.Value;
        var found = await rules.ListAsync(r => r.BomId == bomId && r.ProductItemId == itemId, cancellationToken).ConfigureAwait(false);
        var rule = found.Count > 0 ? found[0] : new CoProductAllocationRule { BomId = bomId, ProductItemId = itemId };
        CoProductRuleRules.Apply(rule, request);
        if (found.Count == 0)
        {
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            // Lists are not tracked.
            rules.Update(rule);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CoProductRuleDto>(rule);
    }
}
