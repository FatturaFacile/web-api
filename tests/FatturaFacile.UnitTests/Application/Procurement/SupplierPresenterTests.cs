// <copyright file="SupplierPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierPresenterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Map_CopiesTheSupplierAndItsCategory()
    {
        var category = _harness.AddCategory("RAW", "Raw materials");
        category.Describe("RAW", "Raw materials", "Steel and wood", isActive: false);
        var supplier = _harness.AddSupplier(
            "SUP-7",
            "Acme",
            s =>
            {
                s.SetIdentity("SUP-7", "Acme", "IT123", "FISC1");
                s.SetCommercialTerms("chf", "NET30", "EXW", 1500.456m, SupplierRatings.A);
                s.SetCategory(category.Id);
                s.SetLocked(true);
                s.SetTolerances(1.5m, null);
                s.Qualify(SupplierQualificationStatuses.Qualified, new DateOnly(2027, 1, 1), new DateOnly(2026, 12, 1));
            });

        var dto = SupplierPresenter.Map(supplier, category);

        Assert.Equal(supplier.Id, dto.Id);
        Assert.Equal(("SUP-7", "Acme", "IT123", "FISC1"), (dto.SupplierCode, dto.CompanyName, dto.VatNumber, dto.FiscalCode));
        Assert.Equal(("CHF", "NET30", "EXW"), (dto.Currency, dto.PaymentTermsCode, dto.Incoterms));
        Assert.Equal((1500.46m, "A", true), (dto.CreditLimit, dto.Rating, dto.IsLocked));
        Assert.Equal(supplier.ContactId, dto.ContactId);
        Assert.Equal(new DateOnly(2026, 12, 1), dto.QualifiedAt);
        Assert.Equal(new DateOnly(2027, 1, 1), dto.QualificationReviewDate);
        Assert.Equal("1.50", dto.OverReceiptTolerancePercent);
        Assert.Null(dto.PriceTolerancePercent);
        Assert.Equal(new SupplierCategoryDto(category.Id, "RAW", "Raw materials", "Steel and wood", false), dto.Category);
    }

    [Fact]
    public void Map_LeavesTheCategoryOutWhenTheSupplierHasNone()
    {
        var supplier = _harness.AddSupplier();

        var dto = SupplierPresenter.Map(supplier, null);

        Assert.Null(dto.Category);
        Assert.Equal(supplier.Status, dto.Status);
        Assert.Equal(supplier.IsApprovedVendor, dto.IsApprovedVendor);
        Assert.Equal(supplier.QualificationStatus, dto.QualificationStatus);
        Assert.Null(dto.OverReceiptTolerancePercent);
    }

    [Fact]
    public void Map_RejectsAMissingSupplier() =>
        Assert.Throws<ArgumentNullException>(() => SupplierPresenter.Map(null!, null));
}
