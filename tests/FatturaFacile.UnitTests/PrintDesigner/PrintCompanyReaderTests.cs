// <copyright file="PrintCompanyReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The company and the brand printed on a document: the preferences of the company, the letterhead profile and its logos.</summary>
public sealed class PrintCompanyReaderTests
{
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly Mock<IRepository<Tenant>> _tenants = new();
    private readonly Mock<IRepository<TenantLetterheadProfile>> _letterheads = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<IPrintAssetStore> _assets = new();

    public PrintCompanyReaderTests()
    {
        _ = _tenantProvider.SetupGet(provider => provider.TenantId).Returns(_tenantId);
        _ = _letterheads
            .Setup(repository => repository.ListAsync(It.IsAny<Expression<Func<TenantLetterheadProfile, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
    }

    [Fact]
    public async Task WithoutAnActiveCompany_NothingIsRead()
    {
        _ = _tenantProvider.SetupGet(provider => provider.TenantId).Returns((Guid?)null);

        var data = await Reader().ReadAsync(null, CancellationToken.None);

        Assert.Empty(data.Values);
        Assert.Empty(data.Images);
        _tenants.Verify(repository => repository.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task TheCompany_ComesFromItsPreferences()
    {
        var tenant = new Tenant("Acme", "Acme Legal SA", "CH", "CHF");
        tenant.SetFiscalIdentifiers(null, "CHE-111.222.333 MWST", null);
        _ = tenant.UpdatePreferences("company", Company(("street", "Via Roma"), ("house_number", "5"), ("postal_code", "6900"), ("city", "Lugano"), ("phone", "+41 91 000"), ("email", "info@acme.example")));
        _ = _tenants.Setup(repository => repository.GetByIdAsync(_tenantId, It.IsAny<CancellationToken>())).ReturnsAsync(tenant);

        var data = await Reader().ReadAsync(null, CancellationToken.None);

        Assert.Equal("Acme Legal SA", data.Values["Company.Name"]);
        Assert.Equal("CHE-111.222.333 MWST", data.Values["Company.VatNumber"]);
        Assert.Equal("Via Roma 5", data.Values["Company.Address"]);
        Assert.Equal("6900", data.Values["Company.Zip"]);
        Assert.Equal("Lugano", data.Values["Company.City"]);
        Assert.Equal("CH", data.Values["Company.Country"]);
        Assert.Equal("+41 91 000", data.Values["Company.Phone"]);
        Assert.Equal("info@acme.example", data.Values["Company.Email"]);
        Assert.Equal("Acme Legal SA", data.Values["Brand.Name"]);
        Assert.DoesNotContain("Brand.IbanChf", data.Values.Keys);
        Assert.Empty(data.Images);
    }

    [Fact]
    public async Task TheCompany_FallsBackToTheAddressLinesAndTheUidNumber()
    {
        var tenant = new Tenant("Beta", "Beta SRL", "IT", "EUR");
        tenant.SetFiscalIdentifiers(null, null, "CHE-999.888.777");
        _ = tenant.UpdatePreferences("company", Company(("address_line_1", "Corso 12"), ("address_line_2", "20100 Milano")));
        _ = _tenants.Setup(repository => repository.GetByIdAsync(_tenantId, It.IsAny<CancellationToken>())).ReturnsAsync(tenant);

        var data = await Reader().ReadAsync(null, CancellationToken.None);

        Assert.Equal("Beta SRL", data.Values["Company.Name"]);
        Assert.Equal("CHE-999.888.777", data.Values["Company.VatNumber"]);
        Assert.Equal("Corso 12", data.Values["Company.Address"]);
        Assert.Equal("20100 Milano", data.Values["Company.City"]);
        Assert.Equal(string.Empty, data.Values["Company.Zip"]);
        Assert.Equal(string.Empty, data.Values["Company.Phone"]);
    }

    [Fact]
    public async Task ACompanyWithoutPreferences_HasEmptyAddressValues()
    {
        _ = _tenants.Setup(repository => repository.GetByIdAsync(_tenantId, It.IsAny<CancellationToken>())).ReturnsAsync(new Tenant("Gamma", "Gamma SA", "CH", "CHF"));

        var data = await Reader().ReadAsync(null, CancellationToken.None);

        Assert.Equal("Gamma SA", data.Values["Company.Name"]);
        Assert.Equal(string.Empty, data.Values["Company.VatNumber"]);
        Assert.Equal(string.Empty, data.Values["Company.Address"]);
    }

    [Fact]
    public async Task TheDefaultProfile_GivesTheBrandTheAccountsAndTheLogos()
    {
        var profile = new TenantLetterheadProfile { BrandName = "Acme Brand", LogoAssetPath = "logo.png", SecondaryLogoPath = "second.jpg", IbanChf = "CH9300762011623852957", IbanEur = "CH5604835012345678009", QrIban = "CH4431999123000889012", IsDefault = true };
        _ = _letterheads
            .Setup(repository => repository.ListAsync(It.IsAny<Expression<Func<TenantLetterheadProfile, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([profile]);
        _ = _assets.Setup(store => store.ReadAsync(_tenantId, "logo.png", It.IsAny<CancellationToken>())).ReturnsAsync([1, 2, 3]);
        _ = _assets.Setup(store => store.ReadAsync(_tenantId, "second.jpg", It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);

        var data = await Reader().ReadAsync(null, CancellationToken.None);

        Assert.Equal("Acme Brand", data.Values["Brand.Name"]);
        Assert.Equal("CH9300762011623852957", data.Values["Brand.IbanChf"]);
        Assert.Equal("CH5604835012345678009", data.Values["Brand.IbanEur"]);
        Assert.Equal("CH4431999123000889012", data.Values["Brand.QrIban"]);
        Assert.Equal("logo.png", data.Values["Brand.Logo"]);
        Assert.DoesNotContain("Brand.SecondaryLogo", data.Values.Keys);
        var logo = Assert.Single(data.Images);
        Assert.Equal("Brand.Logo", logo.Key);
        Assert.Equal("logo.png", logo.Value.Name);
        Assert.Equal([1, 2, 3], logo.Value.Content.ToArray());
    }

    [Fact]
    public async Task TheProfileOfTheTemplate_IsReadById_AndMissingLogosAreSkipped()
    {
        var id = Guid.NewGuid();
        var profile = new TenantLetterheadProfile { BrandName = "By id", LogoAssetPath = "  ", SecondaryLogoPath = "empty.png" };
        _ = _letterheads.Setup(repository => repository.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(profile);
        _ = _assets.Setup(store => store.ReadAsync(_tenantId, "empty.png", It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var data = await Reader().ReadAsync(id, CancellationToken.None);

        Assert.Equal("By id", data.Values["Brand.Name"]);
        Assert.Equal(string.Empty, data.Values["Brand.IbanChf"]);
        Assert.Empty(data.Images);
        Assert.DoesNotContain("Brand.Logo", data.Values.Keys);
        _assets.Verify(store => store.ReadAsync(_tenantId, "  ", It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AnUnknownProfile_LeavesTheCompanyAlone()
    {
        _ = _tenants.Setup(repository => repository.GetByIdAsync(_tenantId, It.IsAny<CancellationToken>())).ReturnsAsync(new Tenant("Delta", "Delta SA", "CH", "CHF"));

        var data = await Reader().ReadAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Equal("Delta SA", data.Values["Brand.Name"]);
        Assert.Empty(data.Images);
    }

    private static Dictionary<string, JsonElement> Company(params (string Key, string Value)[] options) =>
        options.ToDictionary(option => option.Key, option => JsonElement.Parse(JsonSerializer.Serialize(option.Value)), StringComparer.Ordinal);

    private PrintCompanyReader Reader() => new(_tenants.Object, _letterheads.Object, _tenantProvider.Object, _assets.Object);
}
