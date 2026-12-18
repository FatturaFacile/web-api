// <copyright file="CopyPreviousWeekCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="CopyPreviousWeekCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="sheets">The sheets.</param>
/// <param name="entries">The entries.</param>
/// <param name="projects">The projects.</param>
/// <param name="reader">The reader.</param>
public sealed class CopyPreviousWeekCommandHandler(TimesheetAccess access, WeeklyTimesheets sheets, IRepository<PrjTimeEntry> entries, IRepository<PrjProject> projects, MatrixReader reader)
    : IRequestHandler<CopyPreviousWeekCommand, MatrixDto>
{
    /// <inheritdoc/>
    public Task<MatrixDto> Handle(CopyPreviousWeekCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MatrixDto> HandleCoreAsync(CopyPreviousWeekCommand request, CancellationToken cancellationToken)
    {

        var me = access.Me();
        var week = IsoWeek.Parse(request.WeekIso.Value);
        var period = await sheets.OpenAsync(me, week, cancellationToken).ConfigureAwait(false);
        var existing = await sheets.EntriesAsync(period.Id, cancellationToken).ConfigureAwait(false);
        var apart = await sheets.OutsideAsync(me, week, cancellationToken).ConfigureAwait(false);
        var present = existing.Concat(apart).Select(TimesheetRowKey.Of).ToHashSet();
        var (start, end) = (week.Previous().Start, week.Previous().End);
        var source = await entries.ListAsync(e => e.UserId == me && e.WorkDate >= start && e.WorkDate <= end, cancellationToken).ConfigureAwait(false);

        foreach (var row in source.GroupBy(TimesheetRowKey.Of).Where(r => !present.Contains(r.Key)))
        {
            var project = await projects.GetByIdAsync(row.Key.ProjectId, cancellationToken).ConfigureAwait(false);
            if (project is null || PrjVocabulary.FinalStatuses.Contains(project.Status, StringComparer.Ordinal))
            {
                continue;
            }

            var copied = request.IncludeHours.Value == true ? row.Where(e => e.HoursWorked > 0m).ToList() : [];
            foreach (var entry in copied)
            {
                _ = await sheets.UpsertAsync(period, project, row.Key, entry.WorkDate.AddDays(7), entry.HoursWorked, entry.WorkSummary, existing, cancellationToken).ConfigureAwait(false);
            }

            if (copied.Count == 0)
            {
                _ = await sheets.UpsertAsync(period, project, row.Key, week.Start, 0m, description: null, existing, cancellationToken).ConfigureAwait(false);
            }
        }

        await sheets.TotalAsync(period, cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(me, week, cancellationToken).ConfigureAwait(false);
    }
}
