// <copyright file="BreachesHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Privacy.Governance.Breaches;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Privacy.Governance;

public sealed class BreachesHandlersTests
{
    private readonly PrivacyGovernanceHarness _h = new();

    [Fact]
    public async Task Save_Create_NumbersTheIncidentAndSetsTheDeadline()
    {
        _ = _h.AddIncident("BRE-2026-0001");
        _ = _h.AddIncident("BRE-2025-0009");

        var dto = await Save().Handle(Create(), CancellationToken.None);

        Assert.Equal("BRE-2026-0002", dto.IncidentCode);
        Assert.Equal(PrivacyGovernanceHarness.Now, dto.DetectedAt);
        Assert.Equal(PrivacyGovernanceHarness.Now.AddHours(72), dto.NotificationDeadline72h);
        Assert.Equal(BreachStatuses.Investigating, dto.Status);
        Assert.Equal(7, dto.AffectedSubjectsCount);
        Assert.Equal(["Identity"], dto.AffectedDataCategories);
        _h.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_Create_UsesTheGivenDetectionInstantAndStatus()
    {
        var detected = new DateTime(2025, 12, 31, 23, 0, 0, DateTimeKind.Utc);

        var dto = await Save().Handle(Create(detected) with { Status = Opt.S(BreachStatuses.Contained) }, CancellationToken.None);

        Assert.Equal("BRE-2025-0001", dto.IncidentCode);
        Assert.Equal(detected, dto.DetectedAt);
        Assert.Equal(BreachStatuses.Contained, dto.Status);
    }

    [Fact]
    public async Task Save_Update_AppliesOnlyThePresentFields()
    {
        var incident = _h.AddIncident();
        var moved = PrivacyGovernanceHarness.Now.AddDays(2);

        var dto = await Save().Handle(
            new SaveDataBreachIncidentCommand
            {
                Id = incident.Id,
                Title = Opt.S("Renamed"),
                Description = Opt.S("Details"),
                DetectedAt = new Optional<DateTime?>(moved),
                Jurisdiction = Opt.S(BreachJurisdictions.ItGdprGarante),
                Severity = Opt.S(BreachSeverities.Low),
                RiskToRightsAndFreedoms = Opt.S(BreachRisks.Unlikely),
                AffectedSubjectsCount = new Optional<int?>(value: null),
                AffectedDataCategories = new Optional<IReadOnlyList<string>?>(value: null),
                ContainmentMeasures = Opt.S("Isolated"),
                RemediationPlan = Opt.S("Patch"),
                AuthorityReferenceNumber = Opt.S("REF"),
                SubjectsNotifiedAt = new Optional<DateTime?>(moved),
            },
            CancellationToken.None);

        Assert.Equal(("Renamed", "Details", moved.AddHours(72)), (dto.Title, dto.Description, dto.NotificationDeadline72h));
        Assert.Equal((BreachJurisdictions.ItGdprGarante, BreachSeverities.Low, BreachRisks.Unlikely), (dto.Jurisdiction, dto.Severity, dto.RiskToRightsAndFreedoms));
        Assert.Equal(0, dto.AffectedSubjectsCount);
        Assert.Empty(dto.AffectedDataCategories);
        Assert.Equal(("Isolated", "Patch", "REF", moved), (dto.ContainmentMeasures, dto.RemediationPlan, dto.AuthorityReferenceNumber, dto.SubjectsNotifiedAt));
        Assert.Equal(BreachStatuses.Investigating, dto.Status);
    }

    [Fact]
    public async Task Save_Update_WithoutFields_ChangesNothing()
    {
        var incident = _h.AddIncident();

        var dto = await Save().Handle(new SaveDataBreachIncidentCommand { Id = incident.Id }, CancellationToken.None);

        Assert.Equal(("Lost laptop", BreachStatuses.Investigating, PrivacyGovernanceHarness.Now), (dto.Title, dto.Status, dto.DetectedAt));
    }

    [Fact]
    public async Task Save_Update_NotifyingTheAuthorityOfAnInvestigatedIncident_MovesItToNotifiedAuthority()
    {
        var incident = _h.AddIncident();

        var dto = await Save().Handle(new SaveDataBreachIncidentCommand { Id = incident.Id, AuthorityNotifiedAt = new Optional<DateTime?>(PrivacyGovernanceHarness.Now) }, CancellationToken.None);

        Assert.Equal(BreachStatuses.NotifiedAuthority, dto.Status);
        Assert.Equal(PrivacyGovernanceHarness.Now, dto.AuthorityNotifiedAt);
    }

    [Fact]
    public async Task Save_Update_NotifyingTheAuthority_KeepsAnExplicitOrAdvancedStatus()
    {
        var advanced = _h.AddIncident("BRE-2026-0002", status: BreachStatuses.Contained);
        var explicitStatus = _h.AddIncident("BRE-2026-0003");

        var first = await Save().Handle(new SaveDataBreachIncidentCommand { Id = advanced.Id, AuthorityNotifiedAt = new Optional<DateTime?>(PrivacyGovernanceHarness.Now) }, CancellationToken.None);
        var second = await Save().Handle(new SaveDataBreachIncidentCommand { Id = explicitStatus.Id, AuthorityNotifiedAt = new Optional<DateTime?>(PrivacyGovernanceHarness.Now), Status = Opt.S(BreachStatuses.Closed) }, CancellationToken.None);

        Assert.Equal(BreachStatuses.Contained, first.Status);
        Assert.Equal(BreachStatuses.Closed, second.Status);
    }

    [Fact]
    public async Task Save_Update_ClearingTheNotification_KeepsTheStatus()
    {
        var incident = _h.AddIncident();
        incident.SetAuthorityNotifiedAt(PrivacyGovernanceHarness.Now);

        var dto = await Save().Handle(new SaveDataBreachIncidentCommand { Id = incident.Id, AuthorityNotifiedAt = new Optional<DateTime?>(value: null) }, CancellationToken.None);

        Assert.Null(dto.AuthorityNotifiedAt);
        Assert.Equal(BreachStatuses.Investigating, dto.Status);
    }

    [Fact]
    public async Task Save_UnknownIncidentOrNullRequest_Fails()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Save().Handle(new SaveDataBreachIncidentCommand { Id = Guid.NewGuid() }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Save().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_ReturnsTheIncidentsNewestDetectionFirst()
    {
        _ = _h.AddIncident("BRE-2026-0001", PrivacyGovernanceHarness.Now.AddDays(-2));
        _ = _h.AddIncident("BRE-2026-0002", PrivacyGovernanceHarness.Now);
        var handler = new ListDataBreachIncidentsQueryHandler(_h.Incidents, _h.Grid, _h.Mapper);

        var result = await handler.Handle(new ListDataBreachIncidentsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["BRE-2026-0002", "BRE-2026-0001"], result.Page!.Items.Select(i => i.IncidentCode));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Countdown_ListsTheUnnotifiedOpenIncidentsByDeadline()
    {
        _ = _h.AddIncident("BRE-2026-0001", PrivacyGovernanceHarness.Now);
        _ = _h.AddIncident("BRE-2026-0002", PrivacyGovernanceHarness.Now.AddDays(-1));
        _ = _h.AddIncident("BRE-2026-0003", status: BreachStatuses.Closed);
        _h.AddIncident("BRE-2026-0004").SetAuthorityNotifiedAt(PrivacyGovernanceHarness.Now);
        var handler = new ListActiveBreachCountdownQueryHandler(_h.Incidents, _h.Mapper);

        var result = await handler.Handle(new ListActiveBreachCountdownQuery(), CancellationToken.None);

        Assert.Equal(["BRE-2026-0002", "BRE-2026-0001"], result.Select(i => i.IncidentCode));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Dossier_ListsTheFactsAndTheAuthoritiesOfTheJurisdiction()
    {
        var incident = _h.AddIncident(detectedAt: PrivacyGovernanceHarness.Now.AddDays(-5));
        var handler = new GetBreachNotificationDossierQueryHandler(_h.Incidents, _h.Tenants, _h.TenantProvider.Object, _h.Clock.Object);

        var dossier = await handler.Handle(new GetBreachNotificationDossierQuery(incident.Id), CancellationToken.None);

        Assert.Equal("Acme Legal SA", dossier.Facts.Controller);
        Assert.Equal("BRE-2026-0001", dossier.Facts.IncidentCode);
        Assert.True(dossier.Facts.LateNotificationReasonRequired);
        Assert.Equal(["IT_GDPR_Garante", "CH_nLPD_FDPIC"], dossier.Authorities.Select(a => a.Code));
    }

    [Fact]
    public async Task Dossier_OfANotifiedIncidentWithoutATenant_NeedsNoLateReason()
    {
        var incident = _h.AddIncident(detectedAt: PrivacyGovernanceHarness.Now.AddDays(-5));
        incident.SetAuthorityNotifiedAt(PrivacyGovernanceHarness.Now);
        var tenantProvider = new Mock<FatturaFacile.Application.Abstractions.ITenantProvider>();
        var handler = new GetBreachNotificationDossierQueryHandler(_h.Incidents, _h.Tenants, tenantProvider.Object, _h.Clock.Object);

        var dossier = await handler.Handle(new GetBreachNotificationDossierQuery(incident.Id), CancellationToken.None);

        Assert.Equal(string.Empty, dossier.Facts.Controller);
        Assert.False(dossier.Facts.LateNotificationReasonRequired);
    }

    [Fact]
    public async Task Dossier_UnknownIncidentOrNullRequest_Fails()
    {
        var handler = new GetBreachNotificationDossierQueryHandler(_h.Incidents, _h.Tenants, _h.TenantProvider.Object, _h.Clock.Object);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetBreachNotificationDossierQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Theory]
    [InlineData(BreachJurisdictions.ItGdprGarante, "IT_GDPR_Garante")]
    [InlineData(BreachJurisdictions.ChNlpdFdpic, "CH_nLPD_FDPIC")]
    public void Authorities_ForASingleJurisdiction_ListsOneAuthority(string jurisdiction, string code) =>
        Assert.Equal(code, Assert.Single(BreachAuthorities.For(jurisdiction)).Code);

    private static SaveDataBreachIncidentCommand Create(DateTime? detectedAt = null) => new()
    {
        Title = Opt.S("Lost laptop"),
        Jurisdiction = Opt.S(BreachJurisdictions.BothChIt),
        Severity = Opt.S(BreachSeverities.High),
        RiskToRightsAndFreedoms = Opt.S(BreachRisks.Likely),
        DetectedAt = new Optional<DateTime?>(detectedAt),
        AffectedDataCategories = new Optional<IReadOnlyList<string>?>(["Identity"]),
        AffectedSubjectsCount = new Optional<int?>(7),
    };

    private SaveDataBreachIncidentCommandHandler Save() => new(_h.Incidents, _h.Clock.Object, _h.UnitOfWork.Object, _h.Mapper);
}
