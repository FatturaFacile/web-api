// <copyright file="ListGovControlTestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovControlTestsQuery"/>.</summary>
/// <param name="rules">The control rules.</param>
/// <param name="runs">The tests.</param>
/// <param name="executor">The executor.</param>
/// <param name="directory">The members.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListGovControlTestsQueryHandler(GovernanceControls rules, IRepository<GovControlTestRun> runs, IQueryExecutor executor, GovernanceDirectory directory, IMapper mapper) : IRequestHandler<ListGovControlTestsQuery, IReadOnlyList<GovControlTestDto>>
{
    private const int MaxRows = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<GovControlTestDto>> Handle(ListGovControlTestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<GovControlTestDto>> HandleCoreAsync(ListGovControlTestsQuery request, CancellationToken cancellationToken)
    {
        _ = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            runs.Query().Where(r => r.ControlId == request.Id).OrderByDescending(r => r.TestedOn).ThenByDescending(r => r.CreatedAt).Take(MaxRows),
            cancellationToken).ConfigureAwait(false);
        var testers = await directory.ReferencesAsync(rows.Select(r => r.TesterId), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => mapper.Map<GovControlTestDto>(r) with { Tester = r.TesterId is { } tester ? testers[tester] : null })];
    }
}
