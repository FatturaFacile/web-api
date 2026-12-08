// <copyright file="CreateFiscalRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.FiscalEngine;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Creates a rule of the company.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="writer">The write rules.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateFiscalRuleCommandHandler(
    IRepository<FiscalRule> rules,
    FiscalRuleWriter writer,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateFiscalRuleCommand, FiscalRuleDto>
{
    /// <inheritdoc/>
    public Task<FiscalRuleDto> Handle(CreateFiscalRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalRuleDto> HandleCoreAsync(CreateFiscalRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = new FiscalRule(command.Country.Value!, command.RuleType.Value!, command.Code.Value!);
        rule.AssignTenant(tenantProvider.TenantId);
        rule.SetValue(command.ValueDecimal.Value, command.Value.Value?.GetRawText());
        rule.SetPeriod(command.ValidFrom.Value!.Value, command.ValidTo.Value, command.IsActive.Value ?? true);
        rule.Annotate(command.LegalReference.Value, command.Notes.Value);
        if (rule.IsActive)
        {
            await writer.EnsureNoOverlapAsync(rule.Country, rule.RuleType, rule.Code, rule.ValidFrom, rule.ValidTo, ignoreId: null, cancellationToken).ConfigureAwait(false);
        }

        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FiscalRuleDto.From(rule);
    }
}
