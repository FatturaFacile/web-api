// <copyright file="GetBeekeepingDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetBeekeepingDashboardQuery"/>.
/// </summary>
/// <param name="apiaries">The apiaries.</param>
/// <param name="hives">The hives.</param>
/// <param name="treatments">The varroa treatments.</param>
/// <param name="batches">The batches.</param>
/// <param name="clock">The clock.</param>
public sealed class GetBeekeepingDashboardQueryHandler(
    IRepository<Apiary> apiaries,
    IRepository<Hive> hives,
    IRepository<VarroaTreatment> treatments,
    IRepository<ExtractionBatch> batches,
    IDateTimeProvider clock)
    : IRequestHandler<GetBeekeepingDashboardQuery, BeekeepingDashboardDto>
{
    private static readonly Expression<Func<Hive, bool>> LiveHive =
        h => !h.IsNucleus && (h.Status == "active" || h.Status == "orphaned" || h.Status == "queenless_cell");

    private static readonly Expression<Func<Hive, bool>> LiveNucleus =
        h => h.IsNucleus && (h.Status == "active" || h.Status == "orphaned" || h.Status == "queenless_cell");

    /// <inheritdoc/>
    public async Task<BeekeepingDashboardDto> Handle(GetBeekeepingDashboardQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);

        return new BeekeepingDashboardDto(
            await apiaries.CountAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false),
            await hives.CountAsync(LiveHive, cancellationToken).ConfigureAwait(false),
            await hives.CountAsync(LiveNucleus, cancellationToken).ConfigureAwait(false),
            await hives.CountAsync(h => h.Status == "orphaned" || h.Status == "queenless_cell", cancellationToken).ConfigureAwait(false),
            await treatments.CountAsync(t => t.TreatmentDate <= today && t.WithdrawalEndDate > today, cancellationToken).ConfigureAwait(false),
            await batches.CountAsync(b => b.MoisturePct == null, cancellationToken).ConfigureAwait(false));
    }
}
