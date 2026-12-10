// <copyright file="AuditLedgerHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.AuditLedger.Exports;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Enums;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The audit ledger over in-memory stores, on Wednesday 9 December 2026 at 10:00 UTC, with a development key.
/// </summary>
public sealed class AuditLedgerHarness
{
    public AuditLedgerHarness()
    {
        Clock.SetupGet(c => c.UtcNow).Returns(() => Now);
        Tenant.SetupGet(t => t.TenantId).Returns(TenantId);
        User.SetupGet(u => u.UserId).Returns(UserId);
        Client.SetupGet(c => c.IpAddress).Returns("203.0.113.77");
        Client.SetupGet(c => c.UserAgent).Returns("xunit");
        Gate.Setup(g => g.AllowsAsync(It.IsAny<Guid?>(), It.IsAny<Guid?>(), It.IsAny<string>(), It.IsAny<ModuleAccessLevel>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Directory
            .Setup(d => d.ListAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<Guid> ids, CancellationToken _) =>
                [.. ids.Where(Names.ContainsKey).Select(id => new MfaAccount(id, Names[id], id.ToString("D") + "@test", true, false, false, null))]);
        Names[UserId] = "Ada Auditor";
        Options = new AuditLedgerOptions { AllowDevelopmentFallbackKey = true };
        Keyring = new AuditKeyring(Microsoft.Extensions.Options.Options.Create(Options));
        Hasher = new AuditChainHasher(Keyring);
        Verifier = new AuditChainVerifier(Hasher);
        Reader = new AuditChainReader(Entries, Archive, Checkpoints, Query);
        Presenter = new AuditEntryPresenter(Directory.Object);
        Finder = new AuditExportFinder(Exports, Query, Tenant.Object);
        Writer = NewWriter();
    }

    public DateTime Now { get; set; } = new(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

    public Guid TenantId { get; } = Guid.CreateVersion7();

    public Guid UserId { get; } = Guid.CreateVersion7();

    public IDictionary<Guid, string> Names { get; } = new Dictionary<Guid, string>();

    public AuditLedgerOptions Options { get; }

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<ITenantProvider> Tenant { get; } = new();

    public Mock<ICurrentUserService> User { get; } = new();

    public Mock<IClientInfo> Client { get; } = new();

    public Mock<IModuleAccessGate> Gate { get; } = new();

    public Mock<IMfaDirectory> Directory { get; } = new();

    public FakeQueryExecutor Query { get; } = new();

    public InMemoryAuditPackageStore Store { get; } = new();

    public InMemoryRepository<AuditLedgerEntry> Entries { get; } = new();

    public InMemoryRepository<AuditLedgerArchiveEntry> Archive { get; } = new();

    public InMemoryRepository<AuditCheckpoint> Checkpoints { get; } = new();

    public InMemoryRepository<AuditIntegrityRun> Runs { get; } = new();

    public InMemoryRepository<AuditExport> Exports { get; } = new();

    public IMapper Mapper { get; } = TestMapper.Create();

    public AuditKeyring Keyring { get; }

    public AuditChainHasher Hasher { get; }

    public AuditChainVerifier Verifier { get; }

    public AuditChainReader Reader { get; }

    public AuditEntryPresenter Presenter { get; }

    public AuditExportFinder Finder { get; }

    public AuditLedgerWriter Writer { get; }

    public static async IAsyncEnumerable<IAuditLedgerRow> Stream(IEnumerable<IAuditLedgerRow> rows)
    {
        foreach (var row in rows)
        {
            yield return row;
        }

        await Task.CompletedTask;
    }

    public AuditLedgerWriter NewWriter() => new(Entries, Query, Hasher, Tenant.Object, User.Object, Client.Object, Clock.Object);

    /// <summary>
    /// Appends entries through the writer, one second apart, and returns the entries of the ledger.
    /// </summary>
    /// <param name="count">The number of entries.</param>
    /// <param name="resourceType">The resource type.</param>
    /// <param name="resourceId">The resource id.</param>
    /// <returns>The entries of the ledger.</returns>
    public async Task<IReadOnlyList<AuditLedgerEntry>> SeedAsync(int count, string resourceType = "Invoice", string resourceId = "inv-1")
    {
        for (var i = 0; i < count; i++)
        {
            await Writer.AppendAsync(
                new AppendAuditEntry(
                    "INVOICING",
                    i == 0 ? "CREATED" : "UPDATED",
                    resourceType,
                    resourceId,
                    new Dictionary<string, object?>(StringComparer.Ordinal) { ["total"] = i },
                    new Dictionary<string, object?>(StringComparer.Ordinal) { ["total"] = i + 1, ["status"] = "draft" }),
                CancellationToken.None);
            Now = Now.AddSeconds(1);
        }

        return [.. Entries.Items];
    }

    /// <summary>
    /// Builds a chain of loose rows for a tenant, with the hashes the hasher computes.
    /// </summary>
    /// <param name="count">The number of rows.</param>
    /// <param name="firstSequence">The sequence of the first row.</param>
    /// <returns>The rows.</returns>
    public IReadOnlyList<TestLedgerRow> Chain(int count, long firstSequence = 1)
    {
        var rows = new List<TestLedgerRow>();
        var previous = Hasher.Genesis(TenantId, 1);
        for (var i = 0; i < count; i++)
        {
            var row = new TestLedgerRow
            {
                TenantId = TenantId,
                CompanyId = TenantId,
                EventTimestamp = Now.AddSeconds(i),
                Sequence = firstSequence + i,
                ChangesJson = /*lang=json,strict*/ "{\"new\":{\"n\":" + i.ToString(System.Globalization.CultureInfo.InvariantCulture) + "},\"old\":{}}",
                PreviousHash = i == 0 && firstSequence > 1 ? "f".PadLeft(64, 'f') : previous,
            };
            row = row with { RecordHash = Hasher.Hash(AuditHashInput.From(row), row.PreviousHash) };
            previous = row.RecordHash;
            rows.Add(row);
        }

        return rows;
    }
}
