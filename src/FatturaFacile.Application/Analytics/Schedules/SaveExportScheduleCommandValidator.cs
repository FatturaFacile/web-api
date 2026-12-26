// <copyright file="SaveExportScheduleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Analytics.Export;
using FluentValidation;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The rules of a schedule. A request with a cron expression follows the cron rules, otherwise the dated ones.</summary>
public sealed partial class SaveExportScheduleCommandValidator : AbstractValidator<SaveExportScheduleCommand>
{
    private const int MaxRecipients = 50;

    private const int MaxChats = 20;

    private const string Invalid = "The selected {0} is invalid.";

    /// <summary>Initializes a new instance of the <see cref="SaveExportScheduleCommandValidator"/> class.</summary>
    public SaveExportScheduleCommandValidator()
    {
        _ = RuleFor(c => c.Input.DesignedReportId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(v => Guid.TryParse(v, out _))
            .OverridePropertyName("designed_report_id")
            .WithMessage("The designed report id field must be a valid UUID.");
        _ = RuleFor(c => c.Input.Name).MaximumLength(150).OverridePropertyName("name");
        _ = RuleFor(c => c.Input.Locale)
            .Must(v => v is null || ExportFormats.Locales.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("locale")
            .WithMessage(string.Format(System.Globalization.CultureInfo.InvariantCulture, Invalid, "locale"));
        _ = RuleFor(c => c.Input.Format)
            .Must(v => v is null || ExportFormats.All.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("format")
            .WithMessage(string.Format(System.Globalization.CultureInfo.InvariantCulture, Invalid, "format"));
        _ = RuleFor(c => c.Input.Timezone)
            .Must(v => v is null || ScheduleTimes.Zone(v) is not null)
            .OverridePropertyName("timezone")
            .WithMessage(string.Format(System.Globalization.CultureInfo.InvariantCulture, Invalid, "timezone"));
        _ = When(c => c.Input.IsCron, CronRules);
        _ = When(c => !c.Input.IsCron && !IsActivationOnly(c), DatedRules);
    }

    [GeneratedRegex(@"\A[^@\s,;<>]+@[^@\s,;<>]+\.[^@\s,;<>]+\z", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Address { get; }

    [GeneratedRegex(@"\A(-?[0-9]{3,20}|@[A-Za-z0-9_]{5,32})\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Chat { get; }

    /// <summary>Whether an update only switches a cron schedule on or off (the dated screen sends no expression).</summary>
    /// <param name="command">The command.</param>
    /// <returns>True when only the activation changes.</returns>
    public static bool IsActivationOnly(SaveExportScheduleCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        return command.Id is not null && !command.Input.IsCron && string.Equals(command.Input.Frequency, ScheduleVocabulary.Cron, StringComparison.Ordinal);
    }

    private static bool Addresses(IReadOnlyList<string>? values) =>
        values is null || (values.Count <= MaxRecipients && values.All(v => v is { Length: <= 254 } && Address.IsMatch(v)));

    private static bool Webhook(string? url) => url is null || IsWebhook(url);

    private static bool IsWebhook(string url) =>
        url.Length <= 500 && Uri.TryCreate(url, UriKind.Absolute, out var uri) && IsSecure(uri);

    private static bool IsSecure(Uri uri) =>
        string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) && uri.UserInfo.Length == 0;

    private static bool Mails(string? delivery) =>
        string.Equals(delivery, ScheduleVocabulary.Email, StringComparison.Ordinal)
        || string.Equals(delivery, ScheduleVocabulary.Both, StringComparison.Ordinal);

    private static bool HasChannel(ExportScheduleInput input)
    {
        var people = input.RecipientUserIds is { Count: > 0 } || input.ExternalEmails is { Count: > 0 };
        return people || input.Sftp is not null || (input.Channels is { } channels && Chosen(channels));
    }

    private static bool Chosen(ScheduleChannelsInput channels)
    {
        var chats = channels.TelegramChatIds is { Count: > 0 };
        var targets = channels.DmsFolderId is not null || channels.WebhookUrl is not null;
        return channels.Email == true || chats || targets;
    }

    private void DatedRules()
    {
        _ = RuleFor(c => c.Input.Frequency)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(v => ScheduleVocabulary.DatedFrequencies.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("frequency")
            .WithMessage("The selected frequency is invalid.");
        _ = RuleFor(c => c.Input.DayOfWeek)
            .Must(v => v is >= 1 and <= 7)
            .When(c => string.Equals(c.Input.Frequency, ScheduleVocabulary.Weekly, StringComparison.Ordinal), ApplyConditionTo.CurrentValidator)
            .OverridePropertyName("day_of_week")
            .WithMessage("The day of week field must be between 1 and 7.");
        _ = RuleFor(c => c.Input.DayOfMonth)
            .Must(v => v is >= 1 and <= 28)
            .When(c => string.Equals(c.Input.Frequency, ScheduleVocabulary.Monthly, StringComparison.Ordinal), ApplyConditionTo.CurrentValidator)
            .OverridePropertyName("day_of_month")
            .WithMessage("The day of month field must be between 1 and 28.");
        _ = RuleFor(c => c.Input.Delivery)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(v => ScheduleVocabulary.Deliveries.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("delivery")
            .WithMessage("The selected delivery is invalid.");
        _ = RuleFor(c => c.Input.Recipients)
            .Must(v => v is { Count: > 0 })
            .When(c => Mails(c.Input.Delivery), ApplyConditionTo.CurrentValidator)
            .OverridePropertyName("recipients")
            .WithMessage("The recipients field is required.")
            .Must(Addresses)
            .OverridePropertyName("recipients")
            .WithMessage("The recipients must be valid email addresses.");
    }

    private void CronRules()
    {
        _ = RuleFor(c => c.Input.CronExpression)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(100)
            .Must(v => CronSchedule.Parse(v) is not null)
            .OverridePropertyName("cron_expression")
            .WithMessage("The cron expression is not valid.");
        _ = RuleFor(c => c.Input.Timezone).NotEmpty().OverridePropertyName("timezone").WithMessage("The timezone field is required.");
        _ = RuleFor(c => c.Input)
            .Must(HasChannel)
            .OverridePropertyName("delivery_channels")
            .WithMessage("Choose at least one delivery channel.");
        _ = RuleFor(c => c.Input.ExternalEmails)
            .Must(Addresses)
            .OverridePropertyName("external_emails")
            .WithMessage("The external emails must be valid email addresses.");
        _ = RuleFor(c => c.Input.RecipientUserIds)
            .Must(v => v is null || (v.Count <= MaxRecipients && v.All(u => Guid.TryParse(u, out _))))
            .OverridePropertyName("recipient_user_ids")
            .WithMessage("The selected recipient user ids are invalid.");
        _ = RuleFor(c => c.Input.Channels!.TelegramChatIds)
            .Must(v => v is null || (v.Count <= MaxChats && v.All(x => x is not null && Chat.IsMatch(x))))
            .When(c => c.Input.Channels is not null)
            .OverridePropertyName("delivery_channels.telegram_chat_ids")
            .WithMessage("The selected Telegram chats are invalid.");
        _ = RuleFor(c => c.Input.Channels!.DmsFolderId)
            .Must(v => v is null || Guid.TryParse(v, out _))
            .When(c => c.Input.Channels is not null)
            .OverridePropertyName("delivery_channels.dms_folder_id")
            .WithMessage("The selected folder is invalid.");
        _ = RuleFor(c => c.Input.Channels!.WebhookUrl)
            .Must(Webhook)
            .When(c => c.Input.Channels is not null)
            .OverridePropertyName("delivery_channels.webhook_url")
            .WithMessage("The webhook URL must be an https address.");
        _ = When(c => c.Input.Sftp is not null, SftpRules);
    }

    private void SftpRules()
    {
        _ = RuleFor(c => c.Input.Sftp!.Host).NotEmpty().MaximumLength(255).OverridePropertyName("sftp.host");
        _ = RuleFor(c => c.Input.Sftp!.Username).NotEmpty().MaximumLength(100).OverridePropertyName("sftp.username");
        _ = RuleFor(c => c.Input.Sftp!.Port).InclusiveBetween(1, 65535).OverridePropertyName("sftp.port");
        _ = RuleFor(c => c.Input.Sftp!.Password).MaximumLength(200).OverridePropertyName("sftp.password");
        _ = RuleFor(c => c.Input.Sftp!.PrivateKey).MaximumLength(8000).OverridePropertyName("sftp.private_key");
        _ = RuleFor(c => c.Input.Sftp!.Path).MaximumLength(500).OverridePropertyName("sftp.path");
    }
}
