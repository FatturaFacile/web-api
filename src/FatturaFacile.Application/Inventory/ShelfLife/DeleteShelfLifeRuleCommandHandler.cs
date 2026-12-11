// <copyright file="DeleteShelfLifeRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Handles <see cref="DeleteShelfLifeRuleCommand"/> (the legacy "CustomerShelfLifeRuleController::destroy"): only an owner or admin of
/// the tenant may delete a rule (the legacy gate "inventory.manage").
/// </summary>
/// <param name="rules">The shelf-life rules.</param>
/// <param name="access">The manager check.</param>
public sealed class DeleteShelfLifeRuleCommandHandler(IRepository<CustomerShelfLifeRule> rules, InventoryManagerAccess access)
    : IRequestHandler<DeleteShelfLifeRuleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteShelfLifeRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteShelfLifeRuleCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var rule = await rules.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CustomerShelfLifeRule), command.Id);
        rules.Remove(rule);
        return true;
    }
}
