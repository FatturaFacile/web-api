// <copyright file="PrivacyRegistersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.UnitTests.Domain.Privacy;

public sealed class PrivacyRegistersTests
{
    private static readonly DateTime Now = new(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void RetentionPolicy_ConfiguresDaysAndAnonymiseAction()
    {
        var policy = new PrivacyRetentionPolicy(" contacts ");

        policy.Configure(90, false, " basis ");
        policy.MarkRun(Now);
        policy.AssignTenant(Guid.NewGuid());

        Assert.Equal("contacts", policy.EntryKey);
        Assert.Equal(90, policy.RetentionDays);
        Assert.False(policy.IsActive);
        Assert.Equal("basis", policy.LegalBasisNote);
        Assert.Equal(PrivacyRetentionPolicy.ActionAnonymise, policy.Action);
        Assert.Equal(Now, policy.LastRunAt);
        Assert.NotNull(policy.TenantId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(36501)]
    public void RetentionPolicy_RejectsOutOfRangeDays(int days)
    {
        var policy = new PrivacyRetentionPolicy("contacts");

        Assert.Throws<PrivacyWorkflowException>(() => policy.Configure(days, true, null));
    }

    [Theory]
    [InlineData("CH", true, PrivacyAdequateCountries.AdequacyDecision)]
    [InlineData(" it ", true, PrivacyAdequateCountries.AdequacyDecision)]
    [InlineData("US", false, PrivacyAdequateCountries.StandardContractualClauses)]
    public void Subprocessor_DerivesAdequacyAndDefaultSafeguard(string country, bool adequate, string safeguard)
    {
        var subprocessor = new PrivacySubprocessor(" Cloud ", " Hosting ", country);

        subprocessor.Describe(null, new DateOnly(2026, 1, 1), true);
        subprocessor.AssignTenant(Guid.NewGuid());

        Assert.Equal("Cloud", subprocessor.Name);
        Assert.Equal(adequate, subprocessor.IsAdequateCountryNlpd);
        Assert.Equal(safeguard, subprocessor.SafeguardMechanism);
        Assert.Equal(new DateOnly(2026, 1, 1), subprocessor.DpaSignedAt);
        Assert.NotNull(subprocessor.TenantId);
    }

    [Fact]
    public void Subprocessor_KeepsAnExplicitSafeguardAndCanBeDeactivated()
    {
        var subprocessor = new PrivacySubprocessor("Cloud", "Hosting", "US");

        subprocessor.Describe(" bcr ", null, false);

        Assert.Equal("bcr", subprocessor.SafeguardMechanism);
        Assert.False(subprocessor.IsActive);
    }

    [Fact]
    public void AdequateCountries_RecognisesMembersOnly()
    {
        Assert.True(PrivacyAdequateCountries.IsAdequate("CH"));
        Assert.False(PrivacyAdequateCountries.IsAdequate("US"));
        Assert.Contains("JP", PrivacyAdequateCountries.Codes);
    }

    [Fact]
    public void ProcessingActivity_DescribesTheRegisterEntry()
    {
        var activity = new PrivacyProcessingActivity(" Billing ", "Invoice customers", "contract", "10 years");

        activity.Describe(["email"], ["customers"], ["accountant"], ["US"], " scc ", " tls ", null);
        activity.AssignTenant(Guid.NewGuid());

        Assert.Equal("Billing", activity.Title);
        Assert.Equal(["email"], activity.DataCategories);
        Assert.Equal(["accountant"], activity.Recipients);
        Assert.Equal(["US"], activity.CrossBorderCountries);
        Assert.Equal("scc", activity.TransferSafeguards);
        Assert.Equal("tls", activity.SecurityMeasures);
        Assert.Equal(PrivacyProcessingActivity.StatusActive, activity.Status);
        Assert.Equal(1, activity.Version);
        Assert.NotNull(activity.TenantId);
    }

    [Fact]
    public void ProcessingActivity_AcceptsNullOptionalsAndExplicitStatus()
    {
        var activity = new PrivacyProcessingActivity("Billing", "Purpose", "contract", "10 years");

        activity.Describe([], [], null, null, null, null, PrivacyProcessingActivity.StatusArchived);

        Assert.Null(activity.Recipients);
        Assert.Null(activity.CrossBorderCountries);
        Assert.Equal(PrivacyProcessingActivity.StatusArchived, activity.Status);
        Assert.Throws<ArgumentNullException>(() => activity.Describe(null!, [], null, null, null, null, null));
        Assert.Throws<ArgumentNullException>(() => activity.Describe([], null!, null, null, null, null, null));
    }

    [Fact]
    public void RetentionRun_RecordsTheOutcome()
    {
        var run = new PrivacyRetentionRun("contacts", true, Now);
        using var details = JsonDocument.Parse("{}");
        var policy = Guid.NewGuid();

        run.Finish(policy, 4, 3, PrivacyRetentionRunStatuses.Completed, Now.AddMinutes(1), details.RootElement.Clone(), Guid.NewGuid());
        run.AssignTenant(Guid.NewGuid());

        Assert.Equal(policy, run.PolicyId);
        Assert.Equal(4, run.MatchedCount);
        Assert.Equal(3, run.ProcessedCount);
        Assert.Equal(Now.AddMinutes(1), run.FinishedAt);
        Assert.NotNull(run.Details);
        Assert.NotNull(run.TenantId);
    }

    [Fact]
    public void SensitiveAccessLog_AttributesTheActor()
    {
        var log = new PrivacySensitiveAccessLog("contact", "42", "personal", "export", Now);
        var user = Guid.NewGuid();

        log.AttributeTo(user, "10.0.0.1");
        log.AssignTenant(Guid.NewGuid());

        Assert.Equal(user, log.UserId);
        Assert.Equal("10.0.0.1", log.IpAddress);
        Assert.NotNull(log.TenantId);
    }

    [Fact]
    public void DsrEvent_DescribesTheTransition()
    {
        var request = Guid.NewGuid();
        var actor = Guid.NewGuid();
        var evt = new PrivacyDsrEvent(request, "status_changed");

        evt.Describe("received", "identity_verified", actor, "ok");
        evt.AssignTenant(Guid.NewGuid());

        Assert.Equal(request, evt.RequestId);
        Assert.Equal("received", evt.FromStatus);
        Assert.Equal("identity_verified", evt.ToStatus);
        Assert.Equal(actor, evt.ActorId);
        Assert.Equal("ok", evt.Note);
        Assert.NotNull(evt.TenantId);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(90, true)]
    [InlineData(91, false)]
    public void Deadlines_ValidateTheAllowedRange(int days, bool valid)
        => Assert.Equal(valid, PrivacyDeadlines.IsValidDeadline(days));

    [Fact]
    public void Tenant_PrivacyDeadlineDefaultsAndPersists()
    {
        var tenant = new Tenant("Acme", "Acme SA", "CH");

        Assert.Equal(PrivacyDeadlines.DefaultDeadlineDays, tenant.PrivacyDeadlineDays());

        tenant.SetPrivacyDeadlineDays(45);

        Assert.Equal(45, tenant.PrivacyDeadlineDays());
    }
}
