// <copyright file="PrivacyGovernanceHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Privacy.Governance;
using FatturaFacile.Application.Privacy.Governance.Dsar;
using FatturaFacile.Application.Privacy.Governance.Retention;
using FatturaFacile.Application.Privacy.Governance.Ropa;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles shared by the privacy governance handler tests: list-backed repositories and mocks of the ports.
/// </summary>
public sealed class PrivacyGovernanceHarness
{
    public static readonly DateTime Now = new(2026, 6, 15, 10, 30, 0, DateTimeKind.Utc);

    public PrivacyGovernanceHarness()
    {
        Clock.SetupGet(c => c.UtcNow).Returns(Now);
        Hasher = new HmacConsentIdentifierHasher(Options.Create(new PrivacyGovernanceOptions { IdentifierHashKey = "test-key" }));
        Assembler = new DsarRequestAssembler(Mapper, Clock.Object);
        Grid = new GridQuery(new FakeQueryExecutor());
        var tenant = new Tenant("Acme", "Acme Legal SA", "CH");
        Tenants = new InMemoryRepository<Tenant>(tenant);
        TenantId = tenant.Id;
        TenantProvider.SetupGet(t => t.TenantId).Returns(TenantId);
    }

    public Guid TenantId { get; }

    public IMapper Mapper { get; } = TestMapper.Create();

    public InMemoryRepository<DataBreachIncident> Incidents { get; } = new();

    public InMemoryRepository<DsarRequest> Requests { get; } = new();

    public InMemoryRepository<ConsentLedgerEntry> Ledger { get; } = new();

    public InMemoryRepository<DataRetentionRule> Rules { get; } = new();

    public InMemoryRepository<RetentionRunLog> Runs { get; } = new();

    public InMemoryRepository<RopaRecord> Ropa { get; } = new();

    public InMemoryRepository<Tenant> Tenants { get; }

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<ITenantProvider> TenantProvider { get; } = new();

    public Mock<IDsarSubjectData> SubjectData { get; } = new();

    public Mock<IPrivacyArtifactStore> Store { get; } = new();

    public Mock<IRetentionTargets> Targets { get; } = new();

    public Mock<IRopaRegistryExporter> Exporter { get; } = new();

    public HmacConsentIdentifierHasher Hasher { get; }

    public DsarRequestAssembler Assembler { get; }

    public IGridQuery Grid { get; }

    public DataBreachIncident AddIncident(string code = "BRE-2026-0001", DateTime? detectedAt = null, string status = BreachStatuses.Investigating)
    {
        var incident = new DataBreachIncident(code, "Lost laptop", detectedAt ?? Now, BreachJurisdictions.BothChIt, BreachSeverities.High, BreachRisks.Likely);
        incident.ChangeStatus(status);
        incident.SetAffectedDataCategories(["Identity"]);
        Incidents.Items.Add(incident);
        return incident;
    }

    public DsarRequest AddRequest(string number = "DSAR-2026-0001", string requestType = DsarRequestTypes.Erasure, DateTime? receivedAt = null)
    {
        var request = new DsarRequest(number, DsarSubjectTypes.CustomerContact, "jane@example.test", "Jane Doe", requestType, receivedAt ?? Now);
        Requests.Items.Add(request);
        return request;
    }

    public ConsentLedgerEntry AddConsent(int sequence, string previousHash, string purpose = "NEWSLETTER", bool granted = true)
    {
        var entry = new ConsentLedgerEntry(sequence, DsarSubjectTypes.Lead, null, "hash", purpose, granted, "v1", Now, "10.0.0.1", "agent", ConsentProofChannels.WebForm, previousHash);
        Ledger.Items.Add(entry);
        return entry;
    }

    public DataRetentionRule AddRule(string module = "MOD_034_LEADS", bool locked = false, string action = RetentionExpiryActions.CryptographicAnonymize, bool enabled = true)
    {
        var rule = new DataRetentionRule(module, "crm_leads", 730, action, locked, "note");
        rule.SetEnabled(enabled);
        Rules.Items.Add(rule);
        return rule;
    }

    public RopaRecord AddRopa(string code = "ROPA-001", bool crossBorder = false)
    {
        var record = new RopaRecord(code, "Invoicing", "Bill customers", RopaLegalBases.Contract, 120);
        if (crossBorder)
        {
            record.SetCrossBorderTransfers([new RopaCrossBorderTransfer("CH", true, "Adequacy")]);
        }

        Ropa.Items.Add(record);
        return record;
    }
}
