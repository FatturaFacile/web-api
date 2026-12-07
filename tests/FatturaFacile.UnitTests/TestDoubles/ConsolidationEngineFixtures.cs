// <copyright file="ConsolidationEngineFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builders of the inputs of the consolidation engine: groups, members with their ledgers, relations, acquisitions and workspaces.
/// </summary>
public static class ConsolidationEngineFixtures
{
    /// <summary>
    /// The last day of the period of the inputs.
    /// </summary>
    public static readonly DateOnly PeriodEnd = new(2026, 12, 31);

    /// <summary>
    /// The first day of the fiscal year of the inputs.
    /// </summary>
    public static readonly DateOnly YearStart = new(2026, 1, 1);

    /// <summary>
    /// Builds a group in euro.
    /// </summary>
    /// <param name="goodwillMethod">The goodwill method.</param>
    /// <param name="years">The years of the amortisation.</param>
    /// <param name="differencePolicy">The policy of the elimination differences.</param>
    /// <returns>The group.</returns>
    public static ConsolidationGroup Group(string goodwillMethod = ConsolidationVocabulary.GoodwillNone, int? years = null, string differencePolicy = ConsolidationVocabulary.KeepDifference)
    {
        var group = new ConsolidationGroup("Group", "EUR");
        group.SetPolicies(differencePolicy, goodwillMethod, ConsolidationVocabulary.ProRata, ConsolidationVocabulary.Historical, ConsolidationVocabulary.ConsolidationReserve);
        group.SetGoodwillAmortisationYears(years);
        return group;
    }

    /// <summary>
    /// Builds a membership.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="tenantId">The tenant of the company.</param>
    /// <param name="ownership">The ownership in percent.</param>
    /// <param name="method">The consolidation method.</param>
    /// <returns>The member.</returns>
    public static ConsolidationMember Member(ConsolidationGroup group, Guid tenantId, decimal ownership = 100m, string method = ConsolidationVocabulary.MethodFull)
    {
        ArgumentNullException.ThrowIfNull(group);
        return new ConsolidationMember(group.Id, tenantId, ownership, method);
    }

    /// <summary>
    /// Builds an account balance of a member.
    /// </summary>
    /// <param name="id">The account.</param>
    /// <param name="code">The code.</param>
    /// <param name="type">The account type.</param>
    /// <param name="net">The debit less the credit.</param>
    /// <returns>The balance.</returns>
    public static MemberAccountBalance Account(Guid id, string code, string type, decimal net) =>
        new(id, code, "Account " + code, type, net);

    /// <summary>
    /// Builds a member input.
    /// </summary>
    /// <param name="member">The membership.</param>
    /// <param name="name">The name of the company.</param>
    /// <param name="currency">The currency of the company.</param>
    /// <param name="accounts">The balances.</param>
    /// <param name="closing">The closing rate.</param>
    /// <param name="average">The average rate.</param>
    /// <returns>The input.</returns>
    public static ConsolidationMemberInput Input(ConsolidationMember member, string name, string currency, IReadOnlyList<MemberAccountBalance> accounts, decimal closing = 1m, decimal average = 1m) =>
        new(member, name, new MemberLedger(currency, accounts), closing, average);

    /// <summary>
    /// Builds the inputs of a run.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="members">The members.</param>
    /// <param name="mappings">The group account mappings.</param>
    /// <param name="relations">The relations.</param>
    /// <param name="acquisitions">The acquisitions.</param>
    /// <param name="dividends">The dividends.</param>
    /// <param name="transactions">The transactions.</param>
    /// <returns>The inputs.</returns>
    public static ConsolidationInputs Inputs(
        ConsolidationGroup group,
        IReadOnlyList<ConsolidationMemberInput> members,
        IReadOnlyList<ConsolidationAccountMapping>? mappings = null,
        IReadOnlyList<RelationInput>? relations = null,
        IReadOnlyList<AcquisitionInput>? acquisitions = null,
        IReadOnlyList<IntragroupDividend>? dividends = null,
        IReadOnlyList<TransactionInput>? transactions = null) =>
        new(group, Guid.NewGuid(), YearStart, YearStart, PeriodEnd, members, mappings ?? [], relations ?? [], acquisitions ?? [], dividends ?? [], transactions ?? []);

    /// <summary>
    /// Builds a workspace and fills it with the balances of the members.
    /// </summary>
    /// <param name="inputs">The inputs.</param>
    /// <returns>The workspace after the first step.</returns>
    public static ConsolidationWorkspace Built(ConsolidationInputs inputs)
    {
        var workspace = new ConsolidationWorkspace(Guid.NewGuid(), inputs);
        MemberBalanceBuilder.Build(workspace);
        return workspace;
    }

    /// <summary>
    /// Builds a relation with one mapping.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="a">The first company.</param>
    /// <param name="b">The second company.</param>
    /// <param name="type">The mapping type.</param>
    /// <param name="accountA">The account of the first company.</param>
    /// <param name="accountB">The account of the second company.</param>
    /// <param name="tolerance">The tolerance.</param>
    /// <returns>The relation input.</returns>
    public static RelationInput Relation(ConsolidationGroup group, Guid a, Guid b, string type, Guid accountA, Guid? accountB, decimal tolerance = 0.01m)
    {
        ArgumentNullException.ThrowIfNull(group);
        var relation = new IntercompanyRelation(group.Id, a, b);
        relation.Describe(tolerance, currency: null, description: null);
        return new RelationInput(relation, [new IntercompanyAccountMapping(relation.Id, type, accountA, accountB)]);
    }

    /// <summary>
    /// Builds an acquisition of a member.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="tenantId">The acquired company.</param>
    /// <param name="date">The acquisition date.</param>
    /// <param name="netAssets">The net assets at the acquisition.</param>
    /// <param name="cost">The price paid.</param>
    /// <returns>The acquisition.</returns>
    public static ConsolidationAcquisition Acquisition(ConsolidationGroup group, Guid tenantId, DateOnly date, decimal netAssets, decimal? cost)
    {
        ArgumentNullException.ThrowIfNull(group);
        var acquisition = new ConsolidationAcquisition(group.Id, tenantId, date, netAssets);
        acquisition.Describe(cost, acquiredPercentage: null, inputCurrency: null, expectedFutureCharges: null, provisionReleaseYears: null);
        return acquisition;
    }

    /// <summary>
    /// Builds an intragroup transaction dated on the first day of the year.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="seller">The seller.</param>
    /// <param name="buyer">The buyer.</param>
    /// <param name="assetType">The asset type.</param>
    /// <param name="assetAccountId">The asset account of the buyer.</param>
    /// <param name="profitAccountId">The profit account of the seller.</param>
    /// <param name="margin">The margin.</param>
    /// <returns>The transaction.</returns>
    public static IntragroupTransaction Transaction(ConsolidationGroup group, Guid seller, Guid buyer, string assetType, Guid assetAccountId, Guid profitAccountId, decimal? margin)
    {
        ArgumentNullException.ThrowIfNull(group);
        var transaction = new IntragroupTransaction(group.Id, seller, buyer, assetType, YearStart, assetAccountId, profitAccountId);
        transaction.Describe(relationId: null, description: null, currency: null, salePrice: null, sellerCost: null, marginAmount: margin);
        return transaction;
    }

    /// <summary>
    /// Builds an intragroup dividend dated on the last day of the year.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="payer">The company paying.</param>
    /// <param name="receiver">The company receiving.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="incomeAccountId">The income account of the receiver.</param>
    /// <param name="equityAccountId">The equity account of the payer.</param>
    /// <returns>The dividend.</returns>
    public static IntragroupDividend Dividend(ConsolidationGroup group, Guid payer, Guid receiver, decimal amount, Guid incomeAccountId, Guid equityAccountId)
    {
        ArgumentNullException.ThrowIfNull(group);
        return new IntragroupDividend(group.Id, payer, receiver, PeriodEnd, amount, incomeAccountId, equityAccountId);
    }

    /// <summary>
    /// Builds inputs with a parent in euro, a subsidiary in dollars and one of each kind of input: mapping, relation, acquisition, dividend and transaction.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <returns>The inputs.</returns>
    public static ConsolidationInputs Rich(ConsolidationGroup group)
    {
        ArgumentNullException.ThrowIfNull(group);
        var parent = Guid.NewGuid();
        var sub = Guid.NewGuid();
        var investment = Guid.NewGuid();
        var capital = Guid.NewGuid();
        var income = Guid.NewGuid();
        var equity = Guid.NewGuid();
        var asset = Guid.NewGuid();
        var profit = Guid.NewGuid();
        var parentMember = Member(group, parent);
        parentMember.MarkParent(true);
        var members = new[]
        {
            Input(parentMember, "Parent", "EUR", [Account(investment, "1800", "asset", 1000m), Account(income, "4200", "revenue", -50m), Account(profit, "4000", "revenue", -300m)]),
            Input(Member(group, sub, 80m), "Sub", "USD", [Account(capital, "3000", "equity", -1000m), Account(equity, "3200", "equity", 50m), Account(asset, "1400", "asset", 800m)], closing: 0.9m, average: 0.8m),
        };
        var acquisition = Acquisition(group, sub, new DateOnly(2025, 1, 1), 1000m, 1500m);
        var fairValue = new ConsolidationFairValueAdjustment(acquisition.Id, "FV", null, ConsolidationVocabulary.AdjustmentAsset, 100m, 5);
        var impairment = new ConsolidationGoodwillImpairment(acquisition.Id, 2026, 10m);
        return Inputs(
            group,
            members,
            [new ConsolidationAccountMapping(group.Id, parent, investment, "G-INV", "Group investment")],
            [Relation(group, parent, sub, ConsolidationVocabulary.MappingInvestmentEquity, investment, capital)],
            [new AcquisitionInput(acquisition, [fairValue], [impairment], 1m)],
            [Dividend(group, sub, parent, 50m, income, equity)],
            [new TransactionInput(Transaction(group, parent, sub, ConsolidationVocabulary.AssetInventory, asset, profit, 40m), 1m)]);
    }

    /// <summary>
    /// Builds the sum of the net debits and credits of the lines of the adjustments of a workspace.
    /// </summary>
    /// <param name="workspace">The workspace.</param>
    /// <returns>The sum of the net amounts.</returns>
    public static decimal NetOfAdjustments(ConsolidationWorkspace workspace)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        return workspace.Adjustments.SelectMany(a => a.Lines).Sum(l => l.Net);
    }
}
