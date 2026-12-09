// <copyright file="SupplierRegistrarTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierRegistrarTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void MetadataJson_IsTheEmptyObjectWithoutMetadata() =>
        Assert.Equal(Supplier.EmptyMetadata, SupplierRegistrar.MetadataJson(null));

    [Fact]
    public void MetadataJson_SerializesTheMetadata()
    {
        var metadata = new Dictionary<string, JsonElement> { ["locale"] = JsonElement.Parse("\"de\"") };

        Assert.Equal(/*lang=json,strict*/ "{\"locale\":\"de\"}", SupplierRegistrar.MetadataJson(metadata));
    }

    [Fact]
    public async Task RegisterAsync_CreatesASupplierContactWhenTheRequestNamesNone()
    {
        var input = new SupplierInput
        {
            SupplierCode = new Optional<string?>(" SUP-9 "),
            CompanyName = new Optional<string?>(" Acme SA "),
            VatNumber = new Optional<string?>("it123456"),
            FiscalCode = new Optional<string?>("fisc99"),
        };

        var supplier = await _harness.Service<SupplierRegistrar>().RegisterAsync(input, CancellationToken.None);

        var contact = Assert.Single(_harness.Repository<Contact>().Items);
        Assert.Equal(supplier.Id, contact.Id);
        Assert.Equal((ContactTypes.Supplier, SupplierRegistrar.DefaultCountry, "Acme SA"), (contact.Type, contact.Country, contact.CompanyName));
        Assert.Equal(("IT123456", "FISC99"), (contact.VatNumber, contact.FiscalCode));
        Assert.Equal(_harness.Tenant, contact.TenantId);
        Assert.Equal(("SUP-9", "Acme SA", "it123456", "fisc99"), (supplier.SupplierCode, supplier.CompanyName, supplier.VatNumber, supplier.FiscalCode));
        Assert.Equal(_harness.Tenant, supplier.TenantId);
        Assert.Same(supplier, Assert.Single(_harness.Repository<Supplier>().Added));
    }

    [Fact]
    public async Task RegisterAsync_AppliesTheDefaultTermsAndLeavesTheSupplierUnapproved()
    {
        var supplier = await _harness.Service<SupplierRegistrar>().RegisterAsync(Minimal(), CancellationToken.None);

        Assert.Equal((Supplier.DefaultCurrency, SupplierRatings.B, 0m), (supplier.Currency, supplier.Rating, supplier.CreditLimit));
        Assert.Null(supplier.PaymentTermsCode);
        Assert.Null(supplier.Incoterms);
        Assert.Null(supplier.SupplierCategoryId);
        Assert.Equal(Supplier.EmptyMetadata, supplier.Metadata);
        Assert.False(supplier.IsApprovedVendor);
    }

    [Fact]
    public async Task RegisterAsync_TakesTheTermsTheRequestSets()
    {
        var category = _harness.AddCategory();
        var input = Minimal() with
        {
            Currency = new Optional<string?>("chf"),
            PaymentTermsCode = new Optional<string?>(" NET60 "),
            Incoterms = new Optional<string?>("DAP"),
            CreditLimit = new Optional<decimal?>(2500m),
            Rating = new Optional<string?>("A"),
            SupplierCategoryId = new Optional<Guid?>(category.Id),
            Metadata = new Optional<IReadOnlyDictionary<string, JsonElement>?>(new Dictionary<string, JsonElement> { ["language"] = JsonElement.Parse("\"fr\"") }),
            IsApprovedVendor = new Optional<bool?>(true),
        };

        var supplier = await _harness.Service<SupplierRegistrar>().RegisterAsync(input, CancellationToken.None);

        Assert.Equal(("CHF", "NET60", "DAP", 2500m, "A"), (supplier.Currency, supplier.PaymentTermsCode, supplier.Incoterms, supplier.CreditLimit, supplier.Rating));
        Assert.Equal(category.Id, supplier.SupplierCategoryId);
        Assert.Equal(/*lang=json,strict*/ "{\"language\":\"fr\"}", supplier.Metadata);
        Assert.True(supplier.IsApprovedVendor);
        Assert.Equal(SupplierStatuses.Active, supplier.Status);
    }

    [Fact]
    public async Task RegisterAsync_ExtendsAnExistingContactWithoutCreatingAnother()
    {
        var contact = _harness.AddContact("Existing");

        var supplier = await _harness.Service<SupplierRegistrar>().RegisterAsync(Minimal() with { ContactId = new Optional<Guid?>(contact.Id) }, CancellationToken.None);

        Assert.Equal(contact.Id, supplier.Id);
        Assert.Equal(contact.Id, supplier.ContactId);
        Assert.Single(_harness.Repository<Contact>().Items);
    }

    [Fact]
    public async Task RegisterAsync_DropsTheIdentifiersTheContactCannotHold()
    {
        var tooLong = new string('X', 40);
        var input = Minimal() with { VatNumber = new Optional<string?>(tooLong), FiscalCode = new Optional<string?>(" ") };

        var supplier = await _harness.Service<SupplierRegistrar>().RegisterAsync(input, CancellationToken.None);

        var contact = Assert.Single(_harness.Repository<Contact>().Items);
        Assert.Null(contact.VatNumber);
        Assert.Null(contact.FiscalCode);
        Assert.Equal(tooLong, supplier.VatNumber);
        Assert.Null(supplier.FiscalCode);
    }

    [Fact]
    public Task RegisterAsync_RejectsAMissingInput() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<SupplierRegistrar>().RegisterAsync(null!, CancellationToken.None));

    private static SupplierInput Minimal() => new()
    {
        SupplierCode = new Optional<string?>("SUP-1"),
        CompanyName = new Optional<string?>("Acme"),
    };
}
