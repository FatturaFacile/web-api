// <copyright file="SaveExportScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Analytics.Designer;
using FatturaFacile.Application.Analytics.Export;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Saves a schedule. Only reports the owner of the schedule owns can be scheduled.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="reports">The reports.</param>
/// <param name="access">The access rules.</param>
/// <param name="reportAccess">The report access rules.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="time">The clock.</param>
public sealed class SaveExportScheduleCommandHandler(
    IRepository<ExportSchedule> schedules,
    IRepository<DesignedReport> reports,
    ExportScheduleAccess access,
    DesignedReportAccess reportAccess,
    ExportScheduleMapper mapper,
    ISecretProtector protector,
    TimeProvider time)
    : IRequestHandler<SaveExportScheduleCommand, ExportScheduleOutcomeDto>
{
    /// <inheritdoc/>
    public Task<ExportScheduleOutcomeDto> Handle(SaveExportScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string DeliveryOf(Guid? folder, bool email)
    {
        var withDocuments = email ? ScheduleVocabulary.Both : ScheduleVocabulary.Documents;
        return folder is null ? ScheduleVocabulary.Email : withDocuments;
    }

    private static string Json<T>(IReadOnlyList<T> values) => JsonSerializer.Serialize(values);

    private static void ApplyDated(ExportSchedule schedule, ExportScheduleInput input)
    {
        schedule.Frequency = input.Frequency!;
        schedule.DayOfWeek = string.Equals(input.Frequency, ScheduleVocabulary.Weekly, StringComparison.Ordinal) ? input.DayOfWeek : null;
        schedule.DayOfMonth = string.Equals(input.Frequency, ScheduleVocabulary.Monthly, StringComparison.Ordinal) ? input.DayOfMonth : null;
        schedule.CronExpression = null;
        schedule.Format = input.Format ?? ExportFormats.Csv;
        schedule.Delivery = input.Delivery!;
        var mails = !string.Equals(input.Delivery, ScheduleVocabulary.Documents, StringComparison.Ordinal);
        schedule.RecipientsJson = Json(mails ? input.Recipients ?? [] : []);
        schedule.RecipientUserIdsJson = "[]";
        schedule.ExternalEmailsJson = "[]";
        schedule.ChannelsJson = JsonSerializer.Serialize(new ScheduleChannelsDto(mails, [], DmsFolderId: null, WebhookUrl: null));
        schedule.SftpProtected = null;
        schedule.WebhookSecretProtected = null;
    }

    private async Task<ExportScheduleOutcomeDto> HandleCoreAsync(SaveExportScheduleCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var schedule = request.Id is { } id
            ? await access.FindAsync(id, cancellationToken).ConfigureAwait(false)
            : new ExportSchedule { UserId = access.UserId };
        var activationOnly = SaveExportScheduleCommandValidator.IsActivationOnly(request);
        if (activationOnly && !string.Equals(schedule.Frequency, ScheduleVocabulary.Cron, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField("frequency", "The selected frequency is invalid.");
        }

        string? secret = null;
        if (!activationOnly)
        {
            await ApplyReportAsync(schedule, Guid.Parse(input.DesignedReportId!), cancellationToken).ConfigureAwait(false);
            schedule.Name = input.Name ?? (request.Id is null ? null : schedule.Name);
            schedule.Timezone = input.Timezone ?? ScheduleVocabulary.DefaultTimezone;
            schedule.Locale = input.Locale;
            if (input.IsCron)
            {
                secret = await ApplyCronAsync(schedule, input, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                ApplyDated(schedule, input);
            }
        }

        schedule.IsActive = input.IsActive ?? (request.Id is null || schedule.IsActive);
        ScheduleTimes.Plan(schedule, time.GetUtcNow().UtcDateTime);
        if (request.Id is null)
        {
            await schedules.AddAsync(schedule, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            schedules.Update(schedule);
        }

        return new ExportScheduleOutcomeDto(mapper.Map(schedule), secret);
    }

    private async Task ApplyReportAsync(ExportSchedule schedule, Guid reportId, CancellationToken cancellationToken)
    {
        if (schedule.DesignedReportId == reportId)
        {
            return;
        }

        var report = await reports.GetByIdAsync(reportId, cancellationToken).ConfigureAwait(false);
        if (report is null || report.UserId != schedule.UserId)
        {
            throw RequestValidationException.ForField("designed_report_id", "The selected designed report id is invalid.");
        }

        schedule.DesignedReportId = reportId;
    }

    private async Task<string?> ApplyCronAsync(ExportSchedule schedule, ExportScheduleInput input, CancellationToken cancellationToken)
    {
        var users = (input.RecipientUserIds ?? []).Select(Guid.Parse).Distinct().ToList();
        if (!await reportAccess.AreMembersAsync(users, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("recipient_user_ids", "The selected recipient user ids are invalid.");
        }

        var channels = input.Channels;
        var folder = channels?.DmsFolderId is { } text ? Guid.Parse(text) : (Guid?)null;
        var email = channels?.Email ?? (users.Count > 0 || input.ExternalEmails is { Count: > 0 });
        var previousUrl = JsonSerializer.Deserialize<ScheduleChannelsDto>(schedule.ChannelsJson.Length > 2 ? schedule.ChannelsJson : "null")?.WebhookUrl;

        schedule.Frequency = ScheduleVocabulary.Cron;
        schedule.DayOfWeek = null;
        schedule.DayOfMonth = null;
        schedule.CronExpression = input.CronExpression;
        schedule.Format = input.Format ?? ExportFormats.Xlsx;
        schedule.Delivery = DeliveryOf(folder, email);
        schedule.RecipientsJson = "[]";
        schedule.RecipientUserIdsJson = Json(users);
        schedule.ExternalEmailsJson = Json(input.ExternalEmails ?? []);
        schedule.ChannelsJson = JsonSerializer.Serialize(new ScheduleChannelsDto(email, channels?.TelegramChatIds ?? [], folder, channels?.WebhookUrl));
        ApplySftp(schedule, input);

        if (channels?.WebhookUrl is not { } url)
        {
            schedule.WebhookSecretProtected = null;
            return null;
        }

        if (schedule.WebhookSecretProtected is not null && string.Equals(url, previousUrl, StringComparison.Ordinal))
        {
            return null;
        }

        var secret = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
        schedule.WebhookSecretProtected = protector.Protect(secret);
        return secret;
    }

    private void ApplySftp(ExportSchedule schedule, ExportScheduleInput input)
    {
        if (!input.SftpProvided)
        {
            return;
        }

        if (input.Sftp is not { } sftp)
        {
            schedule.SftpProtected = null;
            return;
        }

        // Secrets left out are kept while the account stays the same.
        var stored = mapper.Sftp(schedule);
        var same = stored is not null
            && string.Equals(stored.Host, sftp.Host, StringComparison.OrdinalIgnoreCase)
            && string.Equals(stored.Username, sftp.Username, StringComparison.Ordinal);
        var settings = new ScheduleSftpSettings(
            sftp.Host!,
            sftp.Port ?? 22,
            sftp.Username!,
            sftp.Password ?? (same ? stored!.Password : null),
            sftp.PrivateKey ?? (same ? stored!.PrivateKey : null),
            sftp.Path ?? "/");
        schedule.SftpProtected = protector.Protect(JsonSerializer.Serialize(settings));
    }
}
