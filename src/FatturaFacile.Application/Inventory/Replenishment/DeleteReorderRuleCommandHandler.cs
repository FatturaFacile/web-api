// <copyright file="DeleteReorderRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Handles <see cref="DeleteReorderRuleCommand"/> (the legacy "ReplenishmentController::destroy").
/// </summary>
/// <param name="rules">The reorder rules.</param>
public sealed class DeleteReorderRuleCommandHandler(IRepository<StockReorderRule> rules)
    : IRequestHandler<DeleteReorderRuleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteReorderRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteReorderRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockReorderRule), command.Id);
        rules.Remove(rule);
        return true;
    }
}
