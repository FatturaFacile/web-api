// <copyright file="AssetManagementHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Categories;
using FatturaFacile.Application.AssetManagement.Classes;
using FatturaFacile.Application.AssetManagement.Custody;
using FatturaFacile.Application.AssetManagement.FiscalRates;
using FatturaFacile.Application.AssetManagement.Lifecycle;
using FatturaFacile.Application.AssetManagement.Locations;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.AssetManagement;

/// <summary>The handlers of the asset management module, over mocked repositories.</summary>
public sealed class AssetManagementHandlerTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(cfg => cfg.AddProfile<AssetManagementMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

    private static readonly DateTime Now = new(2027, 3, 4, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task CategoryHandlers_CreateChangeReadAndList()
    {
        var categories = Repository<AssetCategory>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var created = await new CreateCategoryCommandHandler(categories.Object, unitOfWork.Object, Mapper).Handle(new CreateCategoryCommand { Code = new Optional<string?>("MAC"), Name = new Optional<string?>("Machines") }, CancellationToken.None);
        var stored = new AssetCategory { Code = "OLD", Name = "Old" };
        _ = categories.Setup(r => r.GetByIdAsync(stored.Id, It.IsAny<CancellationToken>())).ReturnsAsync(stored);
        var changed = await new UpdateCategoryCommandHandler(categories.Object, unitOfWork.Object, Mapper).Handle(new UpdateCategoryCommand { Id = stored.Id, Name = new Optional<string?>("New") }, CancellationToken.None);
        var read = await new GetCategoryQueryHandler(categories.Object, Mapper).Handle(new GetCategoryQuery(stored.Id), CancellationToken.None);
        _ = categories.Setup(r => r.ListAsync(It.IsAny<Expression<Func<AssetCategory, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([new AssetCategory { Code = "B" }, new AssetCategory { Code = "A" }]);
        var listed = await new ListCategoriesQueryHandler(categories.Object, Mapper).Handle(new ListCategoriesQuery(), CancellationToken.None);

        Assert.Equal(("MAC", "Machines"), (created.Code, created.Name));
        Assert.Equal(("OLD", "New"), (changed.Code, changed.Name));
        Assert.Equal("New", read.Name);
        Assert.Equal(["A", "B"], listed.Select(c => c.Code));
        categories.Verify(r => r.AddAsync(It.IsAny<AssetCategory>(), It.IsAny<CancellationToken>()), Times.Once);
        categories.Verify(r => r.Update(stored), Times.Once);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task CategoryHandlers_RefuseAMissingCategoryAndAnOwnParent()
    {
        var categories = Repository<AssetCategory>();
        var stored = new AssetCategory();
        _ = categories.Setup(r => r.GetByIdAsync(stored.Id, It.IsAny<CancellationToken>())).ReturnsAsync(stored);
        var update = new UpdateCategoryCommandHandler(categories.Object, new Mock<IUnitOfWork>().Object, Mapper);

        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => update.Handle(new UpdateCategoryCommand { Id = Guid.NewGuid() }, CancellationToken.None));
        var own = await Assert.ThrowsAsync<FieldRuleViolationException>(() => update.Handle(new UpdateCategoryCommand { Id = stored.Id, ParentId = new Optional<Guid?>(stored.Id) }, CancellationToken.None));
        var absent = await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetCategoryQueryHandler(categories.Object, Mapper).Handle(new GetCategoryQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal("asset_management_category_not_found", missing.Code);
        Assert.Equal(("asset_management_category_own_parent", "parent_id"), (own.Code, own.Field));
        Assert.Equal("asset_management_category_not_found", absent.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => update.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ClassHandlers_CreateAndList()
    {
        var classes = Repository<AssetClass>();
        var created = await new CreateClassCommandHandler(classes.Object, new Mock<IUnitOfWork>().Object, Mapper).Handle(new CreateClassCommand { Code = new Optional<string?>("PUMP"), Name = new Optional<string?>("Pumps") }, CancellationToken.None);
        var customCommand = new CreateClassCommand
        {
            Code = new Optional<string?>("LAB"),
            Name = new Optional<string?>("Lab"),
            Criticality = new Optional<string?>("high"),
            DefaultMaintenanceIntervalDays = new Optional<int?>(30),
            RequiresCustodian = new Optional<bool?>(true),
            RequiresCalibration = new Optional<bool?>(true),
        };
        var custom = await new CreateClassCommandHandler(classes.Object, new Mock<IUnitOfWork>().Object, Mapper).Handle(customCommand, CancellationToken.None);
        _ = classes.Setup(r => r.ListAsync(It.IsAny<Expression<Func<AssetClass, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([new AssetClass { Code = "B" }, new AssetClass { Code = "A" }]);
        var listed = await new ListClassesQueryHandler(classes.Object, Mapper).Handle(new ListClassesQuery(), CancellationToken.None);

        Assert.Equal(("medium", 180, false, false, true), (created.Criticality, created.DefaultMaintenanceIntervalDays, created.RequiresCustodian, created.RequiresCalibration, created.IsActive));
        Assert.Equal(("high", 30, true, true), (custom.Criticality, custom.DefaultMaintenanceIntervalDays, custom.RequiresCustodian, custom.RequiresCalibration));
        Assert.Equal(["A", "B"], listed.Select(c => c.Code));
    }

    [Fact]
    public async Task LocationHandlers_CreateChangeAndList()
    {
        var locations = Repository<AssetLocation>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var created = await new CreateLocationCommandHandler(locations.Object, unitOfWork.Object, Mapper).Handle(new CreateLocationCommand { Code = new Optional<string?>("HQ"), Name = new Optional<string?>("Head office") }, CancellationToken.None);
        var stored = new AssetLocation { Code = "OLD", Name = "Old" };
        _ = locations.Setup(r => r.GetByIdAsync(stored.Id, It.IsAny<CancellationToken>())).ReturnsAsync(stored);
        var update = new UpdateLocationCommandHandler(locations.Object, unitOfWork.Object, Mapper);
        var changed = await update.Handle(new UpdateLocationCommand { Id = stored.Id, City = new Optional<string?>("Lugano") }, CancellationToken.None);
        _ = locations.Setup(r => r.ListAsync(It.IsAny<Expression<Func<AssetLocation, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([new AssetLocation { Code = "B" }, new AssetLocation { Code = "A" }]);
        var listed = await new ListLocationsQueryHandler(locations.Object, Mapper).Handle(new ListLocationsQuery(), CancellationToken.None);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => update.Handle(new UpdateLocationCommand { Id = Guid.NewGuid() }, CancellationToken.None));
        var own = await Assert.ThrowsAsync<FieldRuleViolationException>(() => update.Handle(new UpdateLocationCommand { Id = stored.Id, ParentId = new Optional<Guid?>(stored.Id) }, CancellationToken.None));

        Assert.Equal(("HQ", "facility", "IT"), (created.Code, created.LocationType, created.Country));
        Assert.Equal(("OLD", "Lugano"), (changed.Code, changed.City));
        Assert.Equal(["A", "B"], listed.Select(c => c.Code));
        Assert.Equal("asset_management_location_not_found", missing.Code);
        Assert.Equal("asset_management_location_own_parent", own.Code);
    }

    [Fact]
    public async Task FiscalRates_AreFilteredLocalizedAndOrdered()
    {
        var rates = new Mock<IRepository<FiscalDepreciationRate>>();
        var rows = new List<FiscalDepreciationRate>
        {
            Rate("IT", "GR01", "IT-B", "Buildings", /*lang=json,strict*/ """{"it-IT":"Fabbricati"}"""),
            Rate("CH", "CH-GENERAL", "CH-M", "Machinery", /*lang=json,strict*/ """{"de-CH":"Maschinen"}"""),
            Rate("CH", "CH-GENERAL", "CH-A", "Apparatus", null),
            new() { Jurisdiction = "CH", SectorCode = "CH-GENERAL", CategoryCode = "CH-X", CategoryName = "Hidden", SectorName = "S", IsActive = false },
        };
        _ = rates.Setup(r => r.Query()).Returns(rows.AsQueryable());
        var executor = new Mock<IQueryExecutor>();
        _ = executor.Setup(e => e.ToListAsync(It.IsAny<IQueryable<FiscalDepreciationRate>>(), It.IsAny<CancellationToken>()))
            .Returns((IQueryable<FiscalDepreciationRate> query, CancellationToken _) => Task.FromResult<IReadOnlyList<FiscalDepreciationRate>>([.. query]));
        var handler = new ListFiscalRatesQueryHandler(rates.Object, executor.Object, Mapper);

        var all = await handler.Handle(new ListFiscalRatesQuery(null, null, null, "de-CH"), CancellationToken.None);
        var swiss = await handler.Handle(new ListFiscalRatesQuery("ch", "CH-GENERAL", "mach", "de-CH"), CancellationToken.None);
        var italian = await handler.Handle(new ListFiscalRatesQuery(string.Empty, string.Empty, " ", "it"), CancellationToken.None);

        Assert.Equal(["CH-A", "CH-M", "IT-B"], all.Select(r => r.CategoryCode));
        Assert.Equal(["Apparatus", "Maschinen", "IT-B"], all.Select(r => r.LocalizedCategoryName).Take(2).Append(all[2].CategoryCode));
        Assert.Equal(["CH-M"], swiss.Select(r => r.CategoryCode));
        Assert.Equal(["Apparatus", "Machinery", "Fabbricati"], italian.Select(r => r.LocalizedCategoryName).Take(2).Append(italian[2].LocalizedCategoryName));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsset_ChangesOnlyWhatIsSent_AndRearmsTheAlerts()
    {
        var asset = new ManagedAsset
        {
            AssetNumber = "AST-1",
            Name = "Press",
            Condition = "new",
            ReplacementCost = 5m,
            WarrantyExpiryDate = new DateOnly(2028, 1, 1),
            WarrantyAlertedAt = Now,
            InsuranceExpiryDate = new DateOnly(2028, 2, 2),
            InsuranceAlertedAt = Now,
            Description = "Keep",
        };
        var assets = Repository<ManagedAsset>();
        _ = assets.Setup(r => r.GetByIdAsync(asset.Id, It.IsAny<CancellationToken>())).ReturnsAsync(asset);
        var handler = new UpdateAssetCommandHandler(assets.Object, new Mock<IUnitOfWork>().Object, Mapper);
        var classId = Guid.NewGuid();

        var untouched = await handler.Handle(new UpdateAssetCommand { Id = asset.Id }, CancellationToken.None);
        var same = await handler.Handle(new UpdateAssetCommand { Id = asset.Id, WarrantyExpiryDate = new Optional<DateOnly?>(new DateOnly(2028, 1, 1)), InsuranceExpiryDate = new Optional<DateOnly?>(new DateOnly(2028, 2, 2)) }, CancellationToken.None);
        var changed = await handler.Handle(
            new UpdateAssetCommand
            {
                Id = asset.Id,
                Name = new Optional<string?>("Press 2"),
                Condition = new Optional<string?>("good"),
                ReplacementCost = new Optional<decimal?>(12.345m),
                SerialNumber = new Optional<string?>("SN1"),
                BarcodeTag = new Optional<string?>("TAG1"),
                AssetClassId = new Optional<Guid?>(classId),
                WarrantyProvider = new Optional<string?>("ACME"),
                InsuranceProvider = new Optional<string?>("Safe"),
                InsurancePolicyNumber = new Optional<string?>("P-1"),
                InsuredValue = new Optional<decimal?>(99.999m),
                WarrantyExpiryDate = new Optional<DateOnly?>(new DateOnly(2029, 1, 1)),
                InsuranceExpiryDate = new Optional<DateOnly?>(new DateOnly(2029, 2, 2)),
                Specifications = new Optional<IReadOnlyDictionary<string, JsonElement>?>(new Dictionary<string, JsonElement> { ["power"] = JsonSerializer.SerializeToElement("5kW") }),
                Description = new Optional<string?>(null),
            },
            CancellationToken.None);
        var cleared = await handler.Handle(new UpdateAssetCommand { Id = asset.Id, InsuredValue = new Optional<decimal?>(null), Specifications = new Optional<IReadOnlyDictionary<string, JsonElement>?>(null) }, CancellationToken.None);

        Assert.Equal(("Press", "new", "5.00", "Keep"), (untouched.Name, untouched.Condition, untouched.ReplacementCost, untouched.Description));
        Assert.Equal(asset.Id, same.Id);
        Assert.Equal(("Press 2", "good", "12.35", "SN1", "TAG1", classId, "ACME", "Safe", "P-1", "2029-01-01", "2029-02-02", null), (changed.Name, changed.Condition, changed.ReplacementCost, changed.SerialNumber, changed.BarcodeTag, changed.AssetClassId, changed.WarrantyProvider, changed.InsuranceProvider, changed.InsurancePolicyNumber, changed.WarrantyExpiryDate!.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), changed.InsuranceExpiryDate!.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), changed.Description));
        Assert.Null(asset.WarrantyAlertedAt);
        Assert.Null(asset.InsuranceAlertedAt);
        Assert.Equal("5kW", changed.Specifications!.Value.GetProperty("power").GetString());
        Assert.Equal("100.00", changed.InsuredValue);
        Assert.Null(cleared.InsuredValue);
        Assert.Null(cleared.Specifications);
    }

    [Fact]
    public async Task UpdateAsset_KeepsTheAlerts_WhenTheDatesDoNotChange()
    {
        var asset = new ManagedAsset { WarrantyExpiryDate = new DateOnly(2028, 1, 1), WarrantyAlertedAt = Now, InsuranceExpiryDate = new DateOnly(2028, 2, 2), InsuranceAlertedAt = Now };
        var assets = Repository<ManagedAsset>();
        _ = assets.Setup(r => r.GetByIdAsync(asset.Id, It.IsAny<CancellationToken>())).ReturnsAsync(asset);

        _ = await new UpdateAssetCommandHandler(assets.Object, new Mock<IUnitOfWork>().Object, Mapper).Handle(new UpdateAssetCommand { Id = asset.Id, WarrantyExpiryDate = new Optional<DateOnly?>(new DateOnly(2028, 1, 1)), InsuranceExpiryDate = new Optional<DateOnly?>(new DateOnly(2028, 2, 2)) }, CancellationToken.None);

        Assert.Equal((Now, Now), (asset.WarrantyAlertedAt, asset.InsuranceAlertedAt));
    }

    [Fact]
    public async Task UpdateAsset_RefusesAMissingOrLockedAsset()
    {
        var locked = new ManagedAsset { AssetNumber = "AST-9", IsLocked = true };
        var assets = Repository<ManagedAsset>();
        _ = assets.Setup(r => r.GetByIdAsync(locked.Id, It.IsAny<CancellationToken>())).ReturnsAsync(locked);
        var handler = new UpdateAssetCommandHandler(assets.Object, new Mock<IUnitOfWork>().Object, Mapper);

        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new UpdateAssetCommand { Id = Guid.NewGuid() }, CancellationToken.None));
        var refused = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new UpdateAssetCommand { Id = locked.Id }, CancellationToken.None));

        Assert.Equal("asset_management_asset_not_found", missing.Code);
        Assert.Equal(("asset_management_asset_locked", "AST-9"), (refused.Code, refused.Parameters["number"]));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Tags_CarryTheBarcodeTheQrPayloadAndTheLabel()
    {
        var tenant = Guid.NewGuid();
        var location = new AssetLocation { Name = "Hall A" };
        var plain = new ManagedAsset { AssetNumber = "AST-2", Name = "Lathe", BarcodeTag = null };
        plain.AssignTenant(tenant);
        var full = new ManagedAsset { AssetNumber = "AST-1", Name = "Press", BarcodeTag = "TAG-AST-1", SerialNumber = "SN-9", LocationId = location.Id };
        full.AssignTenant(tenant);
        var assets = Repository<ManagedAsset>();
        _ = assets.Setup(r => r.GetByIdAsync(full.Id, It.IsAny<CancellationToken>())).ReturnsAsync(full);
        _ = assets.Setup(r => r.ListAsync(It.IsAny<Expression<Func<ManagedAsset, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([plain, full]);
        var locations = Repository<AssetLocation>();
        _ = locations.Setup(r => r.ListAsync(It.IsAny<Expression<Func<AssetLocation, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([location]);
        var builder = new AssetTagBuilder(locations.Object);

        var one = await new GetAssetTagQueryHandler(assets.Object, builder).Handle(new GetAssetTagQuery(full.Id), CancellationToken.None);
        var many = await new GetAssetTagsQueryHandler(assets.Object, builder).Handle(new GetAssetTagsQuery { AssetIds = new Optional<IReadOnlyList<string>?>([plain.Id.ToString(), full.Id.ToString()]) }, CancellationToken.None);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetAssetTagQueryHandler(assets.Object, builder).Handle(new GetAssetTagQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(("TAG-AST-1", "code128"), (one.BarcodeValue, one.BarcodeSymbology));
        Assert.Equal(["Press", "AST-1", "S/N SN-9", "Hall A"], one.LabelLines);
        Assert.Equal($$"""{"type":"eam_asset","tenant":"{{tenant}}","id":"{{full.Id}}","number":"AST-1"}""", one.QrPayload);
        Assert.Equal(["AST-1", "AST-2"], many.Select(t => t.AssetNumber));
        Assert.Equal("AST-2", many[1].BarcodeValue);
        Assert.Equal(["Lathe", "AST-2"], many[1].LabelLines);
        Assert.Equal("asset_management_asset_not_found", missing.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => builder.BuildAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task PendingInvoiceLines_ListTheLinesNotYetAssets()
    {
        var supplier = new Contact("supplier", "IT");
        supplier.SetLegalProfile("company", "Seed Supplier", null, null);
        var invoice = new PassiveInvoice(supplier.Id, "INV-1", new DateOnly(2027, 1, 5));
        var line = new PassiveInvoiceLine(invoice.Id, 1, "Lathe", 100m, 100m, 22m);
        var orphan = new PassiveInvoiceLine(Guid.NewGuid(), 1, "Orphan", 5m, 5m, 22m);
        var taken = new PassiveInvoiceLine(invoice.Id, 2, "Taken", 50m, 50m, 22m);
        var free = new PassiveInvoiceLine(invoice.Id, 3, "Free", 0m, 0m, 22m);
        var linkedAsset = new ManagedAsset { PurchaseInvoiceLineId = taken.Id };
        var seen = new List<List<PassiveInvoiceLine>>();
        var rig = PendingRig(
            [line, orphan, taken, free],
            [linkedAsset, new ManagedAsset()],
            [invoice],
            [supplier],
            seen);

        var page = await rig.Handle(new ListPendingInvoiceLinesQuery(new GridRequest(), OnlyCapital: false, Search: "  LATHE "), CancellationToken.None);
        var capital = await rig.Handle(new ListPendingInvoiceLinesQuery(new GridRequest(), OnlyCapital: true, Search: null), CancellationToken.None);
        var everything = await rig.Handle(new ListPendingInvoiceLinesQuery(new GridRequest(), OnlyCapital: false, Search: null), CancellationToken.None);

        Assert.Equal(["Lathe"], seen[0].Select(l => l.Description));
        Assert.Empty(seen[1]);
        Assert.Equal(["Lathe", "Orphan"], seen[2].Select(l => l.Description).Order(StringComparer.Ordinal));
        var row = page.Page!.Items[0];
        Assert.Equal(("INV-1", "Seed Supplier", "100.00", "EUR", false), (row.InvoiceNumber, row.SupplierName, row.LineTotal, row.Currency, row.IsCapitalAsset));
        Assert.Equal((invoice.Id, supplier.Id, new DateOnly(2027, 1, 5)), (row.PassiveInvoiceId, row.SupplierId!.Value, row.InvoiceDate!.Value));
        Assert.Empty(capital.Page!.Items);
        var orphanRow = everything.Page!.Items.Single(r => string.Equals(r.Description, "Orphan", StringComparison.Ordinal));
        Assert.Equal((null, null, null, "EUR"), (orphanRow.InvoiceNumber, orphanRow.SupplierName, orphanRow.SupplierId, orphanRow.Currency));
    }

    [Fact]
    public async Task PendingInvoiceLines_ReturnTheDistinctValues_WhenAColumnIsAsked()
    {
        var gridQuery = new Mock<IGridQuery>();
        _ = gridQuery.Setup(g => g.ExecuteAsync(It.IsAny<IQueryable<PassiveInvoiceLine>>(), It.IsAny<GridColumnMap<PassiveInvoiceLine>>(), It.IsAny<GridRequest>(), It.IsAny<Func<IQueryable<PassiveInvoiceLine>, IQueryable<PassiveInvoiceLine>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(GridResult.FromValues<PassiveInvoiceLine>(new GridValuesResult("description", [], Truncated: false)));
        var assets = Repository<ManagedAsset>();
        _ = assets.Setup(r => r.Query()).Returns(new List<ManagedAsset>().AsQueryable());
        var lines = Repository<PassiveInvoiceLine>();
        _ = lines.Setup(r => r.Query()).Returns(new List<PassiveInvoiceLine>().AsQueryable());
        var handler = new ListPendingInvoiceLinesQueryHandler(lines.Object, Repository<PassiveInvoice>().Object, Repository<Contact>().Object, assets.Object, gridQuery.Object);

        var result = await handler.Handle(new ListPendingInvoiceLinesQuery(new GridRequest(), OnlyCapital: false, Search: null), CancellationToken.None);

        Assert.True(result.IsValues);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Acquire_CapitalizesAtRegistration_WhenAsked()
    {
        var rig = new AcquireRig();
        var line = rig.AddInvoiceLine(1000m);
        var category = rig.Category(statutory: 20m, salvagePercent: 10m, years: 5);

        var dto = await rig.Handler.Handle(AcquireRig.Command(sourceId: line.Id, category: category.Id) with { Capitalize = new Optional<bool?>(true), AutoPostToGl = new Optional<bool?>(false) }, CancellationToken.None);

        Assert.Equal(("capitalized", "1000.00", "900.00"), (dto.Status, dto.CapitalizedCost, dto.DepreciableBase));
        await Assert.ThrowsAsync<ArgumentNullException>(() => rig.Handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Acquire_RefusesAnUnknownLine_AndALineAlreadyRegistered()
    {
        var rig = new AcquireRig();
        var category = rig.Category(statutory: 20m, salvagePercent: 10m, years: 5).Id;
        var line = rig.AddInvoiceLine(1000m);
        var item = rig.AddOrderItem(500m);
        var ghostLine = new PassiveInvoiceLine(Guid.NewGuid(), 1, "Ghost", 1m, 1m, 22m);
        _ = rig.Lines.Setup(r => r.GetByIdAsync(ghostLine.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ghostLine);
        var ghostItem = new PurchaseOrderItem(Guid.NewGuid(), "Ghost", 1m, 1m, 22m);
        _ = rig.Items.Setup(r => r.GetByIdAsync(ghostItem.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ghostItem);

        var noLine = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rig.Handler.Handle(AcquireRig.Command(sourceId: Guid.NewGuid(), category: category), CancellationToken.None));
        var noInvoice = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rig.Handler.Handle(AcquireRig.Command(sourceId: ghostLine.Id, category: category), CancellationToken.None));
        var noItem = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rig.Handler.Handle(AcquireRig.Command("purchase_order_item", Guid.NewGuid(), category: category), CancellationToken.None));
        var noOrder = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rig.Handler.Handle(AcquireRig.Command("purchase_order_item", ghostItem.Id, category: category), CancellationToken.None));
        rig.Existing = [new ManagedAsset { AssetNumber = "AST-2027-00004" }];
        var lineTaken = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rig.Handler.Handle(AcquireRig.Command(sourceId: line.Id, category: category), CancellationToken.None));
        var itemTaken = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rig.Handler.Handle(AcquireRig.Command("purchase_order_item", item.Id, category: category), CancellationToken.None));

        Assert.All(new[] { noLine, noInvoice, noItem, noOrder }, e => Assert.Equal(("asset_management_source_not_found", "source_id"), (e.Code, e.Field)));
        Assert.Equal(("asset_management_source_already_registered", "AST-2027-00004"), (lineTaken.Code, lineTaken.Parameters["number"]));
        Assert.Equal("asset_management_source_already_registered", itemTaken.Code);
    }

    [Fact]
    public async Task Acquire_RegistersTheAssetFromAnInvoiceLine()
    {
        var rig = new AcquireRig { Country = "CH", Numbers = ["AST-2027-00007", "AST-2027-bad", "AST-2027-00002"] };
        var line = rig.AddInvoiceLine(1000m, "Hydraulic press", "CHF");
        var cost = Guid.NewGuid();
        AcquireRig.SetCostAccount(line, cost);
        var category = rig.Category(statutory: 20m, salvagePercent: 10m, years: 5);
        var custodian = Guid.NewGuid();

        var dto = await rig.Handler.Handle(AcquireRig.Command(sourceId: line.Id, category: category.Id) with { CustodianUserId = new Optional<Guid?>(custodian), SerialNumber = new Optional<string?>("SN-1"), IncentiveRegime = new Optional<string?>("transition_4_0_tangible"), FiscalSectorCode = new Optional<string?>("GR01"), ImmediateExpensingApplied = new Optional<bool?>(true) }, CancellationToken.None);

        Assert.Equal(("AST-2027-00008", "TAG-AST-2027-00008", "Hydraulic press", "registered", "CHF", "1000.00", "100.00", "900.00", "1000.00"), (dto.AssetNumber, dto.BarcodeTag, dto.Name, dto.Status, dto.Currency, dto.AcquisitionCost, dto.SalvageValue, dto.DepreciableBase, dto.CarryingAmount));
        Assert.Equal(("20.00", 5, 60, "declining_balance", "CH", "purchase", "INV-1", custodian, "GR01", true), (dto.DepreciationRatePercent, dto.UsefulLifeYears, dto.UsefulLifeMonths, dto.DepreciationMethod, dto.FiscalJurisdiction, dto.AcquisitionType, dto.PurchaseInvoiceNumber, dto.CustodianUserId, dto.FiscalSectorCode, dto.ImmediateExpensingApplied));
        Assert.Equal(("20.0000", 3, "200.00", "0.00", "SN-1"), (dto.IncentiveRatePercent, dto.IncentiveInstallmentYears, dto.IncentiveTaxCreditTotal, dto.IncentiveExtraDeductionBase, dto.SerialNumber));
        Assert.Equal((line.Id, new DateOnly(2027, 1, 5), true), (dto.PurchaseInvoiceLineId!.Value, dto.AcquisitionDate!.Value, rig.Added is { CapitalizationAccountId: { } account } && account == cost));
        rig.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Acquire_RegistersTheAssetFromAnOrderItem_WithTheOptionsOfTheForm()
    {
        var rig = new AcquireRig();
        var item = rig.AddOrderItem(2400.555m, new string('x', 300));
        var category = rig.Category(statutory: 0m, salvagePercent: 0m, years: 4);
        var supplierRate = Guid.NewGuid();

        var dto = await rig.Handler.Handle(
            AcquireRig.Command("purchase_order_item", item.Id, category.Id) with
            {
                Name = new Optional<string?>("Named press"),
                SalvageValue = new Optional<decimal?>(400.5m),
                UsefulLifeYears = new Optional<int?>(8),
                FiscalJurisdiction = new Optional<string?>("ch"),
                FiscalRateId = new Optional<Guid?>(supplierRate),
                IncentiveRegime = new Optional<string?>("super_ammortamento"),
                IncentiveRatePercent = new Optional<decimal?>(40m),
                IncentiveInstallmentYears = new Optional<int?>(2),
                IncentiveInterconnectionDate = new Optional<DateOnly?>(new DateOnly(2027, 2, 2)),
                WarrantyExpiryDate = new Optional<DateOnly?>(new DateOnly(2030, 1, 1)),
                AssetClassId = new Optional<Guid?>(Guid.NewGuid()),
                LocationId = new Optional<Guid?>(Guid.NewGuid()),
                CostCenterId = new Optional<Guid?>(Guid.NewGuid()),
            },
            CancellationToken.None);
        var unnamed = await rig.Handler.Handle(AcquireRig.Command("purchase_order_item", item.Id, category.Id), CancellationToken.None);

        Assert.Equal(("AST-2027-00001", "Named press", "2400.56", "400.50", "2000.06", "12.50", 8, 96), (dto.AssetNumber, dto.Name, dto.AcquisitionCost, dto.SalvageValue, dto.DepreciableBase, dto.DepreciationRatePercent, dto.UsefulLifeYears, dto.UsefulLifeMonths));
        Assert.Equal(("CH", supplierRate, "40.0000", 2, "960.22", "0.00", item.Id, "EUR", "2030-01-01"), (dto.FiscalJurisdiction, dto.FiscalRateId!.Value, dto.IncentiveRatePercent, dto.IncentiveInstallmentYears, dto.IncentiveExtraDeductionBase, dto.IncentiveTaxCreditTotal, dto.PurchaseOrderItemId!.Value, dto.Currency, dto.WarrantyExpiryDate!.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)));
        Assert.Equal(("0.00", 250, "25.00"), (unnamed.SalvageValue, unnamed.Name.Length, unnamed.DepreciationRatePercent));
    }

    [Fact]
    public async Task Acquire_FallsBackToItalyForTheJurisdiction_AndRefusesASalvageAboveTheCost()
    {
        var rig = new AcquireRig { Country = "FR" };
        var line = rig.AddInvoiceLine(100m);
        var category = rig.Category(statutory: 0m, salvagePercent: 0m, years: 5);
        var noTenant = new AcquireRig { WithTenant = false };
        var noTenantLine = noTenant.AddInvoiceLine(100m);
        var noTenantCategory = noTenant.Category(0m, 0m, 5);
        var blankCountry = new AcquireRig { Country = " " };
        var blankLine = blankCountry.AddInvoiceLine(100m);
        var blankCategory = blankCountry.Category(0m, 0m, 5);

        var foreign = await rig.Handler.Handle(AcquireRig.Command(sourceId: line.Id, category: category.Id), CancellationToken.None);
        var anonymous = await noTenant.Handler.Handle(AcquireRig.Command(sourceId: noTenantLine.Id, category: noTenantCategory.Id), CancellationToken.None);
        var blank = await blankCountry.Handler.Handle(AcquireRig.Command(sourceId: blankLine.Id, category: blankCategory.Id), CancellationToken.None);
        var tooMuch = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rig.Handler.Handle(AcquireRig.Command(sourceId: line.Id, category: category.Id) with { SalvageValue = new Optional<decimal?>(100.01m) }, CancellationToken.None));
        var missingCategory = await Assert.ThrowsAsync<EntityNotFoundException>(() => rig.Handler.Handle(AcquireRig.Command(sourceId: line.Id, category: Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(("IT", "IT", "IT"), (foreign.FiscalJurisdiction, anonymous.FiscalJurisdiction, blank.FiscalJurisdiction));
        Assert.Equal("asset_management_salvage_exceeds_cost", tooMuch.Code);
        Assert.Equal("asset_management_category_not_found", missingCategory.Code);
    }

    private static FiscalDepreciationRate Rate(string jurisdiction, string sector, string code, string name, string? translations) => new()
    {
        Jurisdiction = jurisdiction,
        SectorCode = sector,
        CategoryCode = code,
        CategoryName = name,
        SectorName = "Sector",
        TranslationsJson = translations,
    };

    private static Mock<IRepository<T>> Repository<T>()
        where T : class, IEntity
    {
        var repository = new Mock<IRepository<T>>();
        _ = repository.Setup(r => r.ListAsync(It.IsAny<Expression<Func<T, bool>>?>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        return repository;
    }

    private static ListPendingInvoiceLinesQueryHandler PendingRig(
        IReadOnlyList<PassiveInvoiceLine> lines,
        IReadOnlyList<ManagedAsset> assets,
        IReadOnlyList<PassiveInvoice> invoices,
        IReadOnlyList<Contact> contacts,
        List<List<PassiveInvoiceLine>> seen)
    {
        var lineRepository = Repository<PassiveInvoiceLine>();
        _ = lineRepository.Setup(r => r.Query()).Returns(lines.AsQueryable());
        var assetRepository = Repository<ManagedAsset>();
        _ = assetRepository.Setup(r => r.Query()).Returns(assets.AsQueryable());
        var invoiceRepository = Repository<PassiveInvoice>();
        _ = invoiceRepository.Setup(r => r.ListAsync(It.IsAny<Expression<Func<PassiveInvoice, bool>>?>(), It.IsAny<CancellationToken>()))
            .Returns((Expression<Func<PassiveInvoice, bool>>? predicate, CancellationToken _) => Task.FromResult<IReadOnlyList<PassiveInvoice>>([.. invoices.Where(predicate!.Compile())]));
        var contactRepository = Repository<Contact>();
        _ = contactRepository.Setup(r => r.ListAsync(It.IsAny<Expression<Func<Contact, bool>>?>(), It.IsAny<CancellationToken>()))
            .Returns((Expression<Func<Contact, bool>>? predicate, CancellationToken _) => Task.FromResult<IReadOnlyList<Contact>>([.. contacts.Where(predicate!.Compile())]));
        var grid = new Mock<IGridQuery>();
        _ = grid.Setup(g => g.ExecuteAsync(It.IsAny<IQueryable<PassiveInvoiceLine>>(), It.IsAny<GridColumnMap<PassiveInvoiceLine>>(), It.IsAny<GridRequest>(), It.IsAny<Func<IQueryable<PassiveInvoiceLine>, IQueryable<PassiveInvoiceLine>>>(), It.IsAny<CancellationToken>()))
            .Returns((IQueryable<PassiveInvoiceLine> source, GridColumnMap<PassiveInvoiceLine> _, GridRequest request, Func<IQueryable<PassiveInvoiceLine>, IQueryable<PassiveInvoiceLine>> _, CancellationToken _) =>
            {
                var rows = source.ToList();
                seen.Add(rows);
                return Task.FromResult(GridResult.FromPage(new GridPagedResult<PassiveInvoiceLine>(rows, rows.Count, request.Page, request.PerPage)));
            });
        return new ListPendingInvoiceLinesQueryHandler(lineRepository.Object, invoiceRepository.Object, contactRepository.Object, assetRepository.Object, grid.Object);
    }

    /// <summary>The handler of the registration with the repositories it reads and writes.</summary>
    private sealed class AcquireRig
    {
        private readonly Guid _tenant = Guid.NewGuid();

        private readonly Mock<IRepository<ManagedAsset>> _assets = Repository<ManagedAsset>();

        private readonly Mock<IRepository<AssetCategory>> _categories = Repository<AssetCategory>();

        private readonly Mock<IRepository<PassiveInvoice>> _invoices = Repository<PassiveInvoice>();

        private readonly Mock<IRepository<PurchaseOrder>> _orders = Repository<PurchaseOrder>();

        private readonly Mock<IRepository<Tenant>> _tenants = Repository<Tenant>();

        public Mock<IRepository<PassiveInvoiceLine>> Lines { get; } = Repository<PassiveInvoiceLine>();

        public Mock<IRepository<PurchaseOrderItem>> Items { get; } = Repository<PurchaseOrderItem>();

        public Mock<IUnitOfWork> UnitOfWork { get; } = new();

        public InMemoryRepository<AssetCustodian> Custodians { get; } = new();

        public IReadOnlyList<ManagedAsset> Existing { get; set; } = [];

        public IReadOnlyList<string> Numbers { get; set; } = [];

        public string Country { get; set; } = "IT";

        public bool WithTenant { get; set; } = true;

        public ManagedAsset? Added { get; private set; }

        public AcquireAssetCommandHandler Handler => field ??= Build();

        public static AcquireAssetCommand Command(string sourceType = "passive_invoice_line", Guid? sourceId = null, Guid? category = null) => new()
        {
            SourceType = new Optional<string?>(sourceType),
            SourceId = new Optional<Guid?>(sourceId ?? Guid.NewGuid()),
            CategoryId = new Optional<Guid?>(category ?? Guid.NewGuid()),
        };

        public static void SetCostAccount(PassiveInvoiceLine line, Guid account) => line.SetCostAccount(account, "manual");

        public PassiveInvoiceLine AddInvoiceLine(decimal total, string description = "Line", string currency = "EUR")
        {
            var invoice = new PassiveInvoice(Guid.NewGuid(), "INV-1", new DateOnly(2027, 1, 5));
            invoice.SetKind("TD01", currency);
            var line = new PassiveInvoiceLine(invoice.Id, 1, description, total, total, 22m);
            _ = _invoices.Setup(r => r.GetByIdAsync(invoice.Id, It.IsAny<CancellationToken>())).ReturnsAsync(invoice);
            _ = Lines.Setup(r => r.GetByIdAsync(line.Id, It.IsAny<CancellationToken>())).ReturnsAsync(line);
            return line;
        }

        public PurchaseOrderItem AddOrderItem(decimal total, string description = "Item")
        {
            var order = new PurchaseOrder(Guid.NewGuid(), "PO-1", new DateOnly(2027, 1, 2), "EUR");
            var item = new PurchaseOrderItem(order.Id, description.Length > PurchaseOrderItem.DescriptionMaxLength ? description[..PurchaseOrderItem.DescriptionMaxLength] : description, 1m, total, 22m);
            item.SetLineTotal(total);
            _ = _orders.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
            _ = Items.Setup(r => r.GetByIdAsync(item.Id, It.IsAny<CancellationToken>())).ReturnsAsync(item);
            return item;
        }

        public AssetCategory Category(decimal statutory, decimal salvagePercent, int years)
        {
            var category = new AssetCategory { Code = "C", Name = "Category", StatutoryRatePercent = statutory, SalvageValuePercent = salvagePercent, UsefulLifeYears = years, DepreciationMethod = "declining_balance" };
            _ = _categories.Setup(r => r.GetByIdAsync(category.Id, It.IsAny<CancellationToken>())).ReturnsAsync(category);
            return category;
        }

        private AcquireAssetCommandHandler Build()
        {
            _ = _assets.Setup(r => r.ListAsync(It.IsAny<Expression<Func<ManagedAsset, bool>>?>(), It.IsAny<CancellationToken>())).ReturnsAsync(() => Existing);
            _ = _assets.Setup(r => r.Query()).Returns(new List<ManagedAsset>().AsQueryable());
            _ = _assets.Setup(r => r.AddAsync(It.IsAny<ManagedAsset>(), It.IsAny<CancellationToken>())).Callback((ManagedAsset asset, CancellationToken _) => Added = asset).Returns(Task.CompletedTask);
            var tenant = new Tenant("Tenant", "Tenant Srl", Country.Trim().Length == 0 ? "IT" : Country);
            if (Country.Trim().Length == 0)
            {
                typeof(Tenant).GetProperty(nameof(Tenant.Country))!.SetValue(tenant, " ");
            }

            _ = _tenants.Setup(r => r.GetByIdAsync(_tenant, It.IsAny<CancellationToken>())).ReturnsAsync(tenant);
            var provider = new Mock<ITenantProvider>();
            _ = provider.SetupGet(p => p.TenantId).Returns(WithTenant ? _tenant : null);
            var clock = new Mock<IDateTimeProvider>();
            _ = clock.SetupGet(c => c.UtcNow).Returns(Now);
            var executor = new Mock<IQueryExecutor>();
            _ = executor.Setup(e => e.ToListAsync(It.IsAny<IQueryable<string>>(), It.IsAny<CancellationToken>())).ReturnsAsync(() => Numbers);
            var source = new AssetSourceReader(Lines.Object, _invoices.Object, Items.Object, _orders.Object);
            var ledger = new PostingHarness();
            var capitalizer = new AssetCapitalizer(new AssetBookKeeper(new InMemoryRepository<AssetBook>(), _categories.Object, new InMemoryRepository<FiscalDepreciationRate>()), new AssetLedgerPoster(ledger.Poster, ledger.DefaultAccounts, _categories.Object, ledger.Ledger.Accounts, clock.Object), clock.Object);
            var custody = new AssetCustodyKeeper(Custodians, _assets.Object, new Mock<ICurrentUserService>().Object, clock.Object);
            return new AcquireAssetCommandHandler(_assets.Object, _categories.Object, source, capitalizer, custody, _tenants.Object, provider.Object, executor.Object, clock.Object, UnitOfWork.Object, Mapper);
        }
    }
}
