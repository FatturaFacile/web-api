// <copyright file="SchedulePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Analytics.Schedules;
using FluentValidation;

namespace FatturaFacile.Api.Analytics;

/// <summary>Reads the bodies of the export schedules.</summary>
public static class SchedulePayload
{
    /// <summary>The command that saves a schedule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="id">The schedule to replace, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveExportScheduleCommand> SaveAsync(
        JsonElement body,
        Guid? id,
        IValidator<SaveExportScheduleCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var input = new ExportScheduleInput
        {
            DesignedReportId = reader.ReadString(body, "designed_report_id").Value,
            Name = reader.ReadString(body, "name").Value,
            Frequency = reader.ReadString(body, "frequency").Value,
            DayOfWeek = reader.ReadInt(body, "day_of_week").Value,
            DayOfMonth = reader.ReadInt(body, "day_of_month").Value,
            CronExpression = reader.ReadString(body, "cron_expression").Value,
            Timezone = reader.ReadString(body, "timezone").Value,
            Locale = reader.ReadString(body, "locale").Value,
            Format = reader.ReadString(body, "format").Value,
            Delivery = reader.ReadString(body, "delivery").Value,
            Recipients = reader.ReadStringList(body, "recipients").Value,
            RecipientUserIds = reader.ReadStringList(body, "recipient_user_ids").Value,
            ExternalEmails = reader.ReadStringList(body, "external_emails").Value,
            Channels = Channels(reader, body),
            Sftp = Sftp(reader, body),
            SftpProvided = body.ValueKind == JsonValueKind.Object && body.TryGetProperty("sftp", out _),
            IsActive = reader.ReadBoolean(body, "is_active").Value,
        };
        return reader.EnsureTypesAsync(new SaveExportScheduleCommand(id, input), validator, cancellationToken);
    }

    private static ScheduleChannelsInput? Channels(JsonFieldReader reader, JsonElement body) =>
        reader.ReadStructure(body, "delivery_channels").Value is { ValueKind: JsonValueKind.Object } channels
            ? new ScheduleChannelsInput(
                reader.ReadBoolean(channels, "email").Value,
                reader.ReadStringList(channels, "telegram_chat_ids").Value,
                reader.ReadString(channels, "dms_folder_id").Value,
                reader.ReadString(channels, "webhook_url").Value)
            : null;

    private static ScheduleSftpInput? Sftp(JsonFieldReader reader, JsonElement body) =>
        reader.ReadStructure(body, "sftp").Value is { ValueKind: JsonValueKind.Object } sftp
            ? new ScheduleSftpInput(
                reader.ReadString(sftp, "host").Value,
                reader.ReadInt(sftp, "port").Value,
                reader.ReadString(sftp, "username").Value,
                reader.ReadString(sftp, "password").Value,
                reader.ReadString(sftp, "private_key").Value,
                reader.ReadString(sftp, "path").Value)
            : null;
}
