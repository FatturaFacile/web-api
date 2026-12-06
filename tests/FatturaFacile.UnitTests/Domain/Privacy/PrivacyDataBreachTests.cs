// <copyright file="PrivacyDataBreachTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.UnitTests.Domain.Privacy;

public sealed class PrivacyDataBreachTests
{
    private static readonly DateTime Discovered = new(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_SetsA72HourDeadlineAndInvestigatingStatus()
    {
        var breach = Create();

        Assert.Equal("Leak", breach.Title);
        Assert.Equal(Discovered.AddHours(72), breach.NotificationDeadlineAt);
        Assert.Equal(PrivacyBreachStatuses.Investigating, breach.Status);
    }

    [Fact]
    public void AssignTenant_StoresTenant()
    {
        var breach = Create();
        var tenant = Guid.NewGuid();

        breach.AssignTenant(tenant);

        Assert.Equal(tenant, breach.TenantId);
    }

    [Fact]
    public void Report_StoresDetails()
    {
        var breach = Create();

        breach.Report("desc", 3, 2, ["email", "iban"], "none", "reset", Guid.NewGuid());

        Assert.Equal(3, breach.AffectedRecordsCount);
        Assert.Equal("desc", breach.Description);
    }

    [Fact]
    public void HoursRemaining_IsNullOnceNotifiedAndPositiveBefore()
    {
        var breach = Create(PrivacyBreachSeverities.High);

        Assert.Equal(60d, breach.HoursRemaining(Discovered.AddHours(12)));
        Assert.False(breach.IsNotificationOverdue(Discovered.AddHours(12)));
        Assert.True(breach.IsNotificationOverdue(Discovered.AddHours(80)));

        breach.NotifyAuthority(PrivacyRegulations.Nlpd, Discovered.AddHours(1), null);

        Assert.Null(breach.HoursRemaining(Discovered.AddHours(12)));
        Assert.False(breach.IsNotificationOverdue(Discovered.AddHours(80)));
    }

    [Fact]
    public void Contain_MovesToContainedAndRejectsRepeat()
    {
        var breach = Create();

        breach.Contain("isolated", Discovered.AddHours(2));

        Assert.Equal(PrivacyBreachStatuses.Contained, breach.Status);
        Assert.Equal("isolated", breach.MitigationMeasures);
        Assert.Throws<PrivacyWorkflowException>(() => breach.Contain(null, Discovered));
    }

    [Fact]
    public void NotifyAuthority_Nlpd_StampsFdpicTimestamp()
    {
        var breach = Create(PrivacyBreachSeverities.High);

        breach.NotifyAuthority(PrivacyRegulations.Nlpd, Discovered.AddHours(5), null);

        Assert.Equal(Discovered.AddHours(5), breach.FdpicNotifiedAt);
        Assert.Equal(PrivacyBreachStatuses.Notified, breach.Status);
    }

    [Fact]
    public void NotifyAuthority_Gdpr_StampsGdprTimestamp()
    {
        var breach = Create(PrivacyBreachSeverities.High);

        breach.NotifyAuthority(PrivacyRegulations.Gdpr, Discovered.AddHours(5), null);

        Assert.Equal(Discovered.AddHours(5), breach.GdprAuthorityNotifiedAt);
    }

    [Fact]
    public void NotifyAuthority_RejectsDuplicateEarlyAndLateWithoutReason()
    {
        var breach = Create(PrivacyBreachSeverities.High);

        Assert.Throws<PrivacyWorkflowException>(() => breach.NotifyAuthority(PrivacyRegulations.Nlpd, Discovered.AddHours(-1), null));
        Assert.Throws<PrivacyWorkflowException>(() => breach.NotifyAuthority(PrivacyRegulations.Nlpd, Discovered.AddHours(100), " "));

        breach.NotifyAuthority(PrivacyRegulations.Nlpd, Discovered.AddHours(100), "forensics");
        Assert.Equal("forensics", breach.DelayReason);
        Assert.Throws<PrivacyWorkflowException>(() => breach.NotifyAuthority(PrivacyRegulations.Nlpd, Discovered.AddHours(101), "again"));
    }

    [Fact]
    public void MarkNotificationNotRequired_ClearsTheFlagAndAllowsClosing()
    {
        var breach = Create(PrivacyBreachSeverities.High);
        Assert.True(breach.AwaitsAuthorityNotification);
        Assert.Throws<PrivacyWorkflowException>(() => breach.Close(Discovered));

        breach.MarkNotificationNotRequired("encrypted data");
        breach.NotifySubjects(Discovered.AddHours(3));
        breach.Close(Discovered.AddHours(4));

        Assert.Equal(PrivacyBreachStatuses.Closed, breach.Status);
        Assert.Equal(Discovered.AddHours(4), breach.ClosedAt);
        Assert.Throws<PrivacyWorkflowException>(() => breach.MarkNotificationNotRequired("x"));
    }

    [Fact]
    public void Close_RequiresSubjectNotificationWhenCritical()
    {
        var breach = Create(PrivacyBreachSeverities.Critical);
        breach.NotifyAuthority(PrivacyRegulations.Both, Discovered.AddHours(1), null);

        Assert.Throws<PrivacyWorkflowException>(() => breach.Close(Discovered.AddHours(2)));

        breach.NotifySubjects(Discovered.AddHours(2));
        breach.Close(Discovered.AddHours(3));

        Assert.Equal(PrivacyBreachStatuses.Closed, breach.Status);
        Assert.Throws<PrivacyWorkflowException>(() => breach.NotifySubjects(Discovered));
    }

    [Fact]
    public void Close_LowSeverityClosesDirectly()
    {
        var breach = Create(PrivacyBreachSeverities.Low);

        breach.Close(Discovered.AddHours(1));

        Assert.Equal(PrivacyBreachStatuses.Closed, breach.Status);
    }

    private static PrivacyDataBreach Create(string severity = PrivacyBreachSeverities.Medium) =>
        new(" Leak ", severity, Discovered);
}
