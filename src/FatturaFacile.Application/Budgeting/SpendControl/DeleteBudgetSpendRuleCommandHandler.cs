// <copyright file="DeleteBudgetSpendRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="DeleteBudgetSpendRuleCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="writer">The writer.</param>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteBudgetSpendRuleCommandHandler(
    BudgetControlAccess access,
    BudgetSpendRuleWriter writer,
    IRepository<BudgetSpendRule> rules,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteBudgetSpendRuleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteBudgetSpendRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteBudgetSpendRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.RuleNotFound();
        await access.EnsureCanManageAsync(cancellationToken).ConfigureAwait(false);
        await writer.RecordAsync(rule, "delete", rule.Mode, cancellationToken).ConfigureAwait(false);
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
