// <copyright file="UpdateBudgetSpendRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="UpdateBudgetSpendRuleCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="writer">The writer.</param>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateBudgetSpendRuleCommandHandler(
    BudgetControlAccess access,
    BudgetSpendRuleWriter writer,
    IRepository<BudgetSpendRule> rules,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UpdateBudgetSpendRuleCommand, BudgetSpendRuleDto>
{
    /// <inheritdoc/>
    public Task<BudgetSpendRuleDto> Handle(UpdateBudgetSpendRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetSpendRuleDto> HandleCoreAsync(UpdateBudgetSpendRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.RuleNotFound();
        await access.EnsureCanManageAsync(cancellationToken).ConfigureAwait(false);
        var previous = rule.Mode;
        await writer.ApplyAsync(rule, request, cancellationToken).ConfigureAwait(false);
        rules.Update(rule);
        await writer.RecordAsync(rule, "update", previous, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetSpendRuleDto>(rule);
    }
}
