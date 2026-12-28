// <copyright file="AssetManagementRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application;
using FatturaFacile.Application.AssetManagement;
using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.AssetManagement.Categories;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.FiscalRates;
using FatturaFacile.Application.AssetManagement.Locations;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.AssetManagement;

/// <summary>The field rules, the formats, the incentives, the maps and the errors of the asset management module.</summary>
public sealed class AssetManagementRulesTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(cfg => cfg.AddProfile<AssetManagementMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

    [Fact]
    public void MappingProfile_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<AssetManagementMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Fact]
    public void MappingProfile_WritesDecimalStringsAndJson()
    {
        var asset = new ManagedAsset
        {
            AssetNumber = "AST-2027-00001",
            AcquisitionCost = 1200.5m,
            CapitalizedCost = 0m,
            DepreciationRatePercent = 20m,
            DecliningBalanceFactor = 2m,
            IncentiveRatePercent = 30m,
            IncentiveTaxCreditTotal = 12.345m,
            InsuredValue = 99m,
            SpecificationsJson = /*lang=json,strict*/ """{"power":"5kW"}""",
            WarrantyExpiryDate = new DateOnly(2028, 1, 2),
        };
        var plain = Mapper.Map<ManagedAssetDto>(new ManagedAsset());
        var dto = Mapper.Map<ManagedAssetDto>(asset);
        var category = Mapper.Map<AssetCategoryDto>(new AssetCategory { StatutoryRatePercent = 20m, SalvageValuePercent = 5.5m, FiscalRatePercent = 12.5m, TranslationsJson = /*lang=json,strict*/ """{"en":"Machines"}""" });
        var bare = Mapper.Map<AssetCategoryDto>(new AssetCategory());
        var rate = Mapper.Map<FiscalRateDto>(new FiscalDepreciationRate { LinearRatePercent = 3m, ImmediateExpensingThreshold = 516.46m, TranslationsJson = /*lang=json,strict*/ """{"en":"Buildings"}""" });

        Assert.Equal(("1200.50", "0.00", "20.00", "2.0000", "30.0000", "12.35", "99.00", "2028-01-02"), (dto.AcquisitionCost, dto.CapitalizedCost, dto.DepreciationRatePercent, dto.DecliningBalanceFactor, dto.IncentiveRatePercent, dto.IncentiveTaxCreditTotal, dto.InsuredValue, dto.WarrantyExpiryDate!.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)));
        Assert.Equal("5kW", dto.Specifications!.Value.GetProperty("power").GetString());
        Assert.Equal((null, null, null, "0.00"), (plain.Specifications, plain.DecliningBalanceFactor, plain.InsuredValue, plain.AcquisitionCost));
        Assert.Equal(("20.00", "5.50", "12.5000", null), (category.StatutoryRatePercent, category.SalvageValuePercent, category.FiscalRatePercent, bare.DecliningBalanceFactor));
        Assert.Equal("Machines", category.Translations!.Value.GetProperty("en").GetString());
        Assert.Null(bare.Translations);
        Assert.Equal((null, "3.0000", "516.46", string.Empty), (rate.DecliningRatePercent, rate.LinearRatePercent, rate.ImmediateExpensingThreshold, rate.LocalizedCategoryName));
    }

    [Fact]
    public void AddAssetManagement_RegistersTheScopedServices()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddAssetManagement());

        foreach (var type in new[] { typeof(AssetReferenceLookups), typeof(AssetSourceReader), typeof(AssetTagBuilder) })
        {
            Assert.Contains(services, d => d.ServiceType == type && d.Lifetime == ServiceLifetime.Scoped);
        }

        Assert.Throws<ArgumentNullException>(() => AssetManagementRegistration.AddAssetManagement(null!));
        Assert.Contains("FatturaFacile.Application.AssetManagement", ApplicationLayerRegistration.RegisteredNamespaces);
    }

    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("asset_management_category_not_found", AssetManagementErrors.CategoryNotFound().Code);
        Assert.Equal("asset_management_location_not_found", AssetManagementErrors.LocationNotFound().Code);
        Assert.Equal("asset_management_asset_not_found", AssetManagementErrors.AssetNotFound().Code);
        Assert.Equal(("asset_management_category_own_parent", "parent_id"), (AssetManagementErrors.CategoryOwnParent().Code, AssetManagementErrors.CategoryOwnParent().Field));
        Assert.Equal(("asset_management_location_own_parent", "parent_id"), (AssetManagementErrors.LocationOwnParent().Code, AssetManagementErrors.LocationOwnParent().Field));
        Assert.Equal(("asset_management_source_not_found", "source_id"), (AssetManagementErrors.SourceNotFound("x").Code, AssetManagementErrors.SourceNotFound("x").Field));
        Assert.Equal("AST-1", AssetManagementErrors.SourceAlreadyRegistered("AST-1").Parameters["number"]);
        Assert.Equal("salvage_value", AssetManagementErrors.SalvageExceedsCost().Field);
        Assert.Equal("AST-2", AssetManagementErrors.AssetLocked("AST-2").Parameters["number"]);
    }

    [Fact]
    public void FiscalIncentives_LeaveAnAssetWithoutRegimeUntouched()
    {
        var plain = new ManagedAsset { AcquisitionCost = 1000m };
        var unknown = new ManagedAsset { AcquisitionCost = 1000m, IncentiveRegime = "bogus" };

        FiscalIncentives.Apply(plain);
        FiscalIncentives.Apply(unknown);

        Assert.Equal((null, null, null), (plain.IncentiveRatePercent, plain.IncentiveInstallmentYears, plain.IncentiveTaxCreditTotal));
        Assert.Equal((null, null), (unknown.IncentiveRatePercent, unknown.IncentiveExtraDeductionBase));
        Assert.Throws<ArgumentNullException>(() => FiscalIncentives.Apply(null!));
    }

    [Theory]
    [InlineData("super_ammortamento", 30, 1, 0, 3000)]
    [InlineData("iper_ammortamento", 150, 1, 0, 15000)]
    [InlineData("transition_4_0_tangible", 20, 3, 2000, 0)]
    [InlineData("transition_4_0_intangible", 15, 3, 1500, 0)]
    [InlineData("transition_5_0", 35, 1, 3500, 0)]
    public void FiscalIncentives_UseTheStatutoryDefaultsOfTheRegime(string regime, int rate, int years, int credit, int extraBase)
    {
        var asset = new ManagedAsset { AcquisitionCost = 10000m, IncentiveRegime = regime };

        FiscalIncentives.Apply(asset);

        Assert.Equal((rate, years, credit, extraBase), ((int)asset.IncentiveRatePercent!.Value, asset.IncentiveInstallmentYears!.Value, (int)asset.IncentiveTaxCreditTotal!.Value, (int)asset.IncentiveExtraDeductionBase!.Value));
    }

    [Fact]
    public void FiscalIncentives_PreferTheRateOfTheAssetAndTheCapitalizedCost()
    {
        var asset = new ManagedAsset { AcquisitionCost = 10000m, CapitalizedCost = 5000m, IncentiveRegime = "transition_5_0", IncentiveRatePercent = 40m, IncentiveInstallmentYears = 2 };

        FiscalIncentives.Apply(asset);

        Assert.Equal((40m, 2, 2000m, 0m), (asset.IncentiveRatePercent, asset.IncentiveInstallmentYears, asset.IncentiveTaxCreditTotal, asset.IncentiveExtraDeductionBase));
    }

    [Fact]
    public void FiscalRateNames_FallBackAlongTheLanguage()
    {
        var rate = new FiscalDepreciationRate { CategoryName = "Stored", TranslationsJson = /*lang=json,strict*/ """{"it-CH":"A","de-CH":"B","fr-CH":"C","en":"D","it-IT":"E"}""" };

        Assert.Equal(["B", "E", "A", "C", "B", "E", "D", "D"], new[] { "de-CH", "it-IT", "it-CH", "fr", "de", "it", "es-ES", "en" }.Select(locale => FiscalRateNames.Localized(rate, locale)));
    }

    [Fact]
    public void FiscalRateNames_KeepTheStoredName_WhenNothingFits()
    {
        Assert.Equal("Stored", FiscalRateNames.Localized(new FiscalDepreciationRate { CategoryName = "Stored" }, "en"));
        Assert.Equal("Stored", FiscalRateNames.Localized(new FiscalDepreciationRate { CategoryName = "Stored", TranslationsJson = "[1]" }, "en"));
        Assert.Equal("Stored", FiscalRateNames.Localized(new FiscalDepreciationRate { CategoryName = "Stored", TranslationsJson = /*lang=json,strict*/ """{"en":""}""" }, "en"));
        Assert.Equal("Stored", FiscalRateNames.Localized(new FiscalDepreciationRate { CategoryName = "Stored", TranslationsJson = /*lang=json,strict*/ """{"de-CH":5}""" }, "de-CH"));
        Assert.Throws<ArgumentNullException>(() => FiscalRateNames.Localized(null!, "en"));
        Assert.Throws<ArgumentNullException>(() => FiscalRateNames.Localized(new FiscalDepreciationRate(), null!));
    }

    [Fact]
    public void AssetFormat_WritesDecimalStringsAndJson()
    {
        Assert.Equal((1.01m, "2.00", "1234.50", null), (AssetFormat.Round2(1.005m), AssetFormat.Money(2m), AssetFormat.Money(1234.5m), AssetFormat.OptionalMoney(null)));
        Assert.Equal("7.00", AssetFormat.OptionalMoney(7m));
        Assert.Equal(("0.5000", null, "0.50", "0.5000"), (AssetFormat.Rate(0.5m, 4), AssetFormat.OptionalRate(null, 2), AssetFormat.OptionalRate(0.5m, 2), AssetFormat.OptionalRate(0.5m, 4)));
        Assert.Null(AssetFormat.Json(null));
        Assert.Null(AssetFormat.Json("  "));
        Assert.Equal(JsonValueKind.Object, AssetFormat.Json(/*lang=json,strict*/ """{"a":1}""")!.Value.ValueKind);
    }

    [Fact]
    public void AccountCode_AcceptsLettersDigitsAndSeparators()
    {
        Assert.Empty(Run(failures => AssetRules.AccountCode(failures, "gl", new Optional<string?>("1600"))));
        Assert.Empty(Run(failures => AssetRules.AccountCode(failures, "gl", new Optional<string?>("A-1.2_3"))));
        Assert.Empty(Run(failures => AssetRules.AccountCode(failures, "gl", default)));
        Assert.Empty(Run(failures => AssetRules.AccountCode(failures, "gl", new Optional<string?>(null))));
        Assert.Single(Run(failures => AssetRules.AccountCode(failures, "gl", new Optional<string?>("16 00"))));
        Assert.Single(Run(failures => AssetRules.AccountCode(failures, "gl", new Optional<string?>(new string('1', 51)))));
    }

    [Fact]
    public void DecimalPlaces_ChecksThePlacesAndTheRange()
    {
        Assert.Empty(Run(failures => AssetRules.DecimalPlaces(failures, "x", default, 2, 0m, 100m)));
        Assert.Empty(Run(failures => AssetRules.DecimalPlaces(failures, "x", new Optional<decimal?>(null), 2, 0m, 100m)));
        Assert.Empty(Run(failures => AssetRules.DecimalPlaces(failures, "x", new Optional<decimal?>(12.5m), 2, 0m, 100m)));
        Assert.Equal("The x field must have 0-2 decimal places.", Run(failures => AssetRules.DecimalPlaces(failures, "x", new Optional<decimal?>(1.234m), 2, 0m, 100m)).Single().ErrorMessage);
        Assert.Single(Run(failures => AssetRules.DecimalPlaces(failures, "x", new Optional<decimal?>(-1m), 2, 0m, 100m)));
        Assert.Single(Run(failures => AssetRules.DecimalPlaces(failures, "x", new Optional<decimal?>(101m), 2, 0m, 100m)));
        Assert.Single(Run(failures => AssetRules.DecimalPlaces(failures, "x", new Optional<decimal?>(0m), 2, 0m, 100m, minExclusive: true)));
        Assert.Throws<ArgumentNullException>(() => AssetRules.DecimalPlaces(null!, "x", default, 2, 0m, 1m));
    }

    [Fact]
    public void Size_ChecksTheExactLength()
    {
        Assert.Empty(Run(failures => AssetRules.Size(failures, "country", new Optional<string?>("CH"), 2)));
        Assert.Empty(Run(failures => AssetRules.Size(failures, "country", default, 2)));
        Assert.Single(Run(failures => AssetRules.Size(failures, "country", new Optional<string?>("CHE"), 2)));
        Assert.Throws<ArgumentNullException>(() => AssetRules.Size(null!, "country", default, 2));
    }

    [Fact]
    public void CategoryRules_RequireTheCodeAndTheNameOnCreation()
    {
        var created = Run(failures => CategoryRules.Check(failures, new CreateCategoryCommand(), Presence.Required));
        var changed = Run(failures => CategoryRules.Check(failures, new UpdateCategoryCommand { Id = Guid.NewGuid() }, Presence.RequiredWhenSent));
        var blank = Run(failures => CategoryRules.Check(failures, new UpdateCategoryCommand { Name = new Optional<string?>(null) }, Presence.RequiredWhenSent));

        Assert.Equal(["code", "name"], created.Select(f => f.PropertyName).Order(StringComparer.Ordinal));
        Assert.Empty(changed);
        Assert.Equal(["name"], blank.Select(f => f.PropertyName));
        Assert.Throws<ArgumentNullException>(() => CategoryRules.Check([], null!, Presence.Required));
    }

    [Fact]
    public void CategoryRules_ReportEveryWrongField()
    {
        var command = new CreateCategoryCommand
        {
            Code = new Optional<string?>(new string('c', 61)),
            Name = new Optional<string?>(new string('n', 151)),
            AssetType = new Optional<string?>("land"),
            DepreciationMethod = new Optional<string?>("custom"),
            UsefulLifeYears = new Optional<int?>(0),
            StatutoryRatePercent = new Optional<decimal?>(100.5m),
            SalvageValuePercent = new Optional<decimal?>(1.234m),
            ProRataConvention = new Optional<string?>("weekly"),
            DecliningBalanceFactor = new Optional<decimal?>(0m),
            FiscalDepreciationMethod = new Optional<string?>("custom"),
            FiscalRatePercent = new Optional<decimal?>(0m),
            FiscalUsefulLifeYears = new Optional<int?>(101),
            FiscalProRataConvention = new Optional<string?>("weekly"),
            RateReference = new Optional<string?>(new string('r', 501)),
            GlAssetAccountCode = new Optional<string?>("a b"),
            GlAccumulatedDepreciationCode = new Optional<string?>("a b"),
            GlDepreciationExpenseCode = new Optional<string?>("a b"),
            GlImpairmentAccountCode = new Optional<string?>("a b"),
            GlRevaluationReserveCode = new Optional<string?>("a b"),
            GlDisposalGainLossCode = new Optional<string?>("a b"),
            GlDisposalLossCode = new Optional<string?>("a b"),
            GlDisposalProceedsCode = new Optional<string?>("a b"),
            GlClearingAccountCode = new Optional<string?>("a b"),
        };
        var failures = Run(f => CategoryRules.Check(f, command, Presence.Required)).Select(x => x.PropertyName).Order(StringComparer.Ordinal).ToList();

        Assert.Equal(
            ["asset_type", "code", "declining_balance_factor", "depreciation_method", "fiscal_depreciation_method", "fiscal_pro_rata_convention", "fiscal_rate_percent", "fiscal_useful_life_years", "gl_accumulated_depreciation_code", "gl_asset_account_code", "gl_clearing_account_code", "gl_depreciation_expense_code", "gl_disposal_gain_loss_code", "gl_disposal_loss_code", "gl_disposal_proceeds_code", "gl_impairment_account_code", "gl_revaluation_reserve_code", "name", "pro_rata_convention", "rate_reference", "salvage_value_percent", "statutory_rate_percent", "useful_life_years"],
            failures);
    }

    [Fact]
    public void CategoryRules_Apply_FillsTheDefaultsAndKeepsWhatIsNotSent()
    {
        var category = new AssetCategory();
        CategoryRules.Apply(category, new CreateCategoryCommand { Code = new Optional<string?>("MAC"), Name = new Optional<string?>("Machines") });

        Assert.Equal(("MAC", "Machines", 5, 60, "tangible", "straight_line", "monthly", "1600", true, true), (category.Code, category.Name, category.UsefulLifeYears, category.UsefulLifeMonths, category.AssetType, category.DepreciationMethod, category.ProRataConvention, category.GlAssetAccountCode, category.IsDepreciable, category.IsActive));

        var parent = Guid.NewGuid();
        CategoryRules.Apply(category, new UpdateCategoryCommand
        {
            Name = new Optional<string?>("Heavy machines"),
            AssetType = new Optional<string?>("intangible"),
            DepreciationMethod = new Optional<string?>("declining_balance"),
            UsefulLifeYears = new Optional<int?>(8),
            StatutoryRatePercent = new Optional<decimal?>(12.5m),
            SalvageValuePercent = new Optional<decimal?>(5m),
            ProRataConvention = new Optional<string?>("daily"),
            GlAssetAccountCode = new Optional<string?>("A1"),
            GlAccumulatedDepreciationCode = new Optional<string?>("A2"),
            GlDepreciationExpenseCode = new Optional<string?>("A3"),
            GlImpairmentAccountCode = new Optional<string?>("A4"),
            GlRevaluationReserveCode = new Optional<string?>("A5"),
            GlDisposalGainLossCode = new Optional<string?>("A6"),
            GlClearingAccountCode = new Optional<string?>("A7"),
            IsDepreciable = new Optional<bool?>(false),
            IsActive = new Optional<bool?>(false),
            ParentId = new Optional<Guid?>(parent),
            DecliningBalanceFactor = new Optional<decimal?>(2m),
            FiscalDepreciationMethod = new Optional<string?>("straight_line"),
            FiscalRatePercent = new Optional<decimal?>(20m),
            FiscalUsefulLifeYears = new Optional<int?>(5),
            FiscalProRataConvention = new Optional<string?>("full"),
            RateReference = new Optional<string?>("DM 1988"),
            GlDisposalLossCode = new Optional<string?>("L1"),
            GlDisposalProceedsCode = new Optional<string?>("P1"),
        });

        Assert.Equal(("MAC", "Heavy machines", 8, 96, "intangible", "declining_balance", 12.5m, 5m, "daily", "A1", "A7", false, false), (category.Code, category.Name, category.UsefulLifeYears, category.UsefulLifeMonths, category.AssetType, category.DepreciationMethod, category.StatutoryRatePercent, category.SalvageValuePercent, category.ProRataConvention, category.GlAssetAccountCode, category.GlClearingAccountCode, category.IsDepreciable, category.IsActive));
        Assert.Equal((parent, 2m, "straight_line", 20m, 5, "full", "DM 1988", "L1", "P1"), (category.ParentId, category.DecliningBalanceFactor, category.FiscalDepreciationMethod, category.FiscalRatePercent, category.FiscalUsefulLifeYears, category.FiscalProRataConvention, category.RateReference, category.GlDisposalLossCode, category.GlDisposalProceedsCode));

        CategoryRules.Apply(category, new UpdateCategoryCommand { ParentId = new Optional<Guid?>(null), RateReference = new Optional<string?>(null) });

        Assert.Equal((null, null, "Heavy machines"), (category.ParentId, category.RateReference, category.Name));
        Assert.Throws<ArgumentNullException>(() => CategoryRules.Apply(null!, new CreateCategoryCommand()));
        Assert.Throws<ArgumentNullException>(() => CategoryRules.Apply(category, null!));
    }

    [Fact]
    public void LocationRules_CheckTheFields_AndApplyThem()
    {
        var empty = Run(failures => LocationRules.Check(failures, new CreateLocationCommand(), Presence.Required));
        var wrongCommand = new CreateLocationCommand
        {
            Code = new Optional<string?>(new string('c', 61)),
            Name = new Optional<string?>(new string('n', 151)),
            LocationType = new Optional<string?>("garage"),
            Address = new Optional<string?>(new string('a', 256)),
            City = new Optional<string?>(new string('c', 101)),
            Country = new Optional<string?>("CHE"),
        };
        var wrong = Run(failures => LocationRules.Check(failures, wrongCommand, Presence.Required));

        Assert.Equal(["code", "name"], empty.Select(f => f.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal(["address", "city", "code", "country", "location_type", "name"], wrong.Select(f => f.PropertyName).Order(StringComparer.Ordinal));

        var location = new AssetLocation();
        var parent = Guid.NewGuid();
        var warehouse = Guid.NewGuid();
        LocationRules.Apply(location, new CreateLocationCommand { Code = new Optional<string?>("HQ"), Name = new Optional<string?>("Head office") });
        Assert.Equal(("HQ", "Head office", "facility", "IT", true, null), (location.Code, location.Name, location.LocationType, location.Country, location.IsActive, location.ParentId));

        LocationRules.Apply(location, new UpdateLocationCommand
        {
            LocationType = new Optional<string?>("room"),
            Country = new Optional<string?>("CH"),
            IsActive = new Optional<bool?>(false),
            ParentId = new Optional<Guid?>(parent),
            WarehouseId = new Optional<Guid?>(warehouse),
            Address = new Optional<string?>("Via Roma 1"),
            City = new Optional<string?>("Lugano"),
        });
        Assert.Equal(("room", "CH", false, parent, warehouse, "Via Roma 1", "Lugano"), (location.LocationType, location.Country, location.IsActive, location.ParentId, location.WarehouseId, location.Address, location.City));
        Assert.Throws<ArgumentNullException>(() => LocationRules.Check([], null!, Presence.Required));
        Assert.Throws<ArgumentNullException>(() => LocationRules.Apply(null!, new CreateLocationCommand()));
        Assert.Throws<ArgumentNullException>(() => LocationRules.Apply(location, null!));
    }

    [Fact]
    public void Lookups_ListTheAcceptedValues()
    {
        Assert.Contains("passive_invoice_line", AssetLookups.AcquisitionSources);
        Assert.Contains("purchase_order_item", AssetLookups.AcquisitionSources);
        Assert.Equal(["CH", "IT"], AssetLookups.Jurisdictions);
        Assert.Contains("transition_5_0", AssetLookups.IncentiveRegimes);
        Assert.Equal("registered", AssetStatuses.Registered);
    }

    private static List<ValidationFailure> Run(Action<ICollection<ValidationFailure>> rules)
    {
        var failures = new List<ValidationFailure>();
        rules(failures);
        return failures;
    }
}
