// <copyright file="QualityEightDBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Reads and writes the 8D reports of quality maintenance in the shape of the quality module.</summary>
/// <param name="reports">The 8D reports of quality maintenance.</param>
public sealed class QualityEightDBook(EightDBook reports)
{
    private const string FiveWhysKey = "five_whys";
    private const string SummaryKey = "summary";
    private const string EscapeKey = "escape_point";
    private const string SystemicKey = "systemic_notes";
    private const string CheckDateKey = "effectiveness_check_date";

    /// <summary>Gets the underlying book.</summary>
    public EightDBook Reports => reports;

    /// <summary>Gets the planned effectiveness check date of a report.</summary>
    /// <param name="report">The report.</param>
    /// <returns>The date, when set.</returns>
    public static DateOnly? CheckDateOf(QmcEightDReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        return DateOnly.TryParseExact(Text(Read(report.Closure), CheckDateKey), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;
    }

    /// <summary>Fills the escape point from the root cause summary when none was written.</summary>
    /// <param name="report">The report.</param>
    public static void DefaultEscapePoint(QmcEightDReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var cause = Read(report.RootCause);
        if (string.IsNullOrWhiteSpace(Text(cause, EscapeKey)) && Text(cause, SummaryKey) is { } summary)
        {
            cause[EscapeKey] = summary;
            report.RootCause = cause.ToJsonString();
        }
    }

    /// <summary>Gets the root cause of a report as one text.</summary>
    /// <param name="report">The report.</param>
    /// <returns>The summary, else the answers of the why chain.</returns>
    public static string? RootCauseOf(QmcEightDReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var cause = Read(report.RootCause);
        var chain = cause["why_chain"] is JsonArray { Count: > 0 } whys ? string.Join(" > ", whys.Select(x => x?.ToString())) : null;
        return Text(cause, SummaryKey) is { Length: > 0 } summary ? summary : chain;
    }

    /// <summary>Writes the given content into a report.</summary>
    /// <param name="report">The report.</param>
    /// <param name="content">The content.</param>
    public static void Apply(QmcEightDReport report, QualityEightDContent content)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(content);
        report.Title = content.Title.Value ?? report.Title;
        ApplyTeam(report, content);
        if (content.ProblemDescription.HasValue)
        {
            report.Problem = EightDJson.Problem(content.ProblemDescription.Value ?? new Dictionary<string, string?>(StringComparer.Ordinal));
        }

        ApplyRootCause(report, content);
        report.CorrectiveNotes = content.ImplementationNotes.Or(report.CorrectiveNotes);
        report.ValidationNotes = content.ValidationNotes.Or(report.ValidationNotes);
        if (content.SystemicNotes.HasValue || content.EffectivenessCheckDate.HasValue)
        {
            var closure = Read(report.Closure);
            if (content.SystemicNotes.HasValue)
            {
                closure[SystemicKey] = content.SystemicNotes.Value;
            }

            if (content.EffectivenessCheckDate.HasValue)
            {
                closure[CheckDateKey] = content.EffectivenessCheckDate.Value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            report.Closure = closure.ToJsonString();
        }
    }

    /// <summary>Builds the answer of one report.</summary>
    /// <param name="report">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public Task<QualityEightDDto> DescribeAsync(QmcEightDReport report, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        return DescribeCoreAsync(report, cancellationToken);
    }

    private static QualityEightDActionDto Describe(QmcEightDAction action, DateOnly today) => new()
    {
        Id = action.Id,
        Kind = action.Type,
        Description = action.Description ?? action.Title,
        AssigneeId = action.AssigneeId,
        DueDate = action.TargetDate,
        Status = string.Equals(action.Status, QualityEightDVocabulary.Done, StringComparison.Ordinal) ? QualityEightDVocabulary.Completed : action.Status,
        CompletedAt = action.CompletedAt,
        IsOverdue = action.TargetDate < today && QmcVocabulary.PendingActionStatuses.Contains(action.Status, StringComparer.Ordinal),
        EvidenceNotes = action.EvidenceNotes,
    };

    private static JsonObject Read(string? json) => json is null ? [] : JsonNode.Parse(json)!.AsObject();

    private static string? Text(JsonObject data, string name) => data[name] is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    private static JsonElement Element(JsonNode? node) => JsonSerializer.SerializeToElement(node ?? new JsonObject());

    private static List<Guid> MembersOf(QmcEightDReport report) =>
        Read(report.Team)["members"] is JsonArray members
            ? [.. members.OfType<JsonObject>().Select(x => Guid.TryParse(Text(x, "user_id"), out var id) ? id : (Guid?)null).OfType<Guid>()]
            : [];

    private static List<QualityEightDFiveWhy> FiveWhysOf(JsonObject cause)
    {
        List<QualityEightDFiveWhy> chain = cause["why_chain"] is JsonArray whys
            ? [.. whys.Select(x => new QualityEightDFiveWhy(string.Empty, x?.ToString() ?? string.Empty))]
            : [];
        return cause[FiveWhysKey] is JsonArray rows
            ? [.. rows.OfType<JsonObject>().Select(x => new QualityEightDFiveWhy(Text(x, "why") ?? string.Empty, Text(x, "answer") ?? string.Empty))]
            : chain;
    }

    private static void ApplyTeam(QmcEightDReport report, QualityEightDContent content)
    {
        if (content.LeadOwnerId.HasValue)
        {
            report.LeaderId = content.LeadOwnerId.Value;
            report.Team = EightDJson.WithLeader(report.Team, report.LeaderId);
        }

        if (content.TeamMemberIds.HasValue)
        {
            var members = (content.TeamMemberIds.Value ?? []).Distinct().Select(x => new EightDTeamMember(x, Role: null));
            report.Team = EightDJson.Team(report.LeaderId, members);
        }
    }

    private static void ApplyRootCause(QmcEightDReport report, QualityEightDContent content)
    {
        if (!content.FiveWhys.HasValue && !content.Ishikawa.HasValue && !content.RootCauseSummary.HasValue && !content.EscapePoint.HasValue)
        {
            return;
        }

        var cause = Read(report.RootCause);
        if (content.FiveWhys.HasValue)
        {
            var rows = (content.FiveWhys.Value ?? []).Where(x => x.Why.Trim().Length > 0 || x.Answer.Trim().Length > 0).ToList();
            cause[FiveWhysKey] = new JsonArray([.. rows.Select(x => new JsonObject { ["why"] = x.Why, ["answer"] = x.Answer })]);
            cause["why_chain"] = new JsonArray([.. rows.Select(x => x.Answer.Trim()).Where(x => x.Length > 0).Select(x => JsonValue.Create(x))]);
        }

        if (content.Ishikawa.HasValue)
        {
            var causes = content.Ishikawa.Value ?? new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
            var all = QualityVocabulary.IshikawaCategories.ToDictionary(
                x => x,
                x => causes.GetValueOrDefault(x)?.Select(c => c.Trim()).Where(c => c.Length > 0).ToList() ?? [],
                StringComparer.Ordinal);
            cause["ishikawa"] = JsonSerializer.SerializeToNode(all);
        }

        if (content.RootCauseSummary.HasValue)
        {
            cause[SummaryKey] = content.RootCauseSummary.Value;
        }

        if (content.EscapePoint.HasValue)
        {
            cause[EscapeKey] = content.EscapePoint.Value;
        }

        report.RootCause = cause.ToJsonString();
    }

    private async Task<QualityEightDDto> DescribeCoreAsync(QmcEightDReport report, CancellationToken cancellationToken)
    {
        var today = await reports.Records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var actions = await reports.ActionsAsync(report.Id, cancellationToken).ConfigureAwait(false);
        var ncrs = await reports.LinkedAsync(report.Id, cancellationToken).ConfigureAwait(false);
        var cause = Read(report.RootCause);
        var closure = Read(report.Closure);
        return new QualityEightDDto
        {
            Id = report.Id,
            Number = report.Number,
            Title = report.Title,
            Status = QualityEightDVocabulary.StatusOf(report.Status),
            CurrentDiscipline = "d" + report.CurrentDiscipline.ToString(CultureInfo.InvariantCulture),
            LeadOwnerId = report.LeaderId,
            TeamMemberIds = MembersOf(report),
            ProblemDescription = Element(Read(report.Problem)),
            FiveWhys = FiveWhysOf(cause),
            Ishikawa = Element(cause["ishikawa"]?.DeepClone()),
            RootCauseSummary = Text(cause, SummaryKey),
            EscapePoint = Text(cause, EscapeKey),
            ImplementationNotes = report.CorrectiveNotes,
            ValidationNotes = report.ValidationNotes,
            SystemicNotes = Text(closure, SystemicKey),
            EffectivenessCheckDate = CheckDateOf(report),
            VerificationOutcome = string.Equals(report.EffectivenessResult, QualityVocabulary.Effective, StringComparison.Ordinal) ? QualityEightDVocabulary.Effective : "pending",
            VerificationNotes = report.EffectivenessNotes,
            SignedOffBy = Guid.TryParse(Text(closure, "signed_off_by"), out var signer) ? signer : null,
            SignedOffAt = DateTime.TryParse(Text(closure, "signed_off_at"), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var at) ? at : null,
            ClosedAt = report.ClosedAt,
            Ncrs = [.. ncrs.Select(x => new QualityEightDNcrDto(x.Id, x.Number, x.Title, x.Severity, x.Status))],
            Actions = [.. actions.Select(x => Describe(x, today))],
            CreatedAt = report.CreatedAt,
        };
    }
}
