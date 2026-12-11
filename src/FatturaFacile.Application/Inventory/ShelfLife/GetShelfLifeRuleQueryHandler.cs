// <copyright file="GetShelfLifeRuleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Handles <see cref="GetShelfLifeRuleQuery"/> (the legacy "CustomerShelfLifeRuleController::show").
/// </summary>
/// <param name="rules">The shelf-life rules.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class GetShelfLifeRuleQueryHandler(IRepository<CustomerShelfLifeRule> rules, ShelfLifeRuleDtoBuilder builder)
    : IRequestHandler<GetShelfLifeRuleQuery, CustomerShelfLifeRuleDto>
{
    /// <inheritdoc/>
    public Task<CustomerShelfLifeRuleDto> Handle(GetShelfLifeRuleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomerShelfLifeRuleDto> HandleCoreAsync(GetShelfLifeRuleQuery query, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CustomerShelfLifeRule), query.Id);
        return await builder.BuildOneAsync(rule, cancellationToken).ConfigureAwait(false);
    }
}
