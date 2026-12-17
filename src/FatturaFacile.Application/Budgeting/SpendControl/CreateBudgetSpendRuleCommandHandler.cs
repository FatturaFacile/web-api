// <copyright file="CreateBudgetSpendRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="CreateBudgetSpendRuleCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="writer">The writer.</param>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateBudgetSpendRuleCommandHandler(
    BudgetControlAccess access,
    BudgetSpendRuleWriter writer,
    IRepository<BudgetSpendRule> rules,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateBudgetSpendRuleCommand, BudgetSpendRuleDto>
{
    /// <inheritdoc/>
    public Task<BudgetSpendRuleDto> Handle(CreateBudgetSpendRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetSpendRuleDto> HandleCoreAsync(CreateBudgetSpendRuleCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureCanManageAsync(cancellationToken).ConfigureAwait(false);
        var rule = new BudgetSpendRule();
        await writer.ApplyAsync(rule, request, cancellationToken).ConfigureAwait(false);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        await writer.RecordAsync(rule, "create", previousMode: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetSpendRuleDto>(rule);
    }
}
