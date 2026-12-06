// <copyright file="DeleteSupplierCostRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.CostRules;

/// <summary>
/// Handles <see cref="DeleteSupplierCostRuleCommand"/> (a soft delete, where Laravel hard-deletes the row).
/// </summary>
/// <param name="rules">The rule repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSupplierCostRuleCommandHandler(IRepository<SupplierCostRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSupplierCostRuleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteSupplierCostRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SupplierCostRule), id);
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
