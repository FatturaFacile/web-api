// <copyright file="AcademyProgressReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Academy.Learning;

/// <summary>
/// Reads the catalogue with the progress of one user of the tenant (Laravel "GetAcademyTrackProgressQuery").
/// </summary>
/// <param name="tracks">The tracks.</param>
/// <param name="missions">The missions.</param>
/// <param name="progress">The progress rows.</param>
/// <param name="certificates">The certificates.</param>
public sealed class AcademyProgressReader(
    IRepository<AcademyLearningTrack> tracks,
    IRepository<InteractiveMission> missions,
    IRepository<UserAcademyProgress> progress,
    IRepository<AcademyCertificate> certificates)
{
    /// <summary>Reads the progress.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="userId">The user.</param>
    /// <param name="locale">The content locale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The progress.</returns>
    public async Task<AcademyProgressDto> ReadAsync(Guid tenantId, Guid userId, string locale, CancellationToken cancellationToken)
    {
        var rows = (await progress.ListAsync(p => p.TenantId == tenantId && p.UserId == userId, cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.Id)
            .ToList();
        var byMission = rows.ToDictionary(p => p.MissionId);
        var issued = (await certificates.ListAsync(c => c.TenantId == tenantId && c.UserId == userId, cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.TrackId, c => c.CertificateCode);
        var byTrack = (await missions.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToLookup(m => m.TrackId);
        var catalogue = await tracks.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);

        var result = catalogue
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Code, StringComparer.Ordinal)
            .Select(t => ToTrack(t, [.. byTrack[t.Id].OrderBy(m => m.Sequence)], byMission, issued.GetValueOrDefault(t.Id), locale))
            .ToList();
        var badges = rows.Select(p => p.BadgeCode).OfType<string>().Where(b => b.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        return new AcademyProgressDto(rows.Sum(p => p.XpAwarded), badges, result);
    }

    private static AcademyTrackDto ToTrack(
        AcademyLearningTrack track,
        List<InteractiveMission> missions,
        Dictionary<Guid, UserAcademyProgress> progress,
        string? certificateCode,
        string locale)
    {
        var items = missions.ConvertAll(m => ToMission(m, progress.GetValueOrDefault(m.Id), locale));
        var completed = items.Count(m => string.Equals(m.Status, AcademyProgressStatuses.Completed, StringComparison.Ordinal));
        return new AcademyTrackDto(
            track.Id,
            track.Code,
            track.Difficulty,
            track.Text("title", locale),
            track.Text("description", locale),
            items.Count,
            completed,
            items.Count > 0 ? completed * 100 / items.Count : 0,
            missions.Sum(m => progress.GetValueOrDefault(m.Id)?.XpAwarded ?? 0),
            certificateCode,
            items);
    }

    private static AcademyMissionDto ToMission(InteractiveMission mission, UserAcademyProgress? row, string locale) => new(
        mission.Id,
        mission.Code,
        mission.Sequence,
        mission.Difficulty,
        mission.Text("title", locale),
        mission.Text("description", locale),
        mission.XpReward,
        mission.BadgeCode,
        mission.VerificationRuleJson.SandboxOnly,
        row?.Status ?? AcademyProgressStatuses.NotStarted,
        [.. mission.TourStepsJson.Select(s => new AcademyTourStepDto(s.Route, s.Selector, s.Placement, s.TextFor(locale)))]);
}
