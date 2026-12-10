// <copyright file="ReportsDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Reports;

namespace FatturaFacile.UnitTests.Domain.Reports;

/// <summary>
/// The scheduled ERP report entities and their rules.
/// </summary>
public sealed class ReportsDomainTests
{
    [Fact]
    public void BlacklistEntry_StoresTheAddressTrimmedAndInLowerCase()
    {
        var entry = new EmailBlacklistEntry("  Mario.Rossi@Example.COM ", EmailBlacklistReasons.Manual);

        Assert.Equal("mario.rossi@example.com", entry.Email);
        Assert.Null(entry.TenantId);
        entry.AssignTenant(Guid.NewGuid());
        Assert.NotNull(entry.TenantId);
    }

    [Fact]
    public void BlacklistEntry_Revise_ReplacesTheReasonAndTheNote()
    {
        var entry = new EmailBlacklistEntry("a@b.test", EmailBlacklistReasons.Manual);

        entry.Revise(EmailBlacklistReasons.HardBounce, "  bounced twice ");
        Assert.Equal(EmailBlacklistReasons.HardBounce, entry.Reason);
        Assert.Equal("bounced twice", entry.Notes);

        entry.Revise(EmailBlacklistReasons.Manual, "   ");
        Assert.Null(entry.Notes);
    }

    [Fact]
    public void BlacklistEntry_RejectsABlankAddressAndATooLongNote()
    {
        _ = Assert.Throws<ArgumentException>(() => new EmailBlacklistEntry("  ", EmailBlacklistReasons.Manual));
        _ = Assert.Throws<ArgumentException>(() => EmailBlacklistEntry.Normalize(null));
        var entry = new EmailBlacklistEntry("a@b.test", EmailBlacklistReasons.Manual);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => entry.Revise(EmailBlacklistReasons.Manual, new string('n', EmailBlacklistEntry.NotesMaxLength + 1)));
    }

    [Fact]
    public void Preference_StartsWithTheDefaults()
    {
        var user = Guid.NewGuid();

        var preference = new NotificationPreference(user);

        Assert.Equal(user, preference.UserId);
        Assert.True(preference.Enabled);
        Assert.Equal(ReportFrequencies.Daily, preference.Frequency);
        Assert.Equal("07:00", preference.SendTime);
        Assert.Equal(ReportLanguages.ItalianSwiss, preference.Language);
        Assert.Equal(ReportModules.All, preference.SelectedModules());
        Assert.Null(preference.LastSentAt);
    }

    [Fact]
    public void Preference_Apply_ReplacesTheChoices_AndTheSelectedSectionsFollowTheFlags()
    {
        var preference = new NotificationPreference(Guid.NewGuid());

        preference.Apply(new NotificationPreferenceSettings
        {
            Frequency = ReportFrequencies.Weekly,
            CustomCron = " 0 7 * * 1 ",
            SendTime = "09:30",
            DayOfWeek = 1,
            DayOfMonth = 15,
            Language = "de-CH",
            IncludeDashboard = false,
            IncludeBilling = true,
            IncludeDeadlines = false,
            IncludeCrm = true,
            IncludeCalendar = false,
            IncludeInventory = true,
            IncludeSupport = false,
            IncludeNews = true,
            IncludeInsights = false,
        });

        Assert.Equal(ReportFrequencies.Weekly, preference.Frequency);
        Assert.Equal("0 7 * * 1", preference.CustomCron);
        Assert.Equal("09:30", preference.SendTime);
        Assert.Equal(1, preference.DayOfWeek);
        Assert.Equal(15, preference.DayOfMonth);
        Assert.Equal("de-CH", preference.Language);
        Assert.Equal([ReportModules.Billing, ReportModules.Crm, ReportModules.Inventory, ReportModules.News], preference.SelectedModules());
    }

    [Fact]
    public void Preference_Unsubscribe_SwitchesTheReportOff_AndEnablingItAgainClearsTheMark()
    {
        var preference = new NotificationPreference(Guid.NewGuid());
        var at = new DateTime(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc);

        preference.Unsubscribe(at);
        Assert.False(preference.Enabled);
        Assert.Equal(at, preference.UnsubscribedAt);

        preference.Apply(new NotificationPreferenceSettings { Enabled = false });
        Assert.Equal(at, preference.UnsubscribedAt);

        preference.Apply(new NotificationPreferenceSettings { Enabled = true });
        Assert.True(preference.Enabled);
        Assert.Null(preference.UnsubscribedAt);
    }

    [Fact]
    public void Preference_Apply_RejectsNothingButNull()
    {
        var preference = new NotificationPreference(Guid.NewGuid());

        _ = Assert.Throws<ArgumentNullException>(() => preference.Apply(null!));
    }

    [Fact]
    public void Settings_WithoutAChosenSection_EnableEverySection()
    {
        var settings = new TenantReportSetting();

        Assert.Equal(ReportModules.All, settings.EffectiveEnabledModules());
        Assert.True(settings.IsModuleEnabled(ReportModules.Insights));
        Assert.Empty(settings.EnabledModules);
        Assert.Equal("Europe/Zurich", settings.Timezone);
        Assert.Equal(TenantReportSetting.DefaultPrimaryColor, settings.PrimaryColor);
        Assert.Equal(TenantReportSetting.DefaultRateLimitPerHour, settings.RateLimitPerHour);
    }

    [Fact]
    public void Settings_Apply_KeepsTheChosenSectionsInReportOrder_WithoutDuplicates()
    {
        var settings = new TenantReportSetting();

        settings.Apply(new TenantReportSettingValues
        {
            Timezone = "Europe/Rome",
            DefaultFrequency = ReportFrequencies.Monthly,
            DefaultSendTime = "06:15",
            SenderName = " Acme ",
            SenderEmail = "reports@acme.test",
            LogoUrl = "https://acme.test/logo.png",
            PrimaryColor = "#112233",
            SecondaryColor = "#445566",
            CustomHeaderHtml = "<b>Hi</b>",
            CustomFooterHtml = " ",
            EnabledModules = [ReportModules.News, ReportModules.Billing, ReportModules.News],
            RateLimitPerHour = 25,
        });

        Assert.Equal([ReportModules.Billing, ReportModules.News], settings.EffectiveEnabledModules());
        Assert.Equal([ReportModules.News, ReportModules.Billing], settings.EnabledModules);
        Assert.True(settings.IsModuleEnabled(ReportModules.Billing));
        Assert.False(settings.IsModuleEnabled(ReportModules.Crm));
        Assert.Equal("Acme", settings.SenderName);
        Assert.Null(settings.CustomFooterHtml);
        Assert.Equal("Europe/Rome", settings.Timezone);
        Assert.Equal(25, settings.RateLimitPerHour);
    }

    [Fact]
    public void Settings_Apply_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => new TenantReportSetting().Apply(null!));

    [Fact]
    public void Delivery_Open_CountsAndMarksTheDeliveryOpened()
    {
        var delivery = NewDelivery();
        var first = new DateTime(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc);

        delivery.RecordOpen(first);
        delivery.RecordOpen(first.AddMinutes(5));

        Assert.Equal(2, delivery.OpenCount);
        Assert.Equal(first, delivery.OpenedAt);
        Assert.Equal(ReportDeliveryStatuses.Opened, delivery.Status);
    }

    [Fact]
    public void Delivery_Click_MarksTheDeliveryClicked_AndALaterOpenDoesNotUndoIt()
    {
        var delivery = NewDelivery();
        var first = new DateTime(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc);

        delivery.RecordClick(first);
        delivery.RecordClick(first.AddMinutes(1));
        delivery.RecordOpen(first.AddMinutes(2));

        Assert.Equal(2, delivery.ClickCount);
        Assert.Equal(first, delivery.ClickedAt);
        Assert.Equal(1, delivery.OpenCount);
        Assert.Equal(ReportDeliveryStatuses.Clicked, delivery.Status);
    }

    [Fact]
    public void Delivery_StartsQueued()
    {
        var delivery = NewDelivery();

        Assert.Equal(ReportDeliveryStatuses.Queued, delivery.Status);
        Assert.True(delivery.IsTest);
        Assert.Equal(0, delivery.OpenCount);
        Assert.Null(delivery.SentAt);
        delivery.AssignTenant(Guid.NewGuid());
        Assert.NotNull(delivery.TenantId);
    }

    [Fact]
    public void AuditLog_RequiresAnEventType()
    {
        var log = new ScheduledReportAuditLog(ReportAuditEvents.ReportQueued, DateTime.UtcNow);

        Assert.Equal(ReportAuditEvents.ReportQueued, log.EventType);
        log.AssignTenant(Guid.NewGuid());
        Assert.NotNull(log.TenantId);
        _ = Assert.Throws<ArgumentException>(() => new ScheduledReportAuditLog(" ", DateTime.UtcNow));
    }

    [Theory]
    [InlineData("IT", "it-IT", "Europe/Rome")]
    [InlineData("it", "it-IT", "Europe/Rome")]
    [InlineData("CH", "it-CH", "Europe/Zurich")]
    [InlineData(null, "it-CH", "Europe/Zurich")]
    public void Languages_FollowTheCountryOfTheCompany(string? country, string language, string zone)
    {
        Assert.Equal(language, ReportLanguages.DefaultFor(country));
        Assert.Equal(zone, ReportLanguages.DefaultTimeZoneFor(country));
    }

    private static ScheduledReportDelivery NewDelivery() =>
        new(Guid.NewGuid(), Guid.NewGuid(), "a@b.test", ReportFrequencies.Daily, "test-2026-03-01-08-00-00", "it-CH", isTest: true)
        {
            QueuedAt = DateTime.UtcNow,
        };
}
