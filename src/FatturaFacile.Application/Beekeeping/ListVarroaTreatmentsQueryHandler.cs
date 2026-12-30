// <copyright file="ListVarroaTreatmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ListVarroaTreatmentsQuery"/>.
/// </summary>
/// <param name="treatments">The treatments.</param>
/// <param name="apiaries">The apiaries.</param>
/// <param name="clock">The clock.</param>
public sealed class ListVarroaTreatmentsQueryHandler(
    IRepository<VarroaTreatment> treatments,
    IRepository<Apiary> apiaries,
    IDateTimeProvider clock)
    : IRequestHandler<ListVarroaTreatmentsQuery, IReadOnlyList<VarroaTreatmentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<VarroaTreatmentDto>> Handle(ListVarroaTreatmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<VarroaTreatmentDto>> HandleCoreAsync(ListVarroaTreatmentsQuery request, CancellationToken cancellationToken)
    {
        Guid? apiaryId = null;
        if (!string.IsNullOrWhiteSpace(request.ApiaryId))
        {
            if (!Guid.TryParse(request.ApiaryId, out var parsed))
            {
                return [];
            }

            apiaryId = parsed;
        }

        var from = DateOnly.MinValue;
        var to = DateOnly.MaxValue;
        if (int.TryParse(request.Year, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year) && year is >= 1 and <= 9999)
        {
            from = new DateOnly(year, 1, 1);
            to = new DateOnly(year, 12, 31);
        }

        var rows = await treatments.ListAsync(
            t => (apiaryId == null || t.ApiaryId == apiaryId) && t.TreatmentDate >= from && t.TreatmentDate <= to,
            cancellationToken).ConfigureAwait(false);
        var apiaryIds = rows.Select(t => t.ApiaryId).Distinct().ToList();
        var byId = (await apiaries.ListAsync(a => apiaryIds.Contains(a.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(a => a.Id);
        var today = DateOnly.FromDateTime(clock.UtcNow);

        return [.. rows.OrderByDescending(t => t.TreatmentDate).Select(t => VarroaTreatmentViews.Create(t, byId.GetValueOrDefault(t.ApiaryId), today))];
    }
}
