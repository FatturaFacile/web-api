// <copyright file="SaveCrmRoutingRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="SaveCrmRoutingRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="references">The references.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmRoutingRuleCommandHandler(IRepository<CrmLeadRoutingRule> rules, CrmReferences references, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmRoutingRuleCommand, CrmRoutingRuleDto>
{
    /// <inheritdoc/>
    public Task<CrmRoutingRuleDto> Handle(SaveCrmRoutingRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmRoutingRuleDto> HandleCoreAsync(SaveCrmRoutingRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = request.Id is { } id
            ? await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CrmLeadRoutingRule), id)
            : new CrmLeadRoutingRule();

        foreach (var user in request.AssigneeUserIds ?? [])
        {
            await references.EnsureMemberAsync(user, "assignee_user_ids", cancellationToken).ConfigureAwait(false);
        }

        rule.Name = request.Name ?? rule.Name;
        rule.Priority = request.Priority ?? rule.Priority;
        rule.Conditions = request.Conditions is null ? rule.Conditions : CrmRoutingJson.Write(request.Conditions);
        rule.Strategy = request.Strategy ?? rule.Strategy;
        rule.AssigneeUserIds = request.AssigneeUserIds is null ? rule.AssigneeUserIds : JsonSerializer.Serialize(request.AssigneeUserIds);
        rule.IsDefault = request.IsDefault ?? rule.IsDefault;
        rule.IsActive = request.IsActive ?? rule.IsActive;
        if (request.Id is null)
        {
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rules.Update(rule);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmRoutingRuleDto.From(rule);
    }
}
