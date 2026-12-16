// <copyright file="AssetLifecycleHelperTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.Lifecycle;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.AssetManagement;

/// <summary>The small helpers of the asset lifecycle: numbering, metadata, valuation figures and the status guards.</summary>
public sealed class AssetLifecycleHelperTests
{
    [Fact]
    public void Numbers_CarryThePrefixTheDateAndARandomSuffix()
    {
        var first = AssetNumbering.Dated("VAL", new DateTime(2026, 5, 6, 0, 0, 0, DateTimeKind.Utc));
        var second = AssetNumbering.Dated("VAL", new DateTime(2026, 5, 6, 0, 0, 0, DateTimeKind.Utc));

        Assert.Matches("^VAL-20260506-[A-Z0-9]{6}$", first);
        Assert.NotEqual(first, second);
        Assert.Throws<ArgumentException>(() => AssetNumbering.Dated(" ", DateTime.UtcNow));
    }

    [Fact]
    public void Metadata_IsReadAndWrittenAsJson()
    {
        var json = AssetMetadata.Set(null, "months", 12);
        json = AssetMetadata.Set(json, "posted", true);

        Assert.Equal(12, AssetMetadata.ReadInt(json, "months"));
        Assert.True(AssetMetadata.ReadBool(json, "posted", fallback: false));
        Assert.Equal(0, AssetMetadata.ReadInt(json, "missing"));
        Assert.True(AssetMetadata.ReadBool(json, "missing", fallback: true));
        Assert.Equal(0, AssetMetadata.ReadInt("not json", "months"));
        Assert.Equal(0, AssetMetadata.ReadInt("[1]", "months"));
        Assert.Equal(0, AssetMetadata.ReadInt(null, "months"));
        Assert.False(AssetMetadata.ReadBool("  ", "posted", fallback: false));
        Assert.Contains("\"posted\":true", AssetMetadata.Set("broken", "posted", true), StringComparison.Ordinal);
        Assert.Throws<ArgumentNullException>(() => AssetMetadata.ReadInt("{}", null!));
        Assert.Throws<ArgumentNullException>(() => AssetMetadata.ReadBool("{}", null!, fallback: false));
        Assert.Throws<ArgumentNullException>(() => AssetMetadata.Set("{}", null!, 1));
        Assert.Throws<ArgumentNullException>(() => AssetMetadata.Set("{}", "key", null!));
    }

    [Fact]
    public void Impairment_SplitsTheLossBetweenTheReserveAndTheProfitAndLoss()
    {
        var asset = new ManagedAsset { CarryingAmount = 1000m, RevaluationSurplusTotal = 150m };

        var figures = ValuationFigures.Compute(asset, "impairment", fairValue: 0m, recoverableAmount: 700m);

        Assert.Equal((1000m, 700m, -300m, -150m, 150m), (figures.Before, figures.After, figures.Adjustment, figures.Reserve, figures.ProfitLoss));
        Assert.Throws<FieldRuleViolationException>(() => ValuationFigures.Compute(asset, "impairment", 0m, 1000m));
        Assert.Throws<FieldRuleViolationException>(() => ValuationFigures.Compute(asset, "impairment", 0m, 1200m));
    }

    [Fact]
    public void Revaluation_RecoversTheImpairmentFirst()
    {
        var asset = new ManagedAsset { CarryingAmount = 700m, ImpairmentLossTotal = 100m, RevaluationSurplusTotal = 50m };

        var up = ValuationFigures.Compute(asset, "revaluation", fairValue: 900m, recoverableAmount: 0m);
        var down = ValuationFigures.Compute(asset, "revaluation", fairValue: 600m, recoverableAmount: 0m);

        Assert.Equal((700m, 900m, 200m, 100m, 100m), (up.Before, up.After, up.Adjustment, up.Reserve, up.ProfitLoss));
        Assert.Equal((600m, -100m, -50m, 50m), (down.After, down.Adjustment, down.Reserve, down.ProfitLoss));
        Assert.Throws<ArgumentNullException>(() => ValuationFigures.Compute(null!, "revaluation", 1m, 1m));
        Assert.Throws<ArgumentNullException>(() => ValuationFigures.Compute(asset, null!, 1m, 1m));
        Assert.Throws<FieldRuleViolationException>(() => ValuationFigures.Compute(asset, "revaluation", 700m, 0m));
    }

    [Fact]
    public void Guards_RefuseALockedClosedOrUncapitalizedAsset()
    {
        var locked = new ManagedAsset { AssetNumber = "AST-1", IsLocked = true };
        var closed = new ManagedAsset { AssetNumber = "AST-2", Status = AssetStatuses.Disposed };
        var registered = new ManagedAsset { AssetNumber = "AST-3", Status = AssetStatuses.Registered };
        var capitalized = new ManagedAsset { AssetNumber = "AST-4", Status = AssetStatuses.Capitalized };

        Assert.Throws<BusinessRuleViolationException>(() => AssetGuards.EnsureUnlocked(locked));
        Assert.Throws<BusinessRuleViolationException>(() => AssetGuards.EnsureOpen(closed));
        Assert.Throws<BusinessRuleViolationException>(() => AssetGuards.EnsureCapitalized(registered));
        AssetGuards.EnsureUnlocked(capitalized);
        AssetGuards.EnsureOpen(capitalized);
        AssetGuards.EnsureCapitalized(capitalized);
    }

    [Fact]
    public void Ledgers_AreNormalized()
        => Assert.Equal(("statutory", "statutory", "tax", "tax"), (AssetLedgers.Normalize(null), AssetLedgers.Normalize("civil"), AssetLedgers.Normalize("fiscal"), AssetLedgers.Normalize("tax")));

    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("asset_management_asset_closed", AssetManagementErrors.AssetClosed("A", "sold").Code);
        Assert.Equal("asset_management_asset_not_capitalized", AssetManagementErrors.AssetNotCapitalized("A", "registered").Code);
        Assert.Equal("asset_management_asset_already_capitalized", AssetManagementErrors.AssetAlreadyCapitalized("A", "sold").Code);
        Assert.Equal("asset_management_not_commissionable", AssetManagementErrors.NotCommissionable("registered").Code);
        Assert.Equal("asset_management_no_impairment_to_reverse", AssetManagementErrors.NoImpairmentToReverse("A").Code);
        Assert.Equal("asset_management_recoverable_not_above_carrying", AssetManagementErrors.RecoverableNotAboveCarrying().Code);
        Assert.Equal("asset_management_no_impairment_loss", AssetManagementErrors.NoImpairmentLoss().Code);
        Assert.Equal("asset_management_nothing_to_revalue", AssetManagementErrors.NothingToRevalue().Code);
        Assert.Equal("asset_management_sales_invoice_not_found", AssetManagementErrors.SalesInvoiceNotFound().Code);
        Assert.Equal("asset_management_unsupported_ledger_type", AssetManagementErrors.UnsupportedLedgerType("x").Code);
        Assert.Equal("asset_management_salvage_exceeds_capitalized_cost", AssetManagementErrors.SalvageExceedsCapitalizedCost().Code);
    }
}
