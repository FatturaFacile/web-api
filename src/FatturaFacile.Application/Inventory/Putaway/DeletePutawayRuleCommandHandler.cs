// <copyright file="DeletePutawayRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Handles <see cref="DeletePutawayRuleCommand"/> (the legacy "PutawayController::destroy").
/// </summary>
/// <param name="rules">The putaway rules.</param>
/// <param name="access">The manager check.</param>
public sealed class DeletePutawayRuleCommandHandler(IRepository<PutawayRule> rules, InventoryManagerAccess access)
    : IRequestHandler<DeletePutawayRuleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeletePutawayRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeletePutawayRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(PutawayRule), command.Id);
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        rules.Remove(rule);
        return true;
    }
}
