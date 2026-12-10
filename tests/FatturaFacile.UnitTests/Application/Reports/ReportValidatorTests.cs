// <copyright file="ReportValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Reports.Blacklist;
using FatturaFacile.Application.Reports.DailySummary;
using FatturaFacile.Application.Reports.Preferences;
using FatturaFacile.Application.Reports.TenantSettings;
using FatturaFacile.Domain.Reports;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Reports;

/// <summary>
/// The validation rules of the scheduled ERP report requests.
/// </summary>
public sealed class ReportValidatorTests
{
    private static readonly AddEmailBlacklistCommandValidator Blacklist = new();
    private static readonly UpdateNotificationPreferencesCommandValidator Preferences = new();
    private static readonly UpdateTenantReportSettingsCommandValidator Settings = new();
    private static readonly PreviewDailySummaryQueryValidator Preview = new();
    private static readonly ListReportAuditLogsQueryValidator AuditLogs = new();

    [Fact]
    public void Blacklist_AcceptsAValidEntry()
    {
        Assert.True(Blacklist.Validate(new AddEmailBlacklistCommand("a@b.test", EmailBlacklistReasons.Manual, "note")).IsValid);
        Assert.True(Blacklist.Validate(new AddEmailBlacklistCommand("a@b.test", EmailBlacklistReasons.Unsubscribed, null)).IsValid);
    }

    [Fact]
    public void Blacklist_RejectsMissingMalformedAndTooLongValues()
    {
        var empty = Blacklist.Validate(new AddEmailBlacklistCommand(null, null, null));
        var malformed = Blacklist.Validate(new AddEmailBlacklistCommand("not-an-address", "unknown", new string('n', EmailBlacklistEntry.NotesMaxLength + 1)));
        var tooLong = Blacklist.Validate(new AddEmailBlacklistCommand(new string('a', EmailBlacklistEntry.EmailMaxLength) + "@b.test", EmailBlacklistReasons.Manual, null));

        Assert.True(Has(empty, "Email") && Has(empty, "Reason"));
        Assert.True(Has(malformed, "Email") && Has(malformed, "Reason") && Has(malformed, "Notes"));
        Assert.True(Has(tooLong, "Email"));
    }

    [Fact]
    public void Preferences_AcceptsACompleteRequest()
    {
        Assert.True(Preferences.Validate(ValidPreferences()).IsValid);
        Assert.True(Preferences.Validate(ValidPreferences() with { Frequency = ReportFrequencies.CustomCron, CustomCron = "0 7 * * *" }).IsValid);
    }

    [Fact]
    public void Preferences_RejectsAnEmptyRequest()
    {
        var result = Preferences.Validate(new UpdateNotificationPreferencesCommand());

        foreach (var field in new[] { "Enabled", "Frequency", "SendTime", "Language", "IncludeDashboard", "IncludeBilling", "IncludeDeadlines", "IncludeCrm", "IncludeCalendar", "IncludeInventory", "IncludeSupport", "IncludeNews", "IncludeInsights" })
        {
            Assert.True(Has(result, field), field);
        }
    }

    [Fact]
    public void Preferences_RejectsValuesOutOfRange()
    {
        var result = Preferences.Validate(ValidPreferences() with
        {
            Frequency = "hourly",
            SendTime = "25:00",
            DayOfWeek = 7,
            DayOfMonth = 0,
            Language = "es-ES",
            CustomCron = new string('c', NotificationPreference.CustomCronMaxLength + 1),
        });

        foreach (var field in new[] { "Frequency", "SendTime", "DayOfWeek", "DayOfMonth", "Language", "CustomCron" })
        {
            Assert.True(Has(result, field), field);
        }
    }

    [Fact]
    public void Preferences_RequireTheCronExpressionOfTheCustomFrequency()
    {
        var missing = Preferences.Validate(ValidPreferences() with { Frequency = ReportFrequencies.CustomCron, CustomCron = null });

        Assert.True(Has(missing, "CustomCron"));
    }

    [Fact]
    public void Settings_AcceptsACompleteRequest()
    {
        Assert.True(Settings.Validate(ValidSettings()).IsValid);
        Assert.True(Settings.Validate(ValidSettings() with { SenderEmail = "reports@acme.test", RateLimitPerHour = 100000 }).IsValid);
    }

    [Fact]
    public void Settings_RejectsAnEmptyRequest()
    {
        var result = Settings.Validate(new UpdateTenantReportSettingsCommand());

        foreach (var field in new[] { "Timezone", "DefaultFrequency", "DefaultSendTime", "PrimaryColor", "SecondaryColor", "EnabledModules", "RateLimitPerHour" })
        {
            Assert.True(Has(result, field), field);
        }
    }

    [Fact]
    public void Settings_RejectsValuesOutOfRange()
    {
        var result = Settings.Validate(ValidSettings() with
        {
            Timezone = "Mars/Olympus",
            DefaultFrequency = "hourly",
            DefaultSendTime = "7am",
            SenderName = new string('n', 161),
            SenderEmail = "nope",
            LogoUrl = new string('u', 501),
            PrimaryColor = "red",
            SecondaryColor = "#12345",
            CustomHeaderHtml = new string('h', 5001),
            CustomFooterHtml = new string('f', 5001),
            EnabledModules = [ReportModules.Billing, "unknown"],
            RateLimitPerHour = 0,
        });

        foreach (var field in new[] { "Timezone", "DefaultFrequency", "DefaultSendTime", "SenderName", "SenderEmail", "LogoUrl", "PrimaryColor", "SecondaryColor", "CustomHeaderHtml", "CustomFooterHtml", "RateLimitPerHour" })
        {
            Assert.True(Has(result, field), field);
        }

        Assert.Contains(result.Errors, e => e.PropertyName.StartsWith("EnabledModules[", StringComparison.Ordinal));
        Assert.True(Has(Settings.Validate(ValidSettings() with { RateLimitPerHour = 100001 }), "RateLimitPerHour"));
        Assert.True(Has(Settings.Validate(ValidSettings() with { EnabledModules = [] }), "EnabledModules"));
    }

    [Fact]
    public void Preview_AcceptsNoValuesAndASupportedLanguage()
    {
        Assert.True(Preview.Validate(new PreviewDailySummaryQuery()).IsValid);
        Assert.True(Preview.Validate(new PreviewDailySummaryQuery { Language = "fr-CH", IncludeCrm = false }).IsValid);
        Assert.True(Has(Preview.Validate(new PreviewDailySummaryQuery { Language = "es" }), "Language"));
    }

    [Fact]
    public void AuditLogs_PagesStartAtOne()
    {
        Assert.True(AuditLogs.Validate(new ListReportAuditLogsQuery(1, 3)).IsValid);
        Assert.True(Has(AuditLogs.Validate(new ListReportAuditLogsQuery(0, 1)), "DeliveriesPage"));
        Assert.True(Has(AuditLogs.Validate(new ListReportAuditLogsQuery(1, -2)), "AuditPage"));
    }

    private static bool Has(ValidationResult result, string property) =>
        result.Errors.Exists(e => string.Equals(e.PropertyName, property, StringComparison.Ordinal));

    private static UpdateNotificationPreferencesCommand ValidPreferences() => new()
    {
        Enabled = true,
        Frequency = ReportFrequencies.Daily,
        SendTime = "07:00",
        DayOfWeek = 3,
        DayOfMonth = 28,
        Language = "it-CH",
        IncludeDashboard = true,
        IncludeBilling = true,
        IncludeDeadlines = false,
        IncludeCrm = true,
        IncludeCalendar = true,
        IncludeInventory = false,
        IncludeSupport = true,
        IncludeNews = false,
        IncludeInsights = true,
    };

    private static UpdateTenantReportSettingsCommand ValidSettings() => new()
    {
        Timezone = "Europe/Zurich",
        DefaultFrequency = ReportFrequencies.Daily,
        DefaultSendTime = "07:00",
        PrimaryColor = "#1890ff",
        SecondaryColor = "#001529",
        EnabledModules = [ReportModules.Billing, ReportModules.Crm],
        RateLimitPerHour = 1000,
    };
}
