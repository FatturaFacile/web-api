// <copyright file="SupplierHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Create_RegistersAContactAndTheSupplierThatSharesItsId()
    {
        var input = new SupplierInput
        {
            SupplierCode = new Optional<string?>("SUP-9"),
            CompanyName = new Optional<string?>("Nova SA"),
            Currency = new Optional<string?>("chf"),
            CreditLimit = new Optional<decimal?>(1500m),
            IsApprovedVendor = new Optional<bool?>(true),
        };

        var dto = await _harness.Send(new CreateSupplierCommand(input));

        var contact = Assert.Single(_harness.Repository<Contact>().Items);
        Assert.Equal((contact.Id, "SUP-9", "Nova SA", "CHF", 1500m, true, "active"), (dto.Id, dto.SupplierCode, dto.CompanyName, dto.Currency, dto.CreditLimit, dto.IsApprovedVendor, dto.Status));
        Assert.Null(dto.Category);
    }

    [Fact]
    public async Task Create_UsesAnExistingContactAndTheCategory()
    {
        var contact = _harness.AddContact("Existing");
        var category = _harness.AddCategory();
        var input = new SupplierInput
        {
            SupplierCode = new Optional<string?>("SUP-2"),
            CompanyName = new Optional<string?>("Existing"),
            ContactId = new Optional<Guid?>(contact.Id),
            SupplierCategoryId = new Optional<Guid?>(category.Id),
            Metadata = new Optional<IReadOnlyDictionary<string, System.Text.Json.JsonElement>?>(new Dictionary<string, System.Text.Json.JsonElement>(StringComparer.Ordinal) { ["a"] = System.Text.Json.JsonElement.Parse("1") }),
        };

        var dto = await _harness.Send(new CreateSupplierCommand(input));

        Assert.Equal(contact.Id, dto.Id);
        Assert.Equal(category.Id, dto.Category?.Id);
        Assert.Single(_harness.Repository<Contact>().Items);
        Assert.Contains("\"a\"", _harness.Repository<Supplier>().Items.Single().Metadata, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Get_ReturnsTheSupplierAndFailsForAnUnknownOne()
    {
        var supplier = _harness.AddSupplier();

        var dto = await _harness.Send(new GetSupplierQuery(supplier.Id));

        Assert.Equal("SUP-1", dto.SupplierCode);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetSupplierQuery(Guid.NewGuid())));
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatWereSent()
    {
        var supplier = _harness.AddSupplier();

        var dto = await _harness.Send(new UpdateSupplierCommand(supplier.Id, new SupplierInput { CompanyName = new Optional<string?>("Renamed"), Rating = new Optional<string?>("A") }));

        Assert.Equal(("SUP-1", "Renamed", "A"), (dto.SupplierCode, dto.CompanyName, dto.Rating));
    }

    [Fact]
    public async Task Update_ResetsNonNullableColumnsOnExplicitNull()
    {
        var supplier = _harness.AddSupplier(configure: s => s.SetCommercialTerms("EUR", null, null, 50m, "A"));

        var dto = await _harness.Send(new UpdateSupplierCommand(supplier.Id, new SupplierInput { CreditLimit = new Optional<decimal?>(null), Rating = new Optional<string?>(null) }));

        Assert.Equal((0m, "B"), (dto.CreditLimit, dto.Rating));
    }

    [Fact]
    public async Task Update_SuspendingCancelsTheOpenPurchaseOrders()
    {
        var supplier = _harness.AddSupplier();
        var draft = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01");
        var received = _harness.AddOrder(supplier.Id, "PO-2", "2026-01-01", status: PurchaseOrderStatus.Received);

        var dto = await _harness.Send(new UpdateSupplierCommand(supplier.Id, new SupplierInput { Status = new Optional<string?>("suspended") }));

        Assert.Equal("suspended", dto.Status);
        Assert.Equal(PurchaseOrderStatus.Cancelled, draft.Status);
        Assert.Equal(PurchaseOrderStatus.Received, received.Status);
    }

    [Fact]
    public async Task Update_AndDelete_RefuseALockedSupplier()
    {
        var supplier = _harness.AddSupplier(configure: s => s.SetLocked(locked: true));

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new UpdateSupplierCommand(supplier.Id, new SupplierInput())));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new DeleteSupplierCommand(supplier.Id)));
    }

    [Fact]
    public async Task Delete_RemovesTheSupplier()
    {
        var supplier = _harness.AddSupplier();

        var deleted = await _harness.Send(new DeleteSupplierCommand(supplier.Id));

        Assert.True(deleted);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DeleteSupplierCommand(Guid.NewGuid())));
    }

    [Fact]
    public async Task List_FiltersBySearchAvlAndCategoryAndSorts()
    {
        var category = _harness.AddCategory();
        _ = _harness.AddSupplier("A-1", "Alpha", s => s.SetCategory(category.Id));
        _ = _harness.AddSupplier("B-1", "Beta", s => s.SetApprovedVendor(approved: true));

        var all = await _harness.Send(new ListSuppliersQuery(GridRequest.Default, Sort: "-supplier_code"));
        var search = await _harness.Send(new ListSuppliersQuery(GridRequest.Default, Search: "alp"));
        var avl = await _harness.Send(new ListSuppliersQuery(GridRequest.Default, AvlOnly: true));
        var byCategory = await _harness.Send(new ListSuppliersQuery(GridRequest.Default, CategoryId: category.Id));

        Assert.Equal(["B-1", "A-1"], all.Page!.Items.Select(s => s.SupplierCode));
        Assert.Equal(["A-1"], search.Page!.Items.Select(s => s.SupplierCode));
        Assert.Equal(["B-1"], avl.Page!.Items.Select(s => s.SupplierCode));
        Assert.Equal(["A-1"], byCategory.Page!.Items.Select(s => s.SupplierCode));
    }

    [Fact]
    public async Task CreateValidator_ReportsMissingAndDuplicateFields()
    {
        _ = _harness.AddSupplier("DUP", "Dup");

        var errors = await _harness.ValidateAsync(new CreateSupplierCommand(new SupplierInput { SupplierCode = new Optional<string?>("DUP"), CompanyName = new Optional<string?>("X"), Rating = new Optional<string?>("Z") }));
        var missing = await _harness.ValidateAsync(new CreateSupplierCommand(new SupplierInput()));

        Assert.Contains("supplier_code", errors.Keys);
        Assert.Contains("rating", errors.Keys);
        Assert.Contains("supplier_code", missing.Keys);
        Assert.Contains("company_name", missing.Keys);
    }

    [Fact]
    public async Task UpdateValidator_AcceptsAPartialPayloadAndRejectsBadValues()
    {
        var ok = await _harness.ValidateAsync(new UpdateSupplierCommand(Guid.NewGuid(), new SupplierInput()));
        var bad = await _harness.ValidateAsync(new UpdateSupplierCommand(Guid.NewGuid(), new SupplierInput { CreditLimit = new Optional<decimal?>(-1m), Status = new Optional<string?>(new string('s', Supplier.StatusMaxLength + 1)) }));

        Assert.Empty(ok);
        Assert.Contains("credit_limit", bad.Keys);
        Assert.Contains("status", bad.Keys);
    }
}
