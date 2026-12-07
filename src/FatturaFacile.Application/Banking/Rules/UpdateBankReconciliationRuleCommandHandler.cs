// <copyright file="UpdateBankReconciliationRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Handles <see cref="UpdateBankReconciliationRuleCommand"/>: 404 when the rule does not exist or belongs to another company.
/// </summary>
/// <param name="rules">The rule repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateBankReconciliationRuleCommandHandler(IRepository<BankReconciliationRule> rules, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateBankReconciliationRuleCommand, BankReconciliationRuleDto>
{
    /// <inheritdoc/>
    public Task<BankReconciliationRuleDto> Handle(UpdateBankReconciliationRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BankReconciliationRuleDto> HandleCoreAsync(UpdateBankReconciliationRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BankReconciliationRule), command.Id);
        rule.Configure(BankRuleDefinitions.Merge(rule, command));
        rules.Update(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BankReconciliationRuleDto>(rule);
    }
}
