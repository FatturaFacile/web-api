// <copyright file="CreateSupplierCostRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.CostRules;

/// <summary>
/// Handles <see cref="CreateSupplierCostRuleCommand"/>.
/// </summary>
/// <param name="rules">The rule repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateSupplierCostRuleCommandHandler(IRepository<SupplierCostRule> rules, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateSupplierCostRuleCommand, SupplierCostRuleDto>
{
    /// <inheritdoc/>
    public Task<SupplierCostRuleDto> Handle(CreateSupplierCostRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierCostRuleDto> HandleCoreAsync(CreateSupplierCostRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = new SupplierCostRule(request.SupplierId!.Value, request.Keyword, request.CostAccountId!.Value);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SupplierCostRuleDto>(rule);
    }
}
