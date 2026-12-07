// <copyright file="ConsolidationFingerprintTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationFingerprintTests
{
    private readonly ConsolidationGroup _group = ConsolidationEngineFixtures.Group();

    [Fact]
    public void Compute_IsStableForTheSameInputs()
    {
        var inputs = ConsolidationEngineFixtures.Rich(_group);

        var first = ConsolidationFingerprint.Compute(inputs);
        var second = ConsolidationFingerprint.Compute(inputs);

        Assert.Equal(first, second);
        Assert.Equal(64, first.Length);
        Assert.All(first, c => Assert.True(char.IsAsciiHexDigitLower(c)));
    }

    [Fact]
    public void Compute_IgnoresTheDescriptiveTexts()
    {
        var inputs = ConsolidationEngineFixtures.Rich(_group);
        var before = ConsolidationFingerprint.Compute(inputs);

        _group.Rename("Another name");
        _group.Annotate("Some notes");
        var renamed = inputs with { Members = [.. inputs.Members.Select(m => m with { Name = "Renamed " + m.Name })] };

        Assert.Equal(before, ConsolidationFingerprint.Compute(renamed));
    }

    [Fact]
    public void Compute_IsDifferentForTwoEmptyGroups()
    {
        var other = ConsolidationEngineFixtures.Group();

        Assert.NotEqual(
            ConsolidationFingerprint.Compute(ConsolidationEngineFixtures.Inputs(_group, [])),
            ConsolidationFingerprint.Compute(ConsolidationEngineFixtures.Inputs(other, [])));
    }

    [Fact]
    public void Compute_ChangesWithEveryInputOfTheConsolidation()
    {
        var inputs = ConsolidationEngineFixtures.Rich(_group);
        var seen = new HashSet<string>(StringComparer.Ordinal) { ConsolidationFingerprint.Compute(inputs) };

        foreach (var (name, change) in Changes())
        {
            inputs = change(inputs);
            Assert.True(seen.Add(ConsolidationFingerprint.Compute(inputs)), "The fingerprint ignores: " + name);
        }
    }

    [Fact]
    public void Compute_RejectsNullInputs() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidationFingerprint.Compute(null!));

    private static ConsolidationInputs WithMember(ConsolidationInputs inputs, int index, Func<ConsolidationMemberInput, ConsolidationMemberInput> change) =>
        inputs with { Members = [.. inputs.Members.Select((m, i) => i == index ? change(m) : m)] };

    private static ConsolidationInputs Reconfigure(ConsolidationInputs inputs, decimal? ownership = null, string? method = null, Guid? holder = null, int? offset = null, string? basis = null, decimal? taxRate = null)
    {
        var member = inputs.Members[1].Member;
        member.Reconfigure(
            ownership ?? member.OwnershipPercentage,
            method ?? member.ConsolidationMethod,
            holder ?? member.HolderTenantId,
            offset ?? member.FiscalYearOffsetMonths,
            basis ?? member.ConsolidationBasis,
            taxRate ?? member.TaxRate);
        return inputs;
    }

    private static void Acquire(ConsolidationInputs inputs, decimal? cost = null, decimal? percentage = null, string? currency = null, decimal? charges = null, int? release = null)
    {
        var acquisition = inputs.Acquisitions[0].Acquisition;
        acquisition.Describe(
            cost ?? acquisition.Cost,
            percentage ?? acquisition.AcquiredPercentage,
            currency ?? acquisition.InputCurrency,
            charges ?? acquisition.ExpectedFutureCharges,
            release ?? acquisition.ProvisionReleaseYears);
    }

    private static void Transact(ConsolidationInputs inputs, string? currency = null, decimal? margin = null)
    {
        var transaction = inputs.Transactions[0].Transaction;
        transaction.Describe(transaction.RelationId, transaction.Description, currency ?? transaction.Currency, transaction.SalePrice, transaction.SellerCost, margin ?? transaction.MarginAmount);
    }

    private static void Track(ConsolidationInputs inputs, decimal? remaining = null, decimal? opening = null, int? life = null, Guid? depreciation = null)
    {
        var transaction = inputs.Transactions[0].Transaction;
        transaction.Track(
            remaining ?? transaction.RemainingPercentage,
            opening ?? transaction.OpeningRemainingPercentage,
            life ?? transaction.UsefulLifeYears,
            depreciation ?? transaction.DepreciationAccountId);
    }

    private static ConsolidationInputs Apply(ConsolidationInputs inputs, Action change)
    {
        change();
        return inputs;
    }

    private IEnumerable<(string Name, Func<ConsolidationInputs, ConsolidationInputs> Change)> Changes()
    {
        yield return ("group currency", i => Apply(i, () => _group.ChangeCurrency("GBP")));
        yield return ("translation reserve code", i => Apply(i, () => _group.SetAccountCodes("T1", _group.ConsolidationDifferenceCode, _group.EquityMethodResultCode, _group.EquityMethodReserveCode)));
        yield return ("difference code", i => Apply(i, () => _group.SetAccountCodes(_group.TranslationReserveCode, "T2", _group.EquityMethodResultCode, _group.EquityMethodReserveCode)));
        yield return ("equity result code", i => Apply(i, () => _group.SetAccountCodes(_group.TranslationReserveCode, _group.ConsolidationDifferenceCode, "T3", _group.EquityMethodReserveCode)));
        yield return ("equity reserve code", i => Apply(i, () => _group.SetAccountCodes(_group.TranslationReserveCode, _group.ConsolidationDifferenceCode, _group.EquityMethodResultCode, "T4")));
        yield return ("difference policy", i => Apply(i, () => Policies(ConsolidationVocabulary.PostToDifferenceAccount, _group.GoodwillMethod, _group.FairValueFirstYearRule, _group.GoodwillTranslation, _group.NegativeGoodwillTreatment)));
        yield return ("goodwill method", i => Apply(i, () => Policies(_group.EliminationDifferencePolicy, ConsolidationVocabulary.GoodwillStraightLine, _group.FairValueFirstYearRule, _group.GoodwillTranslation, _group.NegativeGoodwillTreatment)));
        yield return ("first year rule", i => Apply(i, () => Policies(_group.EliminationDifferencePolicy, _group.GoodwillMethod, ConsolidationVocabulary.FullYear, _group.GoodwillTranslation, _group.NegativeGoodwillTreatment)));
        yield return ("goodwill translation", i => Apply(i, () => Policies(_group.EliminationDifferencePolicy, _group.GoodwillMethod, _group.FairValueFirstYearRule, ConsolidationVocabulary.Closing, _group.NegativeGoodwillTreatment)));
        yield return ("negative goodwill", i => Apply(i, () => Policies(_group.EliminationDifferencePolicy, _group.GoodwillMethod, _group.FairValueFirstYearRule, _group.GoodwillTranslation, ConsolidationVocabulary.ImmediateIncome)));
        yield return ("amortisation years", i => Apply(i, () => _group.SetGoodwillAmortisationYears(7)));
        yield return ("mapping required", i => Apply(i, () => _group.SetMappingRequired(required: true)));
        yield return ("deferred tax flag", i => Apply(i, () => _group.SetUnrealisedProfitTax(deferredTax: true, taxRate: null)));
        yield return ("deferred tax rate", i => Apply(i, () => _group.SetUnrealisedProfitTax(deferredTax: true, taxRate: 24m)));
        yield return ("synthetic role code", i => Apply(i, () => _group.OverrideSyntheticAccounts(new Dictionary<string, string?> { [ConsolidationVocabulary.RoleGoodwill] = "X-GW" })));
        yield return ("synthetic code value", i => Apply(i, () => _group.OverrideSyntheticAccounts(new Dictionary<string, string?> { [ConsolidationVocabulary.RoleGoodwill] = "Y-GW" })));
        yield return ("another synthetic role", i => Apply(i, () => _group.OverrideSyntheticAccounts(new Dictionary<string, string?> { [ConsolidationVocabulary.RoleDeferredTax] = "X-DTA" })));
        yield return ("fiscal period", i => i with { FiscalPeriodId = Guid.NewGuid() });
        yield return ("year start", i => i with { YearStart = i.YearStart.AddDays(1) });
        yield return ("period start", i => i with { PeriodStart = i.PeriodStart.AddDays(1) });
        yield return ("period end", i => i with { PeriodEnd = i.PeriodEnd.AddDays(-1) });
        yield return ("ownership", i => Reconfigure(i, ownership: 70m));
        yield return ("method", i => Reconfigure(i, method: ConsolidationVocabulary.MethodProportional));
        yield return ("holder", i => Reconfigure(i, holder: Guid.NewGuid()));
        yield return ("fiscal offset", i => Reconfigure(i, offset: -3));
        yield return ("basis", i => Reconfigure(i, basis: ConsolidationVocabulary.BasisInterimTwelveMonths));
        yield return ("member tax rate", i => Reconfigure(i, taxRate: 21m));
        yield return ("parent flag", i => Apply(i, () => i.Members[0].Member.MarkParent(false)));
        yield return ("closing rate", i => WithMember(i, 1, m => m with { ClosingRate = 0.95m }));
        yield return ("average rate", i => WithMember(i, 1, m => m with { AverageRate = 0.85m }));
        yield return ("ledger currency", i => WithMember(i, 1, m => m with { Ledger = m.Ledger with { Currency = "CHF" } }));
        yield return ("account net", i => WithMember(i, 1, m => m with { Ledger = m.Ledger with { Accounts = [.. m.Ledger.Accounts.Select((a, n) => n == 0 ? a with { Net = a.Net - 1m } : a)] } }));
        yield return ("account type", i => WithMember(i, 1, m => m with { Ledger = m.Ledger with { Accounts = [.. m.Ledger.Accounts.Select((a, n) => n == 0 ? a with { AccountType = "liability" } : a)] } }));
        yield return ("account id", i => WithMember(i, 1, m => m with { Ledger = m.Ledger with { Accounts = [.. m.Ledger.Accounts.Select((a, n) => n == 0 ? a with { AccountId = Guid.NewGuid() } : a)] } }));
        yield return ("extra account", i => WithMember(i, 1, m => m with { Ledger = m.Ledger with { Accounts = [.. m.Ledger.Accounts, ConsolidationEngineFixtures.Account(Guid.NewGuid(), "9999", "asset", 1m)] } }));
        yield return ("mapping", i => i with { Mappings = [.. i.Mappings, new ConsolidationAccountMapping(_group.Id, i.Members[0].Member.MemberTenantId, Guid.NewGuid(), "G-2", groupAccountName: null)] });
        yield return ("mapping code", i => i with { Mappings = [new ConsolidationAccountMapping(_group.Id, i.Mappings[0].MemberTenantId, i.Mappings[0].AccountId, "G-3", i.Mappings[0].GroupAccountName)] });
        yield return ("mapping name", i => i with { Mappings = [new ConsolidationAccountMapping(_group.Id, i.Mappings[0].MemberTenantId, i.Mappings[0].AccountId, i.Mappings[0].GroupAccountCode, "Renamed")] });
        yield return ("relation tolerance", i => Apply(i, () => i.Relations[0].Relation.Describe(0.5m, currency: null, description: null)));
        yield return ("relation mapping", i => i with { Relations = [new RelationInput(i.Relations[0].Relation, [.. i.Relations[0].Mappings, new IntercompanyAccountMapping(i.Relations[0].Relation.Id, ConsolidationVocabulary.MappingRevenueCost, Guid.NewGuid(), null)])] });
        yield return ("relation account", i => i with { Relations = [new RelationInput(i.Relations[0].Relation, [i.Relations[0].Mappings[0], new IntercompanyAccountMapping(i.Relations[0].Relation.Id, ConsolidationVocabulary.MappingRevenueCost, Guid.NewGuid(), Guid.NewGuid()), .. i.Relations[0].Mappings.Skip(1)])] });
        yield return ("acquisition cost", i => Apply(i, () => Acquire(i, cost: 1600m)));
        yield return ("acquired percentage", i => Apply(i, () => Acquire(i, percentage: 90m)));
        yield return ("acquisition currency", i => Apply(i, () => Acquire(i, currency: "USD")));
        yield return ("expected charges", i => Apply(i, () => Acquire(i, charges: 5m)));
        yield return ("provision release", i => Apply(i, () => Acquire(i, release: 3)));
        yield return ("deferred tax on acquisition", i => Apply(i, () => i.Acquisitions[0].Acquisition.SetDeferredTax(recognise: true, rate: null)));
        yield return ("deferred tax acquisition rate", i => Apply(i, () => i.Acquisitions[0].Acquisition.SetDeferredTax(recognise: true, rate: 20m)));
        yield return ("acquisition rate", i => i with { Acquisitions = [i.Acquisitions[0] with { Rate = 1.1m }] });
        yield return ("fair value", i => i with { Acquisitions = [i.Acquisitions[0] with { Adjustments = [.. i.Acquisitions[0].Adjustments, new ConsolidationFairValueAdjustment(i.Acquisitions[0].Acquisition.Id, "FV2", null, ConsolidationVocabulary.AdjustmentLiability, 5m, null)] }] });
        yield return ("fair value account type", i => i with { Acquisitions = [i.Acquisitions[0] with { Adjustments = [new ConsolidationFairValueAdjustment(i.Acquisitions[0].Acquisition.Id, "FV", null, ConsolidationVocabulary.AdjustmentLiability, 100m, 5), .. i.Acquisitions[0].Adjustments.Skip(1)] }] });
        yield return ("fair value life", i => i with { Acquisitions = [i.Acquisitions[0] with { Adjustments = [new ConsolidationFairValueAdjustment(i.Acquisitions[0].Acquisition.Id, "FV", null, ConsolidationVocabulary.AdjustmentLiability, 100m, 6), .. i.Acquisitions[0].Adjustments.Skip(1)] }] });
        yield return ("impairment", i => i with { Acquisitions = [i.Acquisitions[0] with { Impairments = [.. i.Acquisitions[0].Impairments, new ConsolidationGoodwillImpairment(i.Acquisitions[0].Acquisition.Id, 2025, 5m)] }] });
        yield return ("dividend", i => i with { Dividends = [.. i.Dividends, ConsolidationEngineFixtures.Dividend(_group, i.Dividends[0].PayerTenantId, i.Dividends[0].ReceiverTenantId, 10m, i.Dividends[0].IncomeAccountId, i.Dividends[0].EquityAccountId)] });
        yield return ("transaction currency", i => Apply(i, () => Transact(i, currency: "CHF")));
        yield return ("transaction margin", i => Apply(i, () => Transact(i, margin: 60m)));
        yield return ("remaining percentage", i => Apply(i, () => Track(i, remaining: 50m)));
        yield return ("opening remaining percentage", i => Apply(i, () => Track(i, opening: 80m)));
        yield return ("useful life", i => Apply(i, () => Track(i, life: 3)));
        yield return ("depreciation account", i => Apply(i, () => Track(i, depreciation: Guid.NewGuid())));
        yield return ("transaction rate", i => i with { Transactions = [i.Transactions[0] with { Rate = 2m }] });
        yield return ("transaction", i => i with { Transactions = [.. i.Transactions, new TransactionInput(ConsolidationEngineFixtures.Transaction(_group, i.Transactions[0].Transaction.SellerTenantId, i.Transactions[0].Transaction.BuyerTenantId, ConsolidationVocabulary.AssetFixed, Guid.NewGuid(), Guid.NewGuid(), 1m), 1m)] });
    }

    private void Policies(string difference, string goodwill, string firstYear, string translation, string negative) =>
        _group.SetPolicies(difference, goodwill, firstYear, translation, negative);
}
