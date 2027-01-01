// <copyright file="ReorderCrmRoutingRulesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="ReorderCrmRoutingRulesCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReorderCrmRoutingRulesCommandHandler(IRepository<CrmLeadRoutingRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<ReorderCrmRoutingRulesCommand, IReadOnlyList<CrmRoutingRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmRoutingRuleDto>> Handle(ReorderCrmRoutingRulesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmRoutingRuleDto>> HandleCoreAsync(ReorderCrmRoutingRulesCommand request, CancellationToken cancellationToken)
    {
        var all = (await rules.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToList();
        for (var position = 0; position < request.Ids!.Count; position++)
        {
            var rule = all.Find(r => r.Id == request.Ids[position]) ?? throw CrmReferences.Unknown("ids");
            rule.Priority = (position + 1) * 10;
            rules.Update(rule);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. all.OrderBy(r => r.Priority).Select(CrmRoutingRuleDto.From)];
    }
}
