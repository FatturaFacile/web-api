// <copyright file="SaveMatrixCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="SaveMatrixCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="sheets">The sheets.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="reader">The reader.</param>
public sealed class SaveMatrixCommandHandler(TimesheetAccess access, WeeklyTimesheets sheets, IRepository<PrjWbsNode> nodes, MatrixReader reader)
    : IRequestHandler<SaveMatrixCommand, MatrixDto>
{
    /// <inheritdoc/>
    public Task<MatrixDto> Handle(SaveMatrixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MatrixDto> HandleCoreAsync(SaveMatrixCommand request, CancellationToken cancellationToken)
    {

        var me = access.Me();
        var week = IsoWeek.Parse(request.WeekIso.Value);
        var period = await sheets.OpenAsync(me, week, cancellationToken).ConfigureAwait(false);
        var existing = await sheets.EntriesAsync(period.Id, cancellationToken).ConfigureAwait(false);
        var kept = new HashSet<Guid>();

        // Rows sent twice are one row: their cells are merged, the last value of a day wins.
        var rows = new Dictionary<TimesheetRowKey, (PrjProject Project, Dictionary<DateOnly, MatrixCellInput> Cells)>();
        for (var index = 0; index < request.Rows.Count; index++)
        {
            var row = request.Rows[index];
            var at = string.Create(CultureInfo.InvariantCulture, $"rows.{index}.");
            var project = await sheets.ProjectForTimeAsync(row.ProjectId.Value!.Value, at + "project_id", cancellationToken).ConfigureAwait(false);
            var activity = string.IsNullOrEmpty(row.ActivityTypeCode.Value) ? PrjTimesheetVocabulary.DefaultActivity : row.ActivityTypeCode.Value;
            if (!PrjTimesheetVocabulary.ActivityTypes.Contains(activity, StringComparer.Ordinal))
            {
                throw TimesheetErrors.UnknownActivity(at + "activity_type_code");
            }

            // The service desk has no tickets yet, so no ticket can be named.
            if (row.TicketId.Value is not null)
            {
                throw TimesheetErrors.UnknownTicket(at + "ticket_id");
            }

            var nodeId = row.WbsNodeId.Value;
            var projectId = project.Id;
            if (nodeId is { } node && !await nodes.AnyAsync(n => n.Id == node && n.ProjectId == projectId, cancellationToken).ConfigureAwait(false))
            {
                throw TimesheetErrors.NodeNotInProject(at + "wbs_node_id");
            }

            var key = new TimesheetRowKey(projectId, nodeId, activity, row.IsBillable.Value!.Value);
            if (!rows.TryGetValue(key, out var merged))
            {
                merged = (project, []);
                rows[key] = merged;
            }

            foreach (var cell in row.Cells)
            {
                var date = DateOnly.ParseExact(cell.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                merged.Cells[date] = week.Contains(date) ? cell : throw TimesheetErrors.DateOutsideWeek(at + "cells." + cell.Date);
            }
        }

        // Hours submitted or approved one by one are part of the cell but not of the sheet.
        var apart = await sheets.OutsideAsync(me, week, cancellationToken).ConfigureAwait(false);
        foreach (var (key, (project, cells)) in rows)
        {
            var filled = cells.Where(c => c.Value.Hours.Value > 0m).ToList();
            foreach (var (date, cell) in filled)
            {
                var fixedOnes = apart.Where(e => e.WorkDate == date && TimesheetRowKey.Of(e) == key).ToList();
                var hours = cell.Hours.Value!.Value - fixedOnes.Sum(e => e.HoursWorked);
                if (hours < 0m)
                {
                    throw TimesheetErrors.EntryLocked(fixedOnes[0].Status);
                }

                if (hours == 0m)
                {
                    continue;
                }

                // Several entries of one cell whose sum is unchanged are kept as they are.
                var same = existing.Where(e => e.WorkDate == date && TimesheetRowKey.Of(e) == key).ToList();
                if (same.Count > 1 && same.Sum(e => e.HoursWorked) == hours)
                {
                    kept.UnionWith(same.Select(e => e.Id));
                    continue;
                }

                var description = string.IsNullOrEmpty(cell.Description.Value) ? null : cell.Description.Value;
                _ = kept.Add(await sheets.UpsertAsync(period, project, key, date, hours, description, existing, cancellationToken).ConfigureAwait(false));
            }

            // A row without hours is remembered by an empty cell on Monday, dropped at submission.
            if (filled.Count == 0)
            {
                _ = kept.Add(await sheets.UpsertAsync(period, project, key, week.Start, 0m, description: null, existing, cancellationToken).ConfigureAwait(false));
            }
        }

        foreach (var entry in existing.Where(e => !kept.Contains(e.Id)))
        {
            await sheets.DeleteAsync(entry.Id, cancellationToken).ConfigureAwait(false);
        }

        await sheets.TotalAsync(period, cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(me, week, cancellationToken).ConfigureAwait(false);
    }
}
