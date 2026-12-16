// <copyright file="DeleteCoProductRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>Handles <see cref="DeleteCoProductRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCoProductRuleCommandHandler(IRepository<CoProductAllocationRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCoProductRuleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCoProductRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCoProductRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CostingErrors.RuleNotFound();
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
