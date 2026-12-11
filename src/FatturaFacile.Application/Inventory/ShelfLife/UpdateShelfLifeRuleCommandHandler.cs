// <copyright file="UpdateShelfLifeRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Handles <see cref="UpdateShelfLifeRuleCommand"/> (the legacy "CustomerShelfLifeRuleController::update"): only an owner or admin of the
/// tenant may change a rule (the legacy gate "inventory.manage").
/// </summary>
/// <param name="rules">The shelf-life rules.</param>
/// <param name="access">The manager check.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class UpdateShelfLifeRuleCommandHandler(IRepository<CustomerShelfLifeRule> rules, InventoryManagerAccess access, ShelfLifeRuleDtoBuilder builder)
    : IRequestHandler<UpdateShelfLifeRuleCommand, CustomerShelfLifeRuleDto>
{
    /// <inheritdoc/>
    public Task<CustomerShelfLifeRuleDto> Handle(UpdateShelfLifeRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomerShelfLifeRuleDto> HandleCoreAsync(UpdateShelfLifeRuleCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var rule = await rules.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CustomerShelfLifeRule), command.Id);
        ShelfLifeRuleApplier.Apply(rule, command);
        rules.Update(rule);
        return await builder.BuildOneAsync(rule, cancellationToken).ConfigureAwait(false);
    }
}
