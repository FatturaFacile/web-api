// <copyright file="ExportScheduleValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Schedules;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class ExportScheduleValidatorTests
{
    private static readonly string Report = Guid.CreateVersion7().ToString("D");

    private readonly SaveExportScheduleCommandValidator _validator = new();

    [Fact]
    public void DatedSchedule_IsValid() => Assert.True(Validate(new ExportScheduleInput { DesignedReportId = Report, Frequency = "daily", Delivery = "documents" }).IsValid);

    [Theory]
    [InlineData("weekly", "documents", "day_of_week")]
    [InlineData("monthly", "documents", "day_of_month")]
    [InlineData("yearly", "documents", "frequency")]
    [InlineData("daily", "fax", "delivery")]
    [InlineData("daily", "email", "recipients")]
    public void DatedSchedule_RefusesMissingFields(string frequency, string delivery, string field)
    {
        var result = Validate(new ExportScheduleInput { DesignedReportId = Report, Frequency = frequency, Delivery = delivery });

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, field, StringComparison.Ordinal));
    }

    [Fact]
    public void CronSchedule_ReportsEveryInvalidField()
    {
        var result = Validate(new ExportScheduleInput
        {
            DesignedReportId = "x",
            CronExpression = "bad",
            Locale = "xx",
            Format = "exe",
            ExternalEmails = ["no"],
            RecipientUserIds = ["no"],
            Channels = new ScheduleChannelsInput(Email: true, ["bad chat"], "no", "http://insecure.example"),
            Sftp = new ScheduleSftpInput(null, 0, null, null, null, null),
        });

        var fields = result.Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        string[] expected =
        [
            "designed_report_id", "cron_expression", "timezone", "locale", "format", "external_emails", "recipient_user_ids",
            "delivery_channels.telegram_chat_ids", "delivery_channels.dms_folder_id", "delivery_channels.webhook_url", "sftp.host", "sftp.username", "sftp.port",
        ];
        Assert.Subset(fields, expected.ToHashSet(StringComparer.Ordinal));
    }

    [Fact]
    public void CronSchedule_NeedsAChannel()
    {
        var result = Validate(new ExportScheduleInput { DesignedReportId = Report, CronExpression = "0 7 * * *", Timezone = "UTC" });

        Assert.Equal("delivery_channels", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void ActivationOfACronSchedule_SkipsTheDatedRules()
    {
        var command = new SaveExportScheduleCommand(Guid.CreateVersion7(), new ExportScheduleInput { DesignedReportId = Report, Frequency = "cron" });

        Assert.True(SaveExportScheduleCommandValidator.IsActivationOnly(command));
        Assert.True(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void PreviewAndLogFilters_AreValidated()
    {
        Assert.False(new PreviewCronQueryValidator().Validate(new PreviewCronQuery("x", "Nowhere/Town")).IsValid);
        Assert.True(new PreviewCronQueryValidator().Validate(new PreviewCronQuery("0 7 * * *", null)).IsValid);
        Assert.Equal(2, new ListExportRunsQueryValidator().Validate(new ListExportRunsQuery("a", "b")).Errors.Count);
    }

    private FluentValidation.Results.ValidationResult Validate(ExportScheduleInput input) =>
        _validator.Validate(new SaveExportScheduleCommand(Id: null, input));
}
