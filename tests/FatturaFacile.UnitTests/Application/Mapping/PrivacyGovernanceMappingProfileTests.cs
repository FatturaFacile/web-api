// <copyright file="PrivacyGovernanceMappingProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Privacy.Governance.Breaches;
using FatturaFacile.Application.Privacy.Governance.Consents;
using FatturaFacile.Application.Privacy.Governance.Dsar;
using FatturaFacile.Application.Privacy.Governance.Retention;
using FatturaFacile.Application.Privacy.Governance.Ropa;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Mapping;

public sealed class PrivacyGovernanceMappingProfileTests
{
    private readonly IMapper _mapper = TestMapper.Create();

    [Fact]
    public void Configuration_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<PrivacyGovernanceMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Fact]
    public void Map_DataBreachIncident_CopiesTheFields()
    {
        var incident = new DataBreachIncident("BRE-2026-0001", "Lost laptop", new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc), BreachJurisdictions.BothChIt, BreachSeverities.High, BreachRisks.Likely);
        incident.SetAffectedDataCategories(["Identity"]);

        var dto = _mapper.Map<DataBreachIncidentDto>(incident);

        Assert.Equal(("BRE-2026-0001", "Lost laptop", BreachStatuses.Investigating, incident.NotificationDeadline72h), (dto.IncidentCode, dto.Title, dto.Status, dto.NotificationDeadline72h));
        Assert.Equal(["Identity"], dto.AffectedDataCategories);
    }

    [Fact]
    public void Map_ConsentLedgerEntry_CopiesTheFields()
    {
        var entry = new ConsentLedgerEntry(1, DsarSubjectTypes.Lead, null, "h", "P", consentGranted: true, "v1", DateTime.UtcNow, null, null, ConsentProofChannels.WebForm, ConsentLedgerEntry.GenesisHash);

        var dto = _mapper.Map<ConsentLedgerEntryDto>(entry);

        Assert.Equal((1, "P", true, entry.EntryHash), (dto.Sequence, dto.PurposeCode, dto.ConsentGranted, dto.EntryHash));
    }

    [Fact]
    public void Map_DsarRequest_LeavesTheDeadlineFiguresToTheAssembler()
    {
        var request = new DsarRequest("DSAR-2026-0001", DsarSubjectTypes.Lead, "a@b.test", "Jane", DsarRequestTypes.Erasure, DateTime.UtcNow);

        var dto = _mapper.Map<DsarRequestDto>(request);

        Assert.Equal(("DSAR-2026-0001", DsarStatuses.Open, false), (dto.RequestNumber, dto.Status, dto.IsOverdue));
        Assert.Null(dto.DaysRemaining);
    }

    [Fact]
    public void Map_RetentionAndRopaEntities_CopyTheFields()
    {
        var rule = new DataRetentionRule("MOD", "t", 10, RetentionExpiryActions.HardDelete, isStatutoryLocked: true, "n");
        var log = new RetentionRunLog(DateTime.UtcNow, dryRun: true);
        log.Complete(DateTime.UtcNow, 1, 2, [new RetentionRunDetail("MOD", 3, 4, 5)]);
        var record = new RopaRecord("R", "N", "P", RopaLegalBases.Consent, 3);
        record.SetCrossBorderTransfers([new RopaCrossBorderTransfer("CH", true, "x")]);

        var ruleDto = _mapper.Map<DataRetentionRuleDto>(rule);
        var logDto = _mapper.Map<RetentionRunLogDto>(log);
        var recordDto = _mapper.Map<RopaRecordDto>(record);

        Assert.Equal(("MOD", 10, true), (ruleDto.ModuleCode, ruleDto.RetentionDays, ruleDto.IsStatutoryLocked));
        Assert.Equal((3, 1, 2, 5), (logDto.EvaluatedCount, logDto.PurgedCount, logDto.AnonymizedCount, logDto.StatutorySkippedCount));
        Assert.Equal("CH", Assert.Single(recordDto.CrossBorderTransfers).CountryCode);
    }
}
