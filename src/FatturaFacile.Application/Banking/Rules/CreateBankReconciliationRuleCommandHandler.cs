// <copyright file="CreateBankReconciliationRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Handles <see cref="CreateBankReconciliationRuleCommand"/>.
/// </summary>
/// <param name="rules">The rule repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateBankReconciliationRuleCommandHandler(IRepository<BankReconciliationRule> rules, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateBankReconciliationRuleCommand, BankReconciliationRuleDto>
{
    /// <inheritdoc/>
    public Task<BankReconciliationRuleDto> Handle(CreateBankReconciliationRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BankReconciliationRuleDto> HandleCoreAsync(CreateBankReconciliationRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = new BankReconciliationRule(BankRuleDefinitions.ForNew(command));
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BankReconciliationRuleDto>(rule);
    }
}
