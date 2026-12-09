// <copyright file="ConfigureAutomationRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Settings;

/// <summary>
/// Handles <see cref="ConfigureAutomationRuleCommand"/> (Laravel "ConfigureAutomationRuleHandler"): saves the zero-click policy of
/// a workflow and records it in the audit trail. An unknown workflow is a 404, after the body was validated.
/// </summary>
/// <param name="rules">The automation rules.</param>
/// <param name="auditor">The audit trail.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ConfigureAutomationRuleCommandHandler(
    IRepository<AiAutomationRule> rules,
    AiAuditor auditor,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<ConfigureAutomationRuleCommand, AutomationRuleDto>
{
    /// <inheritdoc/>
    public Task<AutomationRuleDto> Handle(ConfigureAutomationRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AutomationRuleDto> HandleCoreAsync(ConfigureAutomationRuleCommand command, CancellationToken cancellationToken)
    {
        if (!SuggestionKinds.Workflows.Contains(command.Workflow, StringComparer.Ordinal))
        {
            throw AiCognitiveErrors.Workflow(command.Workflow);
        }

        var rule = (await rules.ListAsync(r => r.Workflow == command.Workflow, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var isNew = rule is null;
        rule ??= new AiAutomationRule(command.Workflow);
        var minConfidence = Math.Round(command.AutoApproveMinConfidence.Value!.Value, 2, MidpointRounding.AwayFromZero);
        rule.IsEnabled = command.IsEnabled.Value == true;
        rule.AutoApproveEnabled = command.AutoApproveEnabled.Value == true;
        rule.AutoApproveMinConfidence = minConfidence;
        rule.MaxAutoAmount = command.MaxAutoAmount.Or(fallback: null);
        rule.DataClassification = command.DataClassification.Value!;
        rule.PreferredProvider = command.PreferredProvider.Or(fallback: null);
        if (isNew)
        {
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rules.Update(rule);
        }

        var payload = new JsonObject
        {
            ["workflow"] = rule.Workflow,
            ["enabled"] = rule.IsEnabled,
            ["auto_approve"] = rule.AutoApproveEnabled,
            ["min_confidence"] = minConfidence,
            ["max_auto_amount"] = rule.MaxAutoAmount,
        };
        _ = await auditor.RecordAsync(
            AiAuditEvents.AutomationRuleConfigured,
            new AiAuditDetails(currentUser.UserId, "ai_automation_rule", rule.Id.ToString("D"), Provider: null, Model: null, Confidence: null, AiJson.Write(payload)),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AutomationRuleDto>(rule);
    }
}
