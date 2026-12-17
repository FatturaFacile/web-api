// <copyright file="DeleteConditionRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Handles <see cref="DeleteConditionRuleCommand"/>.</summary>
/// <param name="book">The rule book.</param>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteConditionRuleCommandHandler(ConditionRuleBook book, IRepository<QmcConditionRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteConditionRuleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteConditionRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteConditionRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
