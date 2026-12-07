// <copyright file="DeleteBankReconciliationRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Handles <see cref="DeleteBankReconciliationRuleCommand"/>: the rule is soft-deleted; 404 when it does not exist or belongs to
/// another company.
/// </summary>
/// <param name="rules">The rule repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteBankReconciliationRuleCommandHandler(IRepository<BankReconciliationRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBankReconciliationRuleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteBankReconciliationRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BankReconciliationRule), id);
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
