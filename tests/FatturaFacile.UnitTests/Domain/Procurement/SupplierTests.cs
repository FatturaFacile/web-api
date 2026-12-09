// <copyright file="SupplierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class SupplierTests
{
    [Fact]
    public void New_TakesTheIdentifierOfTheContactAndTrimsTheTexts()
    {
        var contact = Guid.NewGuid();

        var supplier = new Supplier(contact, "  SUP-1 ", " Acme SA ");

        Assert.Equal((contact, contact, "SUP-1", "Acme SA"), (supplier.Id, supplier.ContactId, supplier.SupplierCode, supplier.CompanyName));
        Assert.Equal(("EUR", "active", "B", "qualified", false, 0m, "{}"), (supplier.Currency, supplier.Status, supplier.Rating, supplier.QualificationStatus, supplier.IsApprovedVendor, supplier.CreditLimit, supplier.Metadata));
        Assert.Null(supplier.QualifiedAt);
    }

    [Fact]
    public void New_RejectsAnEmptyContactAndEmptyOrLongTexts()
    {
        Assert.Throws<ArgumentException>(() => new Supplier(Guid.Empty, "SUP-1", "Acme"));
        Assert.Throws<ArgumentException>(() => new Supplier(Guid.NewGuid(), " ", "Acme"));
        Assert.Throws<ArgumentException>(() => new Supplier(Guid.NewGuid(), "SUP-1", string.Empty));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Supplier(Guid.NewGuid(), new string('c', 51), "Acme"));
    }

    [Fact]
    public void AssignTenantAndCompany_StampTheScope()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        supplier.AssignTenant(tenant);
        supplier.AssignCompany(company);

        Assert.Equal((tenant, company), (supplier.TenantId, supplier.CompanyId));
    }

    [Fact]
    public void SetIdentity_ReplacesTheCodeTheNameAndTheTaxIdentifiers()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");

        supplier.SetIdentity("SUP-2", "Beta", " IT123 ", "  ");

        Assert.Equal(("SUP-2", "Beta", "IT123", null), (supplier.SupplierCode, supplier.CompanyName, supplier.VatNumber, supplier.FiscalCode));
    }

    [Fact]
    public void SetCommercialTerms_StoresTheTermsAndNormalizesTheCurrency()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");

        supplier.SetCommercialTerms("chf", " NET30 ", "DAP", 1234.567m, "A");

        Assert.Equal(("CHF", "NET30", "DAP", 1234.57m, "A"), (supplier.Currency, supplier.PaymentTermsCode, supplier.Incoterms, supplier.CreditLimit, supplier.Rating));
    }

    [Fact]
    public void SetCommercialTerms_RejectsInvalidTerms()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");

        Assert.Throws<ArgumentException>(() => supplier.SetCommercialTerms(string.Empty, null, null, 0m, "A"));
        Assert.Throws<ArgumentOutOfRangeException>(() => supplier.SetCommercialTerms("EU", null, null, 0m, "A"));
        Assert.Throws<ArgumentOutOfRangeException>(() => supplier.SetCommercialTerms("EUR", null, null, -1m, "A"));
        Assert.Throws<ArgumentOutOfRangeException>(() => supplier.SetCommercialTerms("EUR", null, "XXX", 0m, "A"));
        Assert.Throws<ArgumentOutOfRangeException>(() => supplier.SetCommercialTerms("EUR", null, null, 0m, "Z"));
    }

    [Fact]
    public void SetCategorySetContactAndSetLocked_ChangeTheLinks()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");
        var category = Guid.NewGuid();

        supplier.SetCategory(category);
        supplier.SetContact(null);
        supplier.SetLocked(locked: true);

        Assert.Equal((category, null, true), (supplier.SupplierCategoryId, supplier.ContactId, supplier.IsLocked));
    }

    [Fact]
    public void SetMetadata_StoresTheJsonAndRejectsBlankText()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");

        supplier.SetMetadata(/*lang=json,strict*/ "{\"a\":1}");

        Assert.Equal(/*lang=json,strict*/ "{\"a\":1}", supplier.Metadata);
        Assert.Throws<ArgumentException>(() => supplier.SetMetadata(" "));
    }

    [Fact]
    public void ChangeStatus_ReportsWhetherTheStatusChanged()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");

        var same = supplier.ChangeStatus("active");
        var changed = supplier.ChangeStatus(" suspended ");

        Assert.False(same);
        Assert.True(changed);
        Assert.Equal("suspended", supplier.Status);
        Assert.Throws<ArgumentException>(() => supplier.ChangeStatus(string.Empty));
        Assert.Throws<ArgumentOutOfRangeException>(() => supplier.ChangeStatus(new string('s', 51)));
    }

    [Fact]
    public void Approve_ActivatesTheSupplierPutsItOnTheListAndUnlocksIt()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");
        supplier.ChangeStatus("blocked");
        supplier.SetLocked(locked: true);

        supplier.Approve();

        Assert.Equal(("active", true, false), (supplier.Status, supplier.IsApprovedVendor, supplier.IsLocked));
    }

    [Fact]
    public void SetApprovedVendor_TogglesTheFlag()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");

        supplier.SetApprovedVendor(approved: true);

        Assert.True(supplier.IsApprovedVendor);
    }

    [Fact]
    public void ApplyEvaluation_UpdatesTheRatingAndTheFlagAndRejectsAnUnknownRating()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");

        supplier.ApplyEvaluation("D", approved: true);

        Assert.Equal(("D", true), (supplier.Rating, supplier.IsApprovedVendor));
        Assert.Throws<ArgumentOutOfRangeException>(() => supplier.ApplyEvaluation("E", approved: false));
    }

    [Fact]
    public void Qualify_StampsTheDayOnlyWhenTheStatusLetsTheSupplierOrder()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");
        var today = new DateOnly(2026, 12, 1);
        var review = new DateOnly(2027, 6, 1);

        supplier.Qualify("preferred", review, today);
        supplier.Qualify("suspended", null, today.AddDays(5));

        Assert.Equal(("suspended", today, null), (supplier.QualificationStatus, supplier.QualifiedAt, supplier.QualificationReviewDate));
        Assert.Throws<ArgumentOutOfRangeException>(() => supplier.Qualify("nonsense", null, today));
    }

    [Fact]
    public void SetTolerances_StoresOrClearsTheOverrides()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");

        supplier.SetTolerances(2.5m, 1m);
        Assert.Equal((2.5m, 1m), (supplier.OverReceiptTolerancePercent, supplier.PriceTolerancePercent));

        supplier.SetTolerances(null, null);
        Assert.Equal((null, null), (supplier.OverReceiptTolerancePercent, supplier.PriceTolerancePercent));
    }
}
