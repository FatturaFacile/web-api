// <copyright file="GetMrpRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MrpPlanning.Runs;

/// <summary>Reads a run and aggregates its proposals and buckets.</summary>
/// <param name="runs">The runs.</param>
/// <param name="proposals">The proposals.</param>
/// <param name="buckets">The buckets.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetMrpRunQueryHandler(
    IRepository<MrpRunExecution> runs,
    IRepository<MrpActionProposal> proposals,
    IRepository<MrpCapacityBucket> buckets,
    IMapper mapper)
    : IRequestHandler<GetMrpRunQuery, MrpRunSummaryDto>
{
    /// <inheritdoc/>
    public Task<MrpRunSummaryDto> Handle(GetMrpRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, int> Count(IEnumerable<string> codes) =>
        codes.GroupBy(c => c, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);

    private async Task<MrpRunSummaryDto> HandleCoreAsync(GetMrpRunQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MrpErrors.RunNotFound();
        var rows = await proposals.ListAsync(p => p.RunId == request.Id, cancellationToken).ConfigureAwait(false);
        var days = await buckets.ListAsync(b => b.RunId == request.Id, cancellationToken).ConfigureAwait(false);
        return new MrpRunSummaryDto
        {
            Run = mapper.Map<MrpRunDto>(run),
            Kpis = new MrpRunKpisDto
            {
                ProposalsTotal = rows.Count,
                ByType = Count(rows.Select(p => p.ProposalType)),
                ByStatus = Count(rows.Select(p => p.Status)),
                ByException = Count(rows.SelectMany(p => p.ExceptionCodes())),
                CapacityBuckets = days.Count,
                OverloadedBuckets = days.Count(b => b.IsOverloaded),
                OverloadedWorkCenters = days.Where(b => b.IsOverloaded).Select(b => b.WorkCenterId).Distinct().Count(),
                MaxLoadPercentage = days.Count == 0 ? 0m : days.Max(b => b.LoadPercentage),
                ExecutionDurationMs = run.ExecutionDurationMs,
            },
        };
    }
}
