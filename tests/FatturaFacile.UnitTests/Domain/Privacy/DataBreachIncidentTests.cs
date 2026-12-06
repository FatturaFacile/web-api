// <copyright file="DataBreachIncidentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.UnitTests.Domain.Privacy;

public sealed class DataBreachIncidentTests
{
    private static readonly DateTime Detected = new(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_StartsInvestigatingWithA72HourDeadline()
    {
        var incident = Create();

        Assert.Equal("Lost laptop", incident.Title);
        Assert.Equal(BreachStatuses.Investigating, incident.Status);
        Assert.Equal(Detected.AddHours(72), incident.NotificationDeadline72h);
        Assert.Equal(0, incident.AffectedSubjectsCount);
        Assert.Empty(incident.AffectedDataCategories);
        Assert.True(incident.IsCountdownActive());
    }

    [Theory]
    [InlineData("", BreachJurisdictions.BothChIt, BreachSeverities.Low, BreachRisks.Likely)]
    [InlineData("x", "nowhere", BreachSeverities.Low, BreachRisks.Likely)]
    [InlineData("x", BreachJurisdictions.BothChIt, "tiny", BreachRisks.Likely)]
    [InlineData("x", BreachJurisdictions.BothChIt, BreachSeverities.Low, "never")]
    public void Constructor_RefusesBlankTitleAndUnknownValues(string title, string jurisdiction, string severity, string risk) =>
        Assert.Throws<ArgumentException>(() => new DataBreachIncident("BRE-1", title, Detected, jurisdiction, severity, risk));

    [Fact]
    public void Constructor_RefusesABlankCode() =>
        Assert.Throws<ArgumentException>(() => new DataBreachIncident(" ", "t", Detected, BreachJurisdictions.BothChIt, BreachSeverities.Low, BreachRisks.Likely));

    [Fact]
    public void Setters_ChangeTheFields()
    {
        var incident = Create();
        var moved = Detected.AddDays(1);

        incident.Retitle(" New ");
        incident.Describe("  text ");
        incident.ChangeDetectedAt(moved);
        incident.ChangeJurisdiction(BreachJurisdictions.ItGdprGarante);
        incident.ChangeSeverity(BreachSeverities.Critical);
        incident.ChangeRisk(BreachRisks.HighRisk);
        incident.SetAffectedSubjectsCount(12);
        incident.SetAffectedDataCategories([" Identity ", " ", "Health"]);
        incident.SetContainmentMeasures(" isolated ");
        incident.SetRemediationPlan("patch");
        incident.SetAuthorityReferenceNumber(" REF-1 ");
        incident.SetAuthorityNotifiedAt(moved);
        incident.SetSubjectsNotifiedAt(moved);
        incident.ChangeStatus(BreachStatuses.NotifiedSubjects);

        Assert.Equal("New", incident.Title);
        Assert.Equal("text", incident.Description);
        Assert.Equal(moved.AddHours(72), incident.NotificationDeadline72h);
        Assert.Equal((BreachJurisdictions.ItGdprGarante, BreachSeverities.Critical, BreachRisks.HighRisk), (incident.Jurisdiction, incident.Severity, incident.RiskToRightsAndFreedoms));
        Assert.Equal(12, incident.AffectedSubjectsCount);
        Assert.Equal(["Identity", "Health"], incident.AffectedDataCategories);
        Assert.Equal(("isolated", "patch", "REF-1"), (incident.ContainmentMeasures, incident.RemediationPlan, incident.AuthorityReferenceNumber));
        Assert.Equal((moved, moved), (incident.AuthorityNotifiedAt, incident.SubjectsNotifiedAt));
        Assert.Equal(BreachStatuses.NotifiedSubjects, incident.Status);
        Assert.False(incident.IsCountdownActive());
    }

    [Fact]
    public void BlankTexts_ClearTheOptionalFields()
    {
        var incident = Create();
        incident.Describe("x");

        incident.Describe("  ");
        incident.SetContainmentMeasures(null);
        incident.SetRemediationPlan(null);
        incident.SetAuthorityReferenceNumber(null);

        Assert.Null(incident.Description);
        Assert.Null(incident.ContainmentMeasures);
        Assert.Null(incident.RemediationPlan);
        Assert.Null(incident.AuthorityReferenceNumber);
    }

    [Fact]
    public void InvalidSetterValues_AreRefused()
    {
        var incident = Create();

        Assert.Throws<ArgumentException>(() => incident.Retitle(" "));
        Assert.Throws<ArgumentException>(() => incident.ChangeJurisdiction("x"));
        Assert.Throws<ArgumentException>(() => incident.ChangeSeverity("x"));
        Assert.Throws<ArgumentException>(() => incident.ChangeRisk("x"));
        Assert.Throws<ArgumentException>(() => incident.ChangeStatus("x"));
        Assert.Throws<ArgumentOutOfRangeException>(() => incident.SetAffectedSubjectsCount(-1));
        Assert.Throws<ArgumentNullException>(() => incident.SetAffectedDataCategories(null!));
    }

    [Fact]
    public void IsCountdownActive_EndsWhenTheAuthorityIsNotifiedOrTheIncidentClosed()
    {
        var notified = Create();
        notified.SetAuthorityNotifiedAt(Detected);
        var closed = Create();
        closed.ChangeStatus(BreachStatuses.Closed);

        Assert.False(notified.IsCountdownActive());
        Assert.False(closed.IsCountdownActive());
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var incident = Create();
        var tenant = Guid.NewGuid();

        incident.AssignTenant(tenant);

        Assert.Equal(tenant, incident.TenantId);
    }

    private static DataBreachIncident Create() =>
        new("BRE-2026-0001", "  Lost laptop ", Detected, BreachJurisdictions.ChNlpdFdpic, BreachSeverities.High, BreachRisks.Possible);
}
