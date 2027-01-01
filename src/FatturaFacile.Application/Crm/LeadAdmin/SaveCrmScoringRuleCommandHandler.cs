// <copyright file="SaveCrmScoringRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="SaveCrmScoringRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmScoringRuleCommandHandler(IRepository<CrmLeadScoringRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmScoringRuleCommand, CrmScoringRuleDto>
{
    /// <inheritdoc/>
    public Task<CrmScoringRuleDto> Handle(SaveCrmScoringRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmScoringRuleDto> HandleCoreAsync(SaveCrmScoringRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = request.Id is { } id
            ? await ExistingAsync(id, cancellationToken).ConfigureAwait(false)
            : new CrmLeadScoringRule();

        if (request.Code is { } code && !string.Equals(code, rule.Code, StringComparison.Ordinal))
        {
            if (await rules.AnyAsync(r => r.Code == code, cancellationToken).ConfigureAwait(false))
            {
                throw new FieldRuleViolationException("crm_code_taken", "code", "The code is already in use.");
            }

            rule.Code = code;
        }

        rule.Name = request.Name ?? rule.Name;
        rule.Category = request.Category ?? rule.Category;
        rule.Field = request.Field.HasValue ? request.Field.Value : rule.Field;
        rule.EventType = request.EventType.HasValue ? request.EventType.Value : rule.EventType;
        rule.Operator = request.Operator.HasValue ? request.Operator.Value : rule.Operator;
        if (request.Value.HasValue)
        {
            rule.Value = request.Value.Value is { ValueKind: not (JsonValueKind.Null or JsonValueKind.Undefined) } value ? value.GetRawText() : null;
        }

        rule.Points = request.Points ?? rule.Points;
        rule.MaxApplications = request.MaxApplications.HasValue ? request.MaxApplications.Value : rule.MaxApplications;
        rule.DecayDays = request.DecayDays.HasValue ? request.DecayDays.Value : rule.DecayDays;
        rule.IsActive = request.IsActive ?? rule.IsActive;
        if (rule.Value is { Length: > 2000 })
        {
            throw new FieldRuleViolationException("crm_rule_invalid", "value", "The value is too long.");
        }

        if (CrmScoringRuleFields.Check(rule) is { } error)
        {
            throw new FieldRuleViolationException("crm_rule_invalid", error.Field, error.Message);
        }

        if (request.Id is null)
        {
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rules.Update(rule);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmScoringRuleDto.From(rule);
    }

    private async Task<CrmLeadScoringRule> ExistingAsync(Guid id, CancellationToken cancellationToken) =>
        await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { Category: not null } found
            ? found
            : throw EntityNotFoundException.For(nameof(CrmLeadScoringRule), id);
}
