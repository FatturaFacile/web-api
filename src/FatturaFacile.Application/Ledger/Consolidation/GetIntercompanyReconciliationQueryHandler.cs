// <copyright file="GetIntercompanyReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="GetIntercompanyReconciliationQuery"/>: translates the balances of the members as a run would, and compares, for every
/// receivable/payable and revenue/cost mapping of every relation, the balance of the first company with the one of the second. A pair is
/// reconciled when the two balances differ by no more than the tolerance of the relation.
/// </summary>
/// <param name="groups">The group store.</param>
/// <param name="loader">The inputs loader.</param>
public sealed class GetIntercompanyReconciliationQueryHandler(ConsolidationGroupStore groups, ConsolidationInputsLoader loader)
    : IRequestHandler<GetIntercompanyReconciliationQuery, IntercompanyReconciliationDto>
{
    /// <inheritdoc/>
    public Task<IntercompanyReconciliationDto> Handle(GetIntercompanyReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyReconciliationDto> HandleCoreAsync(GetIntercompanyReconciliationQuery query, CancellationToken cancellationToken)
    {
        var group = await groups.GetAsync(query.GroupId, cancellationToken).ConfigureAwait(false);
        var inputs = await loader.LoadAsync(group, query.FiscalPeriodId!.Value, cancellationToken).ConfigureAwait(false);
        var workspace = new ConsolidationWorkspace(Guid.Empty, inputs);
        MemberBalanceBuilder.Build(workspace);
        var rows = new List<IntercompanyReconciliationRowDto>();
        foreach (var input in inputs.Relations)
        {
            foreach (var mapping in input.Mappings.Where(m => m.AccountBId is not null && !string.Equals(m.MappingType, ConsolidationVocabulary.MappingInvestmentEquity, StringComparison.Ordinal)))
            {
                var measure = IntercompanyPairMeasure.Of(workspace, input.Relation, mapping);
                rows.Add(IntercompanyReconciliationRowDto.From(measure, workspace.NameOf(input.Relation.EntityATenantId), workspace.NameOf(input.Relation.EntityBTenantId)));
            }
        }

        var reconciled = rows.Count(r => r.IsReconciled);
        return new IntercompanyReconciliationDto(
            group.Id,
            inputs.FiscalPeriodId,
            group.GroupCurrency,
            LedgerDateFormat.Day(inputs.PeriodEnd),
            rows,
            reconciled,
            rows.Count - reconciled,
            reconciled == rows.Count);
    }
}
