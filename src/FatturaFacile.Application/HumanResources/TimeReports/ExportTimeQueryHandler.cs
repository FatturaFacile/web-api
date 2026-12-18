// <copyright file="ExportTimeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Handles <see cref="ExportTimeQuery"/>: only the owners and administrators of the company export working time.</summary>
/// <param name="actors">The actors.</param>
/// <param name="days">The daily records.</param>
/// <param name="profiles">The recording profiles.</param>
/// <param name="names">The names.</param>
public sealed class ExportTimeQueryHandler(TimeActors actors, IRepository<DailyTimeRecord> days, IRepository<TimeProfile> profiles, TimeNames names)
    : IRequestHandler<ExportTimeQuery, TimeExportFile>
{
    private const string ContentType = "text/csv; charset=UTF-8";

    /// <inheritdoc/>
    public Task<TimeExportFile> Handle(ExportTimeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeExportFile> HandleCoreAsync(ExportTimeQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var employeeId = request.EmployeeId;
        if (employeeId is { } member)
        {
            await actors.EnsureMemberAsync(member, cancellationToken).ConfigureAwait(false);
        }

        var from = request.From!.Value;
        var to = request.To!.Value;
        var records = (await days.ListAsync(x => x.WorkDate >= from && x.WorkDate <= to && (employeeId == null || x.UserId == employeeId), cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.UserId)
            .ThenBy(x => x.WorkDate)
            .ToList();
        var users = records.Select(x => x.UserId).Distinct().ToList();
        var userNames = await names.ForAsync(users, cancellationToken).ConfigureAwait(false);
        var period = string.Create(CultureInfo.InvariantCulture, $"{from:yyyy-MM-dd}_{to:yyyy-MM-dd}");
        if (string.Equals(request.Format, TimeExportFormats.LulCsv, StringComparison.Ordinal))
        {
            return new TimeExportFile($"lul_{period}.csv", ContentType, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(LulCsvBuilder.Build(records, userNames)));
        }

        var nightWorkers = (await profiles.ListAsync(x => users.Contains(x.UserId) && x.IsRegularNightWorker, cancellationToken).ConfigureAwait(false)).Select(x => x.UserId).ToHashSet();
        var text = SecoCsvBuilder.Build(records, userNames, nightWorkers);
        byte[] bytes = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text)];
        return new TimeExportFile($"seco_{period}.csv", ContentType, bytes);
    }
}
