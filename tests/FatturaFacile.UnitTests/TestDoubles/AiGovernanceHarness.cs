// <copyright file="AiGovernanceHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiGovernance.Budgets;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.AiGovernance.Hitl;
using FatturaFacile.Application.AiGovernance.Policy;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The AI governance over in-memory stores, on Monday 15 June 2026 at 09:00 UTC.
/// </summary>
public sealed class AiGovernanceHarness
{
    public AiGovernanceHarness(string currency = "EUR")
    {
        Company = new Tenant("Acme", "Acme SA", "CH", currency);
        Tenants = new InMemoryRepository<Tenant>(Company);
        Clock.SetupGet(c => c.UtcNow).Returns(Now);
        Tenant.SetupGet(t => t.TenantId).Returns(Company.Id);
        User.SetupGet(u => u.UserId).Returns(UserId);
        UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Callback(() => Saves++).ReturnsAsync(1);
        Users.Setup(u => u.FindAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Guid id, CancellationToken _) => id == UserId ? new UserInfo { Id = id, Name = "Olivia Owner", Email = "olivia@example.test", Locale = "en" } : null);
        Logger = new AiAuditLogger(Logs, Query, Tenant.Object, Clock.Object);
        Calculator = new BudgetUsageCalculator(Ledger, Query);
        Catalogue = new BudgetCatalogue(Budgets, Memberships, Tenant.Object);
        Hitl = new HitlReviewService(Logs, UnitOfWork.Object, User.Object, Clock.Object);
        Provider = new AiPolicyProvider(Policies);
    }

    public static DateTime Now { get; } = new(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc);

    public Tenant Company { get; }

    public Guid TenantId => Company.Id;

    public Guid UserId { get; } = Guid.CreateVersion7();

    public int Saves { get; private set; }

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<ITenantProvider> Tenant { get; } = new();

    public Mock<ICurrentUserService> User { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<IUserDirectory> Users { get; } = new();

    public FakeQueryExecutor Query { get; } = new();

    public InMemoryRepository<Tenant> Tenants { get; }

    public InMemoryRepository<AiAuditLog> Logs { get; } = new();

    public InMemoryRepository<AiTokenBudget> Budgets { get; } = new();

    public InMemoryRepository<AiTokenLedger> Ledger { get; } = new();

    public InMemoryRepository<TenantAiPolicy> Policies { get; } = new();

    public InMemoryRepository<TenantMembership> Memberships { get; } = new();

    public AiAuditLogger Logger { get; }

    public BudgetUsageCalculator Calculator { get; }

    public BudgetCatalogue Catalogue { get; }

    public HitlReviewService Hitl { get; }

    public AiPolicyProvider Provider { get; }

    public async Task<AiAuditLog> AddLogAsync(Func<AiAuditEntry, AiAuditEntry>? configure = null)
    {
        var entry = new AiAuditEntry { CorrelationId = "corr-" + (Logs.Items.Count + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), FeatureCode = FeatureCodes.Copilot, ProviderUsed = "ollama", ModelUsed = "llama3", RegionCode = "CH", IsSovereignRoute = true };
        return await Logger.RecordAsync(configure?.Invoke(entry) ?? entry, CancellationToken.None);
    }

    public AiTokenBudget AddBudget(Action<AiTokenBudget>? configure = null)
    {
        var budget = new AiTokenBudget { MonthlyTokenLimit = 1000, Currency = "CHF" };
        configure?.Invoke(budget);
        budget.AssignTenant(TenantId);
        Budgets.Items.Add(budget);
        return budget;
    }

    public AiTokenLedger AddLedger(Func<AiTokenLedgerEntry, AiTokenLedgerEntry>? configure = null)
    {
        var entry = new AiTokenLedgerEntry { FeatureCode = FeatureCodes.Copilot, Provider = "ollama", ModelName = "llama3", RegionCode = "CH", InputTokens = 600, OutputTokens = 400, UnitInputCost = 0.5m, UnitOutputCost = 1m, Currency = "CHF", At = Now };
        var row = AiTokenLedger.Create(TenantId, configure?.Invoke(entry) ?? entry);
        Ledger.Items.Add(row);
        return row;
    }
}
