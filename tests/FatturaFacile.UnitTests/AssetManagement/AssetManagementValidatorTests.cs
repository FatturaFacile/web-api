// <copyright file="AssetManagementValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.AssetManagement.Categories;
using FatturaFacile.Application.AssetManagement.Classes;
using FatturaFacile.Application.AssetManagement.Locations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.AssetManagement;

/// <summary>The validators of the asset management module, with the lookups answering "found" or "not found".</summary>
public sealed class AssetManagementValidatorTests
{
    [Fact]
    public async Task CategoryValidators_RefuseATakenCodeAndAnUnknownParent()
    {
        var taken = Repository<AssetCategory>(exists: true);
        var free = Repository<AssetCategory>(exists: false);
        var body = new CreateCategoryCommand { Code = new Optional<string?>("MAC"), Name = new Optional<string?>("Machines"), ParentId = new Optional<Guid?>(Guid.NewGuid()) };

        var refused = await new CreateCategoryCommandValidator(taken.Object).ValidateAsync(body);
        var accepted = await new CreateCategoryCommandValidator(free.Object).ValidateAsync(body with { ParentId = default });
        var ownParent = Guid.NewGuid();
        var self = await new UpdateCategoryCommandValidator(free.Object).ValidateAsync(new UpdateCategoryCommand { Id = ownParent, ParentId = new Optional<Guid?>(ownParent) });
        var changed = await new UpdateCategoryCommandValidator(taken.Object).ValidateAsync(new UpdateCategoryCommand { Id = Guid.NewGuid(), Code = new Optional<string?>("MAC") });
        var missing = await new UpdateCategoryCommandValidator(free.Object).ValidateAsync(new UpdateCategoryCommand { Id = Guid.NewGuid(), ParentId = new Optional<Guid?>(Guid.NewGuid()) });

        Assert.Equal(["code"], refused.Errors.Select(e => e.PropertyName));
        Assert.True(accepted.IsValid);
        Assert.True(self.IsValid);
        Assert.Equal(["code"], changed.Errors.Select(e => e.PropertyName));
        Assert.Equal(["parent_id"], missing.Errors.Select(e => e.PropertyName));
        Assert.Throws<ArgumentNullException>(() => new CreateCategoryCommandValidator(null!));
        Assert.Throws<ArgumentNullException>(() => new UpdateCategoryCommandValidator(null!));
    }

    [Fact]
    public async Task CategoryLookups_ReportAnUnknownParent()
    {
        var found = new Mock<IRepository<AssetCategory>>();
        _ = found.SetupSequence(r => r.AnyAsync(It.IsAny<Expression<Func<AssetCategory, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false).ReturnsAsync(false);

        var result = await new CreateCategoryCommandValidator(found.Object).ValidateAsync(new CreateCategoryCommand { Code = new Optional<string?>("MAC"), Name = new Optional<string?>("Machines"), ParentId = new Optional<Guid?>(Guid.NewGuid()) });

        Assert.Equal(["parent_id"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task ClassValidator_RequiresTheFields_AndRefusesATakenCode()
    {
        var taken = Repository<AssetClass>(exists: true);
        var free = Repository<AssetClass>(exists: false);

        var empty = await new CreateClassCommandValidator(free.Object).ValidateAsync(new CreateClassCommand());
        var wrong = await new CreateClassCommandValidator(free.Object).ValidateAsync(new CreateClassCommand
        {
            Code = new Optional<string?>(new string('c', 61)),
            Name = new Optional<string?>(new string('n', 151)),
            Criticality = new Optional<string?>("extreme"),
            DefaultMaintenanceIntervalDays = new Optional<int?>(3651),
        });
        var duplicate = await new CreateClassCommandValidator(taken.Object).ValidateAsync(new CreateClassCommand { Code = new Optional<string?>("PUMP"), Name = new Optional<string?>("Pumps") });
        var valid = await new CreateClassCommandValidator(free.Object).ValidateAsync(new CreateClassCommand { Code = new Optional<string?>("PUMP"), Name = new Optional<string?>("Pumps"), Criticality = new Optional<string?>("high"), DefaultMaintenanceIntervalDays = new Optional<int?>(90) });

        Assert.Equal(["code", "name"], empty.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal(["code", "criticality", "default_maintenance_interval_days", "name"], wrong.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal(["code"], duplicate.Errors.Select(e => e.PropertyName));
        Assert.True(valid.IsValid);
        Assert.Throws<ArgumentNullException>(() => new CreateClassCommandValidator(null!));
    }

    [Fact]
    public async Task LocationValidators_RefuseATakenCode_AnUnknownParentAndAnUnknownWarehouse()
    {
        var taken = Repository<AssetLocation>(exists: true);
        var free = Repository<AssetLocation>(exists: false);
        var warehouses = Repository<Warehouse>(exists: false);
        var known = Repository<Warehouse>(exists: true);
        var body = new CreateLocationCommand { Code = new Optional<string?>("HQ"), Name = new Optional<string?>("Head office"), ParentId = new Optional<Guid?>(Guid.NewGuid()), WarehouseId = new Optional<Guid?>(Guid.NewGuid()) };

        var refused = await new CreateLocationCommandValidator(taken.Object, known.Object).ValidateAsync(body);
        var missing = await new CreateLocationCommandValidator(free.Object, warehouses.Object).ValidateAsync(body);
        var accepted = await new CreateLocationCommandValidator(free.Object, known.Object).ValidateAsync(body with { ParentId = default });
        var changed = await new UpdateLocationCommandValidator(free.Object, warehouses.Object).ValidateAsync(new UpdateLocationCommand { Id = Guid.NewGuid(), Name = new Optional<string?>(null) });
        var selfParent = Guid.NewGuid();
        var own = await new UpdateLocationCommandValidator(free.Object, known.Object).ValidateAsync(new UpdateLocationCommand { Id = selfParent, ParentId = new Optional<Guid?>(selfParent) });

        Assert.Equal(["code"], refused.Errors.Select(e => e.PropertyName));
        Assert.Equal(["parent_id", "warehouse_id"], missing.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.True(accepted.IsValid);
        Assert.Equal(["name"], changed.Errors.Select(e => e.PropertyName));
        Assert.True(own.IsValid);
        Assert.Throws<ArgumentNullException>(() => new CreateLocationCommandValidator(null!, known.Object));
        Assert.Throws<ArgumentNullException>(() => new CreateLocationCommandValidator(free.Object, null!));
        Assert.Throws<ArgumentNullException>(() => new UpdateLocationCommandValidator(null!, known.Object));
        Assert.Throws<ArgumentNullException>(() => new UpdateLocationCommandValidator(free.Object, null!));
    }

    [Fact]
    public async Task AcquireValidator_ChecksTheFormAndTheReferences()
    {
        var unknown = Lookups(exists: false, tenant: Guid.NewGuid());
        var known = Lookups(exists: true, tenant: Guid.NewGuid());
        var noTenant = Lookups(exists: true, tenant: null);

        var empty = await new AcquireAssetCommandValidator(known).ValidateAsync(new AcquireAssetCommand());
        var wrong = await new AcquireAssetCommandValidator(known).ValidateAsync(new AcquireAssetCommand
        {
            SourceType = new Optional<string?>("sales_order"),
            SourceId = new Optional<Guid?>(Guid.NewGuid()),
            CategoryId = new Optional<Guid?>(Guid.NewGuid()),
            Name = new Optional<string?>(new string('n', 256)),
            SerialNumber = new Optional<string?>(new string('s', 101)),
            SalvageValue = new Optional<decimal?>(1.234m),
            UsefulLifeYears = new Optional<int?>(101),
            FiscalJurisdiction = new Optional<string?>("FR"),
            FiscalSectorCode = new Optional<string?>(new string('f', 41)),
            IncentiveRegime = new Optional<string?>("magic"),
            IncentiveRatePercent = new Optional<decimal?>(501m),
            IncentiveInstallmentYears = new Optional<int?>(21),
        });
        var unknownReferences = await new AcquireAssetCommandValidator(unknown).ValidateAsync(Reference());
        var notMember = await new AcquireAssetCommandValidator(noTenant).ValidateAsync(Reference() with { AssetClassId = default, LocationId = default, CostCenterId = default, FiscalRateId = default });
        var valid = await new AcquireAssetCommandValidator(known).ValidateAsync(Reference());

        Assert.Equal(["category_id", "source_id", "source_type"], empty.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal(["fiscal_jurisdiction", "fiscal_sector_code", "incentive_installment_years", "incentive_rate_percent", "incentive_regime", "name", "salvage_value", "serial_number", "source_type", "useful_life_years"], wrong.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal(["asset_class_id", "category_id", "cost_center_id", "custodian_user_id", "fiscal_rate_id", "location_id"], unknownReferences.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal(["custodian_user_id"], notMember.Errors.Select(e => e.PropertyName));
        Assert.True(valid.IsValid);
        Assert.Throws<ArgumentNullException>(() => new AcquireAssetCommandValidator(null!));
    }

    [Fact]
    public async Task AssetReferenceLookups_RefuseNullArguments()
    {
        var lookups = Lookups(exists: true, tenant: Guid.NewGuid());

        await Assert.ThrowsAsync<ArgumentNullException>(() => lookups.CheckAsync(null!, new AcquireAssetCommand(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => lookups.CheckAsync([], null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => lookups.CheckClassAsync(null!, null, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAssetValidator_ChecksTheFieldsSent()
    {
        var unknown = Lookups(exists: false, tenant: Guid.NewGuid());
        var known = Lookups(exists: true, tenant: Guid.NewGuid());

        var untouched = await new UpdateAssetCommandValidator(known).ValidateAsync(new UpdateAssetCommand { Id = Guid.NewGuid() });
        var blank = await new UpdateAssetCommandValidator(known).ValidateAsync(new UpdateAssetCommand { Name = new Optional<string?>(null), Condition = new Optional<string?>(null), ReplacementCost = new Optional<decimal?>(null) });
        var wrong = await new UpdateAssetCommandValidator(unknown).ValidateAsync(new UpdateAssetCommand
        {
            Name = new Optional<string?>(new string('n', 256)),
            Description = new Optional<string?>(new string('d', 5001)),
            SerialNumber = new Optional<string?>(new string('s', 101)),
            BarcodeTag = new Optional<string?>(new string('b', 101)),
            Condition = new Optional<string?>("broken"),
            AssetClassId = new Optional<Guid?>(Guid.NewGuid()),
            ReplacementCost = new Optional<decimal?>(-5m),
            WarrantyProvider = new Optional<string?>(new string('w', 151)),
            InsuranceProvider = new Optional<string?>(new string('i', 151)),
            InsurancePolicyNumber = new Optional<string?>(new string('p', 101)),
            InsuredValue = new Optional<decimal?>(1.234m),
        });
        var valid = await new UpdateAssetCommandValidator(known).ValidateAsync(new UpdateAssetCommand
        {
            Name = new Optional<string?>("Press"),
            Condition = new Optional<string?>("good"),
            ReplacementCost = new Optional<decimal?>(10m),
            AssetClassId = new Optional<Guid?>(Guid.NewGuid()),
            Specifications = new Optional<IReadOnlyDictionary<string, JsonElement>?>(new Dictionary<string, JsonElement>()),
        });

        Assert.True(untouched.IsValid);
        Assert.Equal(["condition", "name", "replacement_cost"], blank.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal(["asset_class_id", "barcode_tag", "condition", "description", "insurance_policy_number", "insurance_provider", "insured_value", "name", "replacement_cost", "serial_number", "warranty_provider"], wrong.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.True(valid.IsValid);
        Assert.Throws<ArgumentNullException>(() => new UpdateAssetCommandValidator(null!));
    }

    [Fact]
    public async Task TagsValidator_ChecksTheListOfAssets()
    {
        var found = Repository<ManagedAsset>(exists: true);
        var missing = Repository<ManagedAsset>(exists: false);
        var id = Guid.NewGuid().ToString();
        var many = Enumerable.Range(0, 201).Select(_ => Guid.NewGuid().ToString()).ToList();

        var none = await new GetAssetTagsQueryValidator(found.Object).ValidateAsync(new GetAssetTagsQuery());
        var empty = await new GetAssetTagsQueryValidator(found.Object).ValidateAsync(new GetAssetTagsQuery { AssetIds = new Optional<IReadOnlyList<string>?>([]) });
        var tooMany = await new GetAssetTagsQueryValidator(found.Object).ValidateAsync(new GetAssetTagsQuery { AssetIds = new Optional<IReadOnlyList<string>?>(many) });
        var notUuid = await new GetAssetTagsQueryValidator(found.Object).ValidateAsync(new GetAssetTagsQuery { AssetIds = new Optional<IReadOnlyList<string>?>(["nope"]) });
        var unknown = await new GetAssetTagsQueryValidator(missing.Object).ValidateAsync(new GetAssetTagsQuery { AssetIds = new Optional<IReadOnlyList<string>?>([id]) });
        var valid = await new GetAssetTagsQueryValidator(found.Object).ValidateAsync(new GetAssetTagsQuery { AssetIds = new Optional<IReadOnlyList<string>?>([id]) });

        Assert.Equal(["asset_ids"], none.Errors.Select(e => e.PropertyName));
        Assert.Equal(["asset_ids"], empty.Errors.Select(e => e.PropertyName));
        Assert.Contains("asset_ids", tooMany.Errors.Select(e => e.PropertyName));
        Assert.Equal(["asset_ids.0"], notUuid.Errors.Select(e => e.PropertyName));
        Assert.Equal(["asset_ids.0"], unknown.Errors.Select(e => e.PropertyName));
        Assert.True(valid.IsValid);
        Assert.Throws<ArgumentNullException>(() => new GetAssetTagsQueryValidator(null!));
    }

    private static AcquireAssetCommand Reference() => new()
    {
        SourceType = new Optional<string?>("passive_invoice_line"),
        SourceId = new Optional<Guid?>(Guid.NewGuid()),
        CategoryId = new Optional<Guid?>(Guid.NewGuid()),
        AssetClassId = new Optional<Guid?>(Guid.NewGuid()),
        LocationId = new Optional<Guid?>(Guid.NewGuid()),
        CustodianUserId = new Optional<Guid?>(Guid.NewGuid()),
        CostCenterId = new Optional<Guid?>(Guid.NewGuid()),
        FiscalRateId = new Optional<Guid?>(Guid.NewGuid()),
    };

    private static Mock<IRepository<T>> Repository<T>(bool exists)
        where T : class, FatturaFacile.Domain.Primitives.IEntity
    {
        var repository = new Mock<IRepository<T>>();
        _ = repository.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<T, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(exists);
        return repository;
    }

    private static AssetReferenceLookups Lookups(bool exists, Guid? tenant)
    {
        var provider = new Mock<ITenantProvider>();
        _ = provider.SetupGet(p => p.TenantId).Returns(tenant);
        return new AssetReferenceLookups(
            Repository<AssetCategory>(exists).Object,
            Repository<AssetClass>(exists).Object,
            Repository<AssetLocation>(exists).Object,
            Repository<TenantMembership>(exists).Object,
            Repository<CostCenter>(exists).Object,
            Repository<FiscalDepreciationRate>(exists).Object,
            provider.Object);
    }
}
