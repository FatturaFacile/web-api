// <copyright file="ConsolidationHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The real consolidation group services on in-memory repositories: the active tenant "Acme" owns the groups, the signed-in user belongs
/// to the tenant "Subsidiary" too, and the tenant "Outsider" exists but the user has no access to it.
/// </summary>
public sealed class ConsolidationHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConsolidationHarness"/> class.
    /// </summary>
    public ConsolidationHarness()
    {
        Tenants.Items.Add(Parent);
        Tenants.Items.Add(Subsidiary);
        Tenants.Items.Add(Outsider);
        Memberships.Items.Add(new TenantMembership(Subsidiary.Id, UserId));
        TenantProvider.SetupGet(t => t.TenantId).Returns(Parent.Id);
        CurrentUser.SetupGet(u => u.UserId).Returns(UserId);
        Directory = new ConsolidationTenantDirectory(Tenants, Memberships, CurrentUser.Object, TenantProvider.Object);
        Store = new ConsolidationGroupStore(Groups, Members, Relations, RelationMappings, Directory);
        AcquisitionStore = new ConsolidationAcquisitionStore(Acquisitions, Adjustments, Impairments);
        MemberCheck = new ConsolidationMemberCheck(Groups, Members);
        RelationEraser = new ConsolidationRelationEraser(Relations, RelationMappings);
        AcquisitionEraser = new ConsolidationAcquisitionEraser(Acquisitions, Adjustments, Impairments);
        RunStore = new ConsolidationRunStore(Runs, RunBalances, RunAdjustments, RunLines);
        RunEraser = new ConsolidationRunEraser(Runs, RunBalances, RunAdjustments, RunLines);
    }

    /// <summary>
    /// Gets the signed-in user.
    /// </summary>
    public Guid UserId { get; } = Guid.NewGuid();

    /// <summary>
    /// Gets the active tenant, the owner and parent company of the groups.
    /// </summary>
    public Tenant Parent { get; } = new("Acme", "Acme S.r.l.");

    /// <summary>
    /// Gets a tenant the signed-in user belongs to.
    /// </summary>
    public Tenant Subsidiary { get; } = new("Subsidiary", "Subsidiary S.r.l.");

    /// <summary>
    /// Gets a tenant the signed-in user has no access to.
    /// </summary>
    public Tenant Outsider { get; } = new("Outsider", "Outsider S.r.l.");

    /// <summary>
    /// Gets the tenants.
    /// </summary>
    public InMemoryRepository<Tenant> Tenants { get; } = new();

    /// <summary>
    /// Gets the tenant memberships.
    /// </summary>
    public InMemoryRepository<TenantMembership> Memberships { get; } = new();

    /// <summary>
    /// Gets the groups.
    /// </summary>
    public InMemoryRepository<ConsolidationGroup> Groups { get; } = new();

    /// <summary>
    /// Gets the members.
    /// </summary>
    public InMemoryRepository<ConsolidationMember> Members { get; } = new();

    /// <summary>
    /// Gets the intercompany relations.
    /// </summary>
    public InMemoryRepository<IntercompanyRelation> Relations { get; } = new();

    /// <summary>
    /// Gets the intercompany account mappings.
    /// </summary>
    public InMemoryRepository<IntercompanyAccountMapping> RelationMappings { get; } = new();

    /// <summary>
    /// Gets the group account mappings.
    /// </summary>
    public InMemoryRepository<ConsolidationAccountMapping> AccountMappings { get; } = new();

    /// <summary>
    /// Gets the acquisitions.
    /// </summary>
    public InMemoryRepository<ConsolidationAcquisition> Acquisitions { get; } = new();

    /// <summary>
    /// Gets the fair value adjustments.
    /// </summary>
    public InMemoryRepository<ConsolidationFairValueAdjustment> Adjustments { get; } = new();

    /// <summary>
    /// Gets the goodwill impairments.
    /// </summary>
    public InMemoryRepository<ConsolidationGoodwillImpairment> Impairments { get; } = new();

    /// <summary>
    /// Gets the consolidation runs.
    /// </summary>
    public InMemoryRepository<ConsolidationRun> Runs { get; } = new();

    /// <summary>
    /// Gets the balances of the runs.
    /// </summary>
    public InMemoryRepository<ConsolidationRunBalance> RunBalances { get; } = new();

    /// <summary>
    /// Gets the adjustments of the runs.
    /// </summary>
    public InMemoryRepository<ConsolidationAdjustment> RunAdjustments { get; } = new();

    /// <summary>
    /// Gets the adjustment lines of the runs.
    /// </summary>
    public InMemoryRepository<ConsolidationAdjustmentLine> RunLines { get; } = new();

    /// <summary>
    /// Gets the intragroup dividends.
    /// </summary>
    public InMemoryRepository<IntragroupDividend> Dividends { get; } = new();

    /// <summary>
    /// Gets the intragroup transactions.
    /// </summary>
    public InMemoryRepository<IntragroupTransaction> Transactions { get; } = new();

    /// <summary>
    /// Gets the unit of work double.
    /// </summary>
    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    /// <summary>
    /// Gets the active tenant double.
    /// </summary>
    public Mock<ITenantProvider> TenantProvider { get; } = new();

    /// <summary>
    /// Gets the signed-in user double.
    /// </summary>
    public Mock<ICurrentUserService> CurrentUser { get; } = new();

    /// <summary>
    /// Gets the tenant directory.
    /// </summary>
    public ConsolidationTenantDirectory Directory { get; }

    /// <summary>
    /// Gets the group store.
    /// </summary>
    public ConsolidationGroupStore Store { get; }

    /// <summary>
    /// Gets the acquisition store.
    /// </summary>
    public ConsolidationAcquisitionStore AcquisitionStore { get; }

    /// <summary>
    /// Gets the member check of the validators.
    /// </summary>
    public ConsolidationMemberCheck MemberCheck { get; }

    /// <summary>
    /// Gets the relation eraser.
    /// </summary>
    public ConsolidationRelationEraser RelationEraser { get; }

    /// <summary>
    /// Gets the acquisition eraser.
    /// </summary>
    public ConsolidationAcquisitionEraser AcquisitionEraser { get; }

    /// <summary>
    /// Gets the run store.
    /// </summary>
    public ConsolidationRunStore RunStore { get; }

    /// <summary>
    /// Gets the run eraser.
    /// </summary>
    public ConsolidationRunEraser RunEraser { get; }

    /// <summary>
    /// Gets a grid pipeline on the fake query executor.
    /// </summary>
    public IGridQuery Grid { get; } = new GridQuery(new FakeQueryExecutor());

    /// <summary>
    /// Adds a group to the repository.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="currency">The group currency.</param>
    /// <returns>The group.</returns>
    public ConsolidationGroup AddGroup(string name = "Group", string currency = "EUR")
    {
        var group = new ConsolidationGroup(name, currency);
        Groups.Items.Add(group);
        return group;
    }

    /// <summary>
    /// Adds a member to a group.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="tenant">The tenant of the company.</param>
    /// <param name="ownership">The ownership in percent.</param>
    /// <param name="method">The consolidation method.</param>
    /// <returns>The member.</returns>
    public ConsolidationMember AddMember(ConsolidationGroup group, Tenant tenant, decimal ownership = 100m, string method = ConsolidationVocabulary.MethodFull)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(tenant);
        var member = new ConsolidationMember(group.Id, tenant.Id, ownership, method);
        member.MarkParent(tenant.Id == Parent.Id);
        Members.Items.Add(member);
        return member;
    }

    /// <summary>
    /// Adds an intercompany relation to a group.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="entityA">The first company.</param>
    /// <param name="entityB">The second company.</param>
    /// <returns>The relation.</returns>
    public IntercompanyRelation AddRelation(ConsolidationGroup group, Tenant entityA, Tenant entityB)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(entityA);
        ArgumentNullException.ThrowIfNull(entityB);
        var relation = new IntercompanyRelation(group.Id, entityA.Id, entityB.Id);
        Relations.Items.Add(relation);
        return relation;
    }

    /// <summary>
    /// Adds an account mapping to an intercompany relation.
    /// </summary>
    /// <param name="relation">The relation.</param>
    /// <param name="type">The mapping type.</param>
    /// <returns>The mapping.</returns>
    public IntercompanyAccountMapping AddRelationMapping(IntercompanyRelation relation, string type = ConsolidationVocabulary.MappingReceivablePayable)
    {
        ArgumentNullException.ThrowIfNull(relation);
        var mapping = new IntercompanyAccountMapping(relation.Id, type, Guid.NewGuid(), Guid.NewGuid());
        RelationMappings.Items.Add(mapping);
        return mapping;
    }

    /// <summary>
    /// Adds a group account mapping.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="tenant">The member tenant.</param>
    /// <param name="code">The group account code.</param>
    /// <returns>The mapping.</returns>
    public ConsolidationAccountMapping AddAccountMapping(ConsolidationGroup group, Tenant tenant, string code = "1000")
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(tenant);
        var mapping = new ConsolidationAccountMapping(group.Id, tenant.Id, Guid.NewGuid(), code, "Group account");
        AccountMappings.Items.Add(mapping);
        return mapping;
    }

    /// <summary>
    /// Adds an acquisition to a group.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="tenant">The acquired member.</param>
    /// <param name="date">The date of the acquisition.</param>
    /// <returns>The acquisition.</returns>
    public ConsolidationAcquisition AddAcquisition(ConsolidationGroup group, Tenant tenant, DateOnly? date = null)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(tenant);
        var acquisition = new ConsolidationAcquisition(group.Id, tenant.Id, date ?? new DateOnly(2026, 1, 1), 1000m);
        Acquisitions.Items.Add(acquisition);
        return acquisition;
    }

    /// <summary>
    /// Adds a fair value adjustment to an acquisition.
    /// </summary>
    /// <param name="acquisition">The acquisition.</param>
    /// <param name="code">The code of the adjusted account.</param>
    /// <returns>The adjustment.</returns>
    public ConsolidationFairValueAdjustment AddAdjustment(ConsolidationAcquisition acquisition, string code = "2000")
    {
        ArgumentNullException.ThrowIfNull(acquisition);
        var adjustment = new ConsolidationFairValueAdjustment(acquisition.Id, code, "Adjusted", ConsolidationVocabulary.AdjustmentAsset, 50m, 5);
        Adjustments.Items.Add(adjustment);
        return adjustment;
    }

    /// <summary>
    /// Adds a goodwill impairment to an acquisition.
    /// </summary>
    /// <param name="acquisition">The acquisition.</param>
    /// <param name="year">The fiscal year.</param>
    /// <returns>The impairment.</returns>
    public ConsolidationGoodwillImpairment AddImpairment(ConsolidationAcquisition acquisition, int year = 2026)
    {
        ArgumentNullException.ThrowIfNull(acquisition);
        var impairment = new ConsolidationGoodwillImpairment(acquisition.Id, year, 10m);
        Impairments.Items.Add(impairment);
        return impairment;
    }

    /// <summary>
    /// Adds a run of a group, with the period of January 2026.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="version">The version of the run.</param>
    /// <param name="locked">Whether the run is locked.</param>
    /// <returns>The run.</returns>
    public ConsolidationRun AddRun(ConsolidationGroup group, int version = 1, bool locked = false)
    {
        ArgumentNullException.ThrowIfNull(group);
        var run = new ConsolidationRun(group.Id, Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), version, group.GroupCurrency, "fingerprint");
        if (locked)
        {
            run.Lock(new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc), UserId);
        }

        Runs.Items.Add(run);
        return run;
    }

    /// <summary>
    /// Adds a balance to a run.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="tenant">The member.</param>
    /// <param name="code">The account code.</param>
    /// <param name="type">The account type.</param>
    /// <param name="net">The balance in the group currency (debit less credit).</param>
    /// <returns>The balance.</returns>
    public ConsolidationRunBalance AddRunBalance(ConsolidationRun run, Tenant tenant, string code, string type, decimal net)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(tenant);
        var balance = new ConsolidationRunBalance(run.Id, tenant.Id, Guid.NewGuid(), code, "Account " + code, type, ConsolidationVocabulary.MethodFull, 100m, "EUR", net, ConsolidationVocabulary.RateNone, 1m, net, 100m);
        RunBalances.Items.Add(balance);
        return balance;
    }

    /// <summary>
    /// Adds an adjustment with two lines to a run.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="amount">The amount of the adjustment.</param>
    /// <returns>The adjustment.</returns>
    public ConsolidationAdjustment AddRunAdjustment(ConsolidationRun run, decimal amount = 10m)
    {
        ArgumentNullException.ThrowIfNull(run);
        var adjustment = new ConsolidationAdjustment(run.Id, ConsolidationVocabulary.AdjustmentDividend, relationId: null, memberTenantId: null, "Elimination", amount);
        RunAdjustments.Items.Add(adjustment);
        RunLines.Items.Add(new ConsolidationAdjustmentLine(run.Id, adjustment.Id, 1, entityTenantId: null, "4000", "Revenue", "revenue", amount, 0m));
        RunLines.Items.Add(new ConsolidationAdjustmentLine(run.Id, adjustment.Id, 2, entityTenantId: null, "3000", "Equity", "equity", 0m, amount));
        return adjustment;
    }

    /// <summary>
    /// Adds an intragroup dividend to a group.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="payer">The member that pays.</param>
    /// <param name="receiver">The member that receives.</param>
    /// <returns>The dividend.</returns>
    public IntragroupDividend AddDividend(ConsolidationGroup group, Tenant payer, Tenant receiver)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(payer);
        ArgumentNullException.ThrowIfNull(receiver);
        var dividend = new IntragroupDividend(group.Id, payer.Id, receiver.Id, new DateOnly(2026, 1, 15), 100m, Guid.NewGuid(), Guid.NewGuid());
        Dividends.Items.Add(dividend);
        return dividend;
    }

    /// <summary>
    /// Adds an intragroup transaction to a group.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="seller">The member that sells.</param>
    /// <param name="buyer">The member that buys.</param>
    /// <returns>The transaction.</returns>
    public IntragroupTransaction AddTransaction(ConsolidationGroup group, Tenant seller, Tenant buyer)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(seller);
        ArgumentNullException.ThrowIfNull(buyer);
        var transaction = new IntragroupTransaction(group.Id, seller.Id, buyer.Id, ConsolidationVocabulary.AssetInventory, new DateOnly(2026, 1, 10), Guid.NewGuid(), Guid.NewGuid());
        transaction.Describe(relationId: null, "Stock", currency: null, salePrice: 150m, sellerCost: 100m, marginAmount: null);
        Transactions.Items.Add(transaction);
        return transaction;
    }
}
