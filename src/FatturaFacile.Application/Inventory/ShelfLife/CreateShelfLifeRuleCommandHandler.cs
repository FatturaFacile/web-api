// <copyright file="CreateShelfLifeRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Handles <see cref="CreateShelfLifeRuleCommand"/> (the legacy "CustomerShelfLifeRuleController::store"): only an owner or admin of the
/// tenant may create a rule (the legacy gate "inventory.manage").
/// </summary>
/// <param name="rules">The shelf-life rules.</param>
/// <param name="access">The manager check.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class CreateShelfLifeRuleCommandHandler(IRepository<CustomerShelfLifeRule> rules, InventoryManagerAccess access, ShelfLifeRuleDtoBuilder builder)
    : IRequestHandler<CreateShelfLifeRuleCommand, CustomerShelfLifeRuleDto>
{
    /// <inheritdoc/>
    public Task<CustomerShelfLifeRuleDto> Handle(CreateShelfLifeRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomerShelfLifeRuleDto> HandleCoreAsync(CreateShelfLifeRuleCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var rule = new CustomerShelfLifeRule();
        ShelfLifeRuleApplier.Apply(rule, command);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        return await builder.BuildOneAsync(rule, cancellationToken).ConfigureAwait(false);
    }
}
