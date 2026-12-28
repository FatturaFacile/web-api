// <copyright file="ExportScheduleMapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Analytics;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Maps schedules, leaving the secrets out.</summary>
/// <param name="mapper">The mapper.</param>
/// <param name="protector">The secret protector.</param>
public sealed class ExportScheduleMapper(IMapper mapper, ISecretProtector protector)
{
    /// <summary>The schedule as the caller sees it.</summary>
    /// <param name="schedule">The schedule.</param>
    /// <returns>The DTO.</returns>
    public ExportScheduleDto Map(ExportSchedule schedule)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        var sftp = Sftp(schedule);
        return mapper.Map<ExportScheduleDto>(schedule) with
        {
            Sftp = sftp is null
                ? null
                : new ScheduleSftpDto(sftp.Host, sftp.Port, sftp.Username, sftp.Path, !string.IsNullOrEmpty(sftp.Password) || !string.IsNullOrEmpty(sftp.PrivateKey)),
        };
    }

    /// <summary>The stored SFTP settings.</summary>
    /// <param name="schedule">The schedule.</param>
    /// <returns>The settings, or null.</returns>
    public ScheduleSftpSettings? Sftp(ExportSchedule schedule)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        return schedule.SftpProtected is null
            ? null
            : JsonSerializer.Deserialize<ScheduleSftpSettings>(protector.Unprotect(schedule.SftpProtected));
    }
}
