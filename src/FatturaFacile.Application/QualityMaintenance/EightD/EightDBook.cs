// <copyright file="EightDBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Quality.Capa;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Opens, reads and checks the 8D reports.</summary>
/// <param name="reports">The reports.</param>
/// <param name="links">The non-conformity links.</param>
/// <param name="actions">The actions.</param>
/// <param name="nonconformities">The non-conformities.</param>
/// <param name="capa">The CAPA book of the quality module.</param>
/// <param name="mapper">The mapper.</param>
public sealed class EightDBook(
    IRepository<QmcEightDReport> reports,
    IRepository<QmcEightDNcr> links,
    IRepository<QmcEightDAction> actions,
    IRepository<QualityNonconformity> nonconformities,
    CapaBook capa,
    IMapper mapper)
{
    private const int TitleLength = 250;

    /// <summary>Gets the CAPA book of the quality module.</summary>
    public CapaBook Capa => capa;

    /// <summary>Gets the non-conformity book of the quality module.</summary>
    public NonconformityBook Records => capa.Records;

    /// <summary>Loads a report.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When it does not exist.</exception>
    public async Task<QmcEightDReport> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await reports.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QmcErrors.EightDNotFound();

    /// <summary>Loads a report that is still open or in progress.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">When it cannot be used.</exception>
    public async Task<QmcEightDReport> RequireActiveAsync(Guid id, CancellationToken cancellationToken)
    {
        var report = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return QmcVocabulary.ActiveEightDStatuses.Contains(report.Status, StringComparer.Ordinal) ? report : throw QmcErrors.EightDNotActive(report.Status);
    }

    /// <summary>Loads an open action of a report.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="actionId">The action.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The pending action.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When the report has no such action.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">When the action is done or cancelled.</exception>
    public async Task<QmcEightDAction> RequirePendingActionAsync(Guid reportId, Guid actionId, CancellationToken cancellationToken)
    {
        var action = await actions.GetByIdAsync(actionId, cancellationToken).ConfigureAwait(false);
        return action is null || action.EightDId != reportId ? throw QmcErrors.EightDActionNotFound() : Pending(action);
    }

    /// <summary>Loads the non-conformities of the ids.</summary>
    /// <param name="ids">The ids.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The non-conformities by number.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">When it cannot be used.</exception>
    public async Task<IReadOnlyList<QualityNonconformity>> ResolveAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToList();
        var found = await nonconformities.ListAsync(x => wanted.Contains(x.Id), cancellationToken).ConfigureAwait(false);
        return found.Count == wanted.Count ? [.. found.OrderBy(x => x.Number, StringComparer.Ordinal)] : throw QmcErrors.EightDNcrNotFound();
    }

    /// <summary>Gets the linked non-conformities.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The non-conformities by number.</returns>
    public async Task<IReadOnlyList<QualityNonconformity>> LinkedAsync(Guid reportId, CancellationToken cancellationToken)
    {
        var ids = (await links.ListAsync(x => x.EightDId == reportId, cancellationToken).ConfigureAwait(false)).Select(x => x.NcrId).ToList();
        var found = await nonconformities.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(x => x.Number, StringComparer.Ordinal)];
    }

    /// <summary>Finds the oldest active report covering a non-conformity.</summary>
    /// <param name="ncrId">The non-conformity.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The report, if any.</returns>
    public async Task<QmcEightDReport?> ActiveForAsync(Guid ncrId, CancellationToken cancellationToken)
    {
        var ids = (await links.ListAsync(x => x.NcrId == ncrId, cancellationToken).ConfigureAwait(false)).Select(x => x.EightDId).ToList();
        var active = QmcVocabulary.ActiveEightDStatuses;
        var found = await reports.ListAsync(x => ids.Contains(x.Id) && active.Contains(x.Status), cancellationToken).ConfigureAwait(false);
        return found.OrderBy(x => x.CreatedAt).ThenBy(x => x.Number, StringComparer.Ordinal).FirstOrDefault();
    }

    /// <summary>Adds a new report linked to the non-conformities; the caller saves.</summary>
    /// <param name="header">The header.</param>
    /// <param name="origin">The origin.</param>
    /// <param name="ncrs">The non-conformities.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The report.</returns>
    public Task<QmcEightDReport> OpenAsync(EightDHeaderFields header, string origin, IReadOnlyList<QualityNonconformity> ncrs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(ncrs);
        return OpenCoreAsync(header, origin, ncrs, cancellationToken);
    }

    /// <summary>Makes the links of a report match the non-conformities.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="ncrs">The non-conformities.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task LinkAsync(Guid reportId, IReadOnlyList<QualityNonconformity> ncrs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ncrs);
        return LinkCoreAsync(reportId, ncrs, cancellationToken);
    }

    /// <summary>Describes a report without its actions.</summary>
    /// <param name="report">The report.</param>
    /// <param name="ncrs">The linked non-conformities.</param>
    /// <param name="actionsCount">The number of actions.</param>
    /// <param name="today">The current date.</param>
    /// <returns>The description.</returns>
    public EightDDto Summarize(QmcEightDReport report, IEnumerable<QualityNonconformity> ncrs, int actionsCount, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(ncrs);
        return mapper.Map<EightDDto>(report) with
        {
            IsOverdue = report.TargetDate < today && QmcVocabulary.ActiveEightDStatuses.Contains(report.Status, StringComparer.Ordinal),
            D1Team = Parse(report.Team),
            D2Problem = Parse(report.Problem),
            D3Containment = Parse(report.Containment),
            D4RootCause = Parse(report.RootCause),
            D5Notes = report.CorrectiveNotes,
            D6Notes = report.ValidationNotes,
            D7Prevention = Parse(report.Prevention),
            D8Closure = Parse(report.Closure),
            ActionsCount = actionsCount,
            Ncrs = [.. ncrs.OrderBy(x => x.Number, StringComparer.Ordinal).Select(mapper.Map<EightDNcrDto>)],
        };
    }

    /// <summary>Describes a saved report with its actions and non-conformities.</summary>
    /// <param name="report">The report.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The description.</returns>
    public Task<EightDDto> DescribeAsync(QmcEightDReport report, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        return DescribeCoreAsync(report, cancellationToken);
    }

    /// <summary>Gets the actions of a report by discipline.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The actions.</returns>
    public async Task<IReadOnlyList<QmcEightDAction>> ActionsAsync(Guid reportId, CancellationToken cancellationToken)
    {
        var rows = await actions.ListAsync(x => x.EightDId == reportId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(x => x.Discipline).ThenBy(x => x.CreatedAt)];
    }

    /// <summary>Describes an action.</summary>
    /// <param name="action">The action.</param>
    /// <param name="today">The current date.</param>
    /// <returns>The description.</returns>
    public EightDActionDto Describe(QmcEightDAction action, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(action);
        return mapper.Map<EightDActionDto>(action) with
        {
            IsOverdue = action.TargetDate < today && QmcVocabulary.PendingActionStatuses.Contains(action.Status, StringComparer.Ordinal),
        };
    }

    private static QmcEightDAction Pending(QmcEightDAction action) =>
        QmcVocabulary.PendingActionStatuses.Contains(action.Status, StringComparer.Ordinal) ? action : throw QmcErrors.EightDActionClosed(action.Status);

    private static string ProblemOf(QualityNonconformity record) =>
        EightDJson.Problem(new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["what"] = record.Title,
            ["when"] = record.DetectedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["how"] = record.Description,
        });

    private static JsonElement? Parse(string? json) => json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);

    private async Task<QmcEightDReport> OpenCoreAsync(EightDHeaderFields header, string origin, IReadOnlyList<QualityNonconformity> ncrs, CancellationToken cancellationToken)
    {
        var today = await Records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var stem = "8D-" + today.Year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await reports.ListAsync(x => x.Number.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        var first = ncrs.Count > 0 ? ncrs[0] : null;
        var title = header.Title.Value ?? (first is null ? string.Empty : $"{first.Number} · {first.Title}");
        var leader = header.LeaderId.Value ?? Records.UserId;
        var report = new QmcEightDReport
        {
            Number = ReturnsNumbering.Following(stem, used.Select(x => x.Number)),
            Title = title.Length <= TitleLength ? title : title[..TitleLength],
            Origin = origin,
            Kind = header.Kind.Value ?? "corrective",
            LeaderId = leader,
            TargetDate = header.TargetDate.Value,
            Team = EightDJson.Team(leader, members: []),
            Problem = first is null ? null : ProblemOf(first),
            OpenedBy = Records.UserId,
        };
        await reports.AddAsync(report, cancellationToken).ConfigureAwait(false);
        await LinkAsync(report.Id, ncrs, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["origin"] = origin, ["ncrs"] = ncrs.Count };
        await Records.Journal.AuditAsync("QMC_EIGHT_D_OPENED", nameof(QmcEightDReport), report.Id, details, cancellationToken).ConfigureAwait(false);
        return report;
    }

    private async Task LinkCoreAsync(Guid reportId, IReadOnlyList<QualityNonconformity> ncrs, CancellationToken cancellationToken)
    {
        var current = await links.ListAsync(x => x.EightDId == reportId, cancellationToken).ConfigureAwait(false);
        foreach (var link in current.Where(x => ncrs.All(n => n.Id != x.NcrId)))
        {
            links.Remove(link);
        }

        foreach (var ncr in ncrs.Where(n => current.All(x => x.NcrId != n.Id)))
        {
            await links.AddAsync(new QmcEightDNcr { EightDId = reportId, NcrId = ncr.Id }, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<EightDDto> DescribeCoreAsync(QmcEightDReport report, CancellationToken cancellationToken)
    {
        var today = await Records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var rows = await ActionsAsync(report.Id, cancellationToken).ConfigureAwait(false);
        var ncrs = await LinkedAsync(report.Id, cancellationToken).ConfigureAwait(false);
        return Summarize(report, ncrs, rows.Count, today) with { Actions = [.. rows.Select(x => Describe(x, today))] };
    }
}
