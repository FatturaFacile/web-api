// <copyright file="SaveCrmEngagementRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="SaveCrmEngagementRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmEngagementRuleCommandHandler(IRepository<CrmLeadScoringRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmEngagementRuleCommand, CrmEngagementRuleDto>
{
    /// <inheritdoc/>
    public Task<CrmEngagementRuleDto> Handle(SaveCrmEngagementRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmEngagementRuleDto> HandleCoreAsync(SaveCrmEngagementRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = request.Id is { } id
            ? await ExistingAsync(id, cancellationToken).ConfigureAwait(false)
            : new CrmLeadScoringRule();

        rule.Name = request.Name ?? rule.Name;
        rule.RuleType = request.RuleType ?? rule.RuleType;
        rule.Field = request.Field.HasValue ? request.Field.Value : rule.Field;
        rule.Operator = request.Operator.HasValue ? request.Operator.Value : rule.Operator;
        if (request.Value.HasValue)
        {
            rule.Value = request.Value.Value is null ? null : JsonSerializer.Serialize(request.Value.Value);
        }

        rule.ActivityType = request.ActivityType.HasValue ? request.ActivityType.Value : rule.ActivityType;
        rule.ActivityStatus = request.ActivityStatus.HasValue ? request.ActivityStatus.Value : rule.ActivityStatus;
        rule.Points = request.Points ?? rule.Points;
        rule.MaxPoints = request.MaxPoints.HasValue ? request.MaxPoints.Value : rule.MaxPoints;
        rule.Sequence = request.Sequence ?? rule.Sequence;
        rule.IsActive = request.IsActive ?? rule.IsActive;
        if (string.Equals(rule.RuleType, "field", StringComparison.Ordinal) && (rule.Field is null || rule.Operator is null))
        {
            throw new FieldRuleViolationException("crm_rule_invalid", rule.Field is null ? "field" : "operator", "A field rule needs a field and an operator.");
        }

        if (string.Equals(rule.RuleType, "activity", StringComparison.Ordinal) && rule.ActivityType is null)
        {
            throw new FieldRuleViolationException("crm_rule_invalid", "activity_type", "An activity rule needs an activity type.");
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
        return CrmEngagementRuleDto.From(rule);
    }

    private async Task<CrmLeadScoringRule> ExistingAsync(Guid id, CancellationToken cancellationToken) =>
        await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { Category: null } found
            ? found
            : throw EntityNotFoundException.For(nameof(CrmLeadScoringRule), id);
}
