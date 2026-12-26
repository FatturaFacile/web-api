// <copyright file="ScheduleExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Analytics.Designer;
using FatturaFacile.Application.Analytics.Export;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>
/// Runs a schedule with the permissions of its owner: builds the file, keeps it, delivers it on every channel and records
/// the outcome on the run and on the schedule.
/// </summary>
/// <param name="schedules">The schedules.</param>
/// <param name="runs">The runs.</param>
/// <param name="users">The user directory.</param>
/// <param name="actingUser">The impersonation of the owner.</param>
/// <param name="access">The report access rules.</param>
/// <param name="planner">The planner.</param>
/// <param name="exporter">The exporter.</param>
/// <param name="mapper">The schedule mapper.</param>
/// <param name="links">The download links.</param>
/// <param name="files">The file store.</param>
/// <param name="gateway">The delivery gateway.</param>
/// <param name="documents">The documents writer.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
/// <param name="logger">The logger.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one executor, injected.")]
public sealed partial class ScheduleExecutor(
    IRepository<ExportSchedule> schedules,
    IRepository<ExportRun> runs,
    IUserDirectory users,
    IActingUser actingUser,
    DesignedReportAccess access,
    ReportPlanner planner,
    ReportExporter exporter,
    ExportScheduleMapper mapper,
    ExportDownloadLinks links,
    IReportFileStore files,
    IReportDeliveryGateway gateway,
    DmsDocumentWriter documents,
    ISecretProtector protector,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    TimeProvider time,
    ILogger<ScheduleExecutor> logger)
{
    private const int MaxError = 1000;

    /// <summary>Runs a schedule.</summary>
    /// <param name="schedule">The schedule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The schedule after the run.</returns>
    public Task<ExportSchedule> ExecuteAsync(ExportSchedule schedule, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        return ExecuteCoreAsync(schedule, cancellationToken);
    }

    [LoggerMessage(EventId = 6310, Level = LogLevel.Error, Message = "Export schedule {ScheduleId} failed on {Step}")]
    private static partial void LogFailed(ILogger logger, Exception exception, Guid scheduleId, string step);

    private static string Reason(Exception exception) =>
        exception is DomainException or Application.Exceptions.RequestValidationException or NotSupportedException
            ? exception.Message
            : "The export failed.";

    private async Task<ExportSchedule> ExecuteCoreAsync(ExportSchedule schedule, CancellationToken cancellationToken)
    {
        var scheduleId = schedule.Id;
        var started = time.GetTimestamp();
        var run = new ExportRun
        {
            UserId = schedule.UserId,
            DesignedReportId = schedule.DesignedReportId,
            ScheduleId = scheduleId,
            Format = schedule.Format,
            Locale = schedule.Locale,
            Status = ScheduleVocabulary.Running,
        };
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var errors = new List<string>();
        var outcome = new ExportRun();
        using (actingUser.ActAs(schedule.UserId))
        {
            await ProduceAsync(schedule, run.Id, outcome, errors, cancellationToken).ConfigureAwait(false);
        }

        // A failed delivery may have discarded the tracked changes, so both rows are read again.
        var stored = await runs.GetByIdAsync(run.Id, cancellationToken).ConfigureAwait(false) ?? run;
        var current = await schedules.GetByIdAsync(scheduleId, cancellationToken).ConfigureAwait(false) ?? schedule;
        var error = errors.Count == 0 ? null : string.Join(' ', errors.Distinct(StringComparer.Ordinal));
        error = error is { Length: > MaxError } ? error[..MaxError] : error;

        stored.Dataset = outcome.Dataset;
        stored.FileName = outcome.FileName;
        stored.StoragePath = outcome.StoragePath;
        stored.RowCount = outcome.RowCount;
        stored.Truncated = outcome.Truncated;
        stored.SizeBytes = outcome.SizeBytes;
        stored.DurationMs = (int)time.GetElapsedTime(started).TotalMilliseconds;
        stored.ErrorMessage = error;
        stored.Status = error is null ? ScheduleVocabulary.Completed : ScheduleVocabulary.Failed;
        current.LastRunAt = time.GetUtcNow().UtcDateTime;
        current.LastStatus = error is null ? ScheduleVocabulary.Ok : ScheduleVocabulary.Failed;
        current.LastError = error;
        runs.Update(stored);
        schedules.Update(current);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return current;
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Every failure is recorded on the run and logged.")]
    private async Task ProduceAsync(ExportSchedule schedule, Guid runId, ExportRun outcome, List<string> errors, CancellationToken cancellationToken)
    {
        var tenantId = tenants.TenantId ?? Guid.Empty;
        string reportName;
        AnalyticsExport export;
        try
        {
            if (!await access.AreMembersAsync([schedule.UserId], cancellationToken).ConfigureAwait(false))
            {
                errors.Add("The owner of the schedule is no longer a member of the company.");
                return;
            }

            var report = await access.FindAsync(schedule.DesignedReportId, cancellationToken).ConfigureAwait(false);
            reportName = report.Name;
            outcome.Dataset = report.Dataset;
            var plan = await planner.BuildAsync(StoredReport.Document(report), string.Empty, requirePivot: false, cancellationToken).ConfigureAwait(false);
            export = await exporter
                .ExportAsync(new ExportRequest(plan, report.Name, report.Id, schedule.Format, schedule.Locale), cancellationToken)
                .ConfigureAwait(false);
            var path = $"{tenantId:N}/{runId:N}{Path.GetExtension(export.FileName)}";
            await files.SaveAsync(path, export.Content, cancellationToken).ConfigureAwait(false);
            outcome.FileName = export.FileName;
            outcome.StoragePath = path;
            outcome.RowCount = export.RowCount;
            outcome.Truncated = export.Truncated;
            outcome.SizeBytes = export.Content.Length;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, schedule.Id, "export");
            unitOfWork.DiscardChanges();
            errors.Add(Reason(exception));
            return;
        }

        var scheduleId = schedule.Id;
        var path2 = links.Create(tenantId, runId);
        foreach (var delivery in await DeliveriesAsync(schedule, reportName, export, path2, cancellationToken).ConfigureAwait(false))
        {
            try
            {
                if (string.Equals(delivery.Channel, DeliveryChannel.Documents, StringComparison.Ordinal))
                {
                    await StoreDocumentAsync(delivery, cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    await gateway.SendAsync(delivery, cancellationToken).ConfigureAwait(false);
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                LogFailed(logger, exception, scheduleId, delivery.Channel);
                unitOfWork.DiscardChanges();
                errors.Add($"{delivery.Channel}: {Reason(exception)}");
            }
        }
    }

    private async Task<List<ReportDelivery>> DeliveriesAsync(
        ExportSchedule schedule,
        string reportName,
        AnalyticsExport export,
        string downloadPath,
        CancellationToken cancellationToken)
    {
        var channels = mapper.Map(schedule).DeliveryChannels;
        var result = new List<ReportDelivery>();

        ReportDelivery To(string channel, IReadOnlyList<string> recipients) =>
            new(channel, reportName, export.FileName, export.Content, downloadPath, schedule.Locale, recipients);

        if (channels.Email)
        {
            var ids = JsonSerializer.Deserialize<Guid[]>(schedule.RecipientUserIdsJson) ?? [];
            List<string> addresses =
            [
                .. await AddressesAsync(ids, cancellationToken).ConfigureAwait(false),
                .. JsonSerializer.Deserialize<string[]>(schedule.RecipientsJson) ?? [],
                .. JsonSerializer.Deserialize<string[]>(schedule.ExternalEmailsJson) ?? [],
            ];

            // Without any address the schedule mails its owner.
            if (addresses.Count == 0)
            {
                addresses = await AddressesAsync([schedule.UserId], cancellationToken).ConfigureAwait(false);
            }

            result.Add(To(DeliveryChannel.Email, [.. addresses.Distinct(StringComparer.OrdinalIgnoreCase)]));
        }

        if (channels.TelegramChatIds.Count > 0)
        {
            result.Add(To(DeliveryChannel.Telegram, channels.TelegramChatIds));
        }

        if (channels.WebhookUrl is { } url)
        {
            var secret = schedule.WebhookSecretProtected is { } value ? protector.Unprotect(value) : null;
            result.Add(To(DeliveryChannel.Webhook, [url]) with { Secret = secret });
        }

        if (mapper.Sftp(schedule) is { } sftp)
        {
            result.Add(To(DeliveryChannel.Sftp, [sftp.Host]) with { Sftp = sftp });
        }

        if (!string.Equals(schedule.Delivery, ScheduleVocabulary.Email, StringComparison.Ordinal))
        {
            result.Add(To(DeliveryChannel.Documents, channels.DmsFolderId is { } folder ? [folder.ToString("D")] : []));
        }

        return result;
    }

    private async Task<List<string>> AddressesAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken)
    {
        var result = new List<string>(ids.Count);
        foreach (var id in ids)
        {
            if (await users.FindAsync(id, cancellationToken).ConfigureAwait(false) is { Email: { Length: > 0 } email })
            {
                result.Add(email);
            }
        }

        return result;
    }

    private async Task StoreDocumentAsync(ReportDelivery delivery, CancellationToken cancellationToken)
    {
        var upload = new DmsUpload(delivery.FileName, delivery.Content);
        var contentType = DmsFileRules.ContentTypeOf(upload, DmsFileRules.Library)
            ?? throw new NotSupportedException("The documents module does not accept this file format.");
        _ = await documents.CreateAsync(
            new DmsNewDocument(
                delivery.ReportName,
                DocumentType: null,
                delivery.Recipients.Count > 0 ? Guid.Parse(delivery.Recipients[0]) : null,
                IsConfidential: null,
                AllowDuplicate: true,
                upload,
                contentType,
                new DmsVersionInfo(Comment: null, DmsSources.Web),
                DmsAudit.Created),
            cancellationToken).ConfigureAwait(false);
    }
}
