// <copyright file="LocalReturnLabelGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Application.RmaEngine.Labels;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.UnitTests.Application.RmaEngine;

public sealed class LocalReturnLabelGatewayTests
{
    [Fact]
    public void Carriers_ListsEverySupportedCarrier()
    {
        var carriers = Gateway().Carriers();

        Assert.Equal(["swiss_post", "dhl", "brt", "gls"], carriers.Keys);
        Assert.Equal("Swiss Post", carriers["swiss_post"]);
    }

    [Theory]
    [InlineData("swiss_post", 18)]
    [InlineData("dhl", 10)]
    [InlineData("brt", 12)]
    [InlineData("gls", 11)]
    public void Generate_IssuesATrackingNumberInTheSchemeOfTheCarrier(string carrier, int length)
    {
        var label = Gateway().Generate("RMA-2026-00001", carrier);

        Assert.Equal((carrier, "RMA-2026-00001", length), (label.CarrierCode, label.Barcode, label.TrackingNumber.Length));
        Assert.All(label.TrackingNumber, digit => Assert.True(char.IsAsciiDigit(digit)));
        Assert.Equal(string.Equals(carrier, "swiss_post", StringComparison.Ordinal), label.TrackingNumber.StartsWith("99", StringComparison.Ordinal));
        Assert.Contains(label.TrackingNumber, label.TrackingUrl, StringComparison.Ordinal);
        Assert.Equal(RmaEngineCarriers.NameOf(carrier), label.CarrierName);
    }

    [Fact]
    public void Generate_RefusesAnUnknownCarrier()
    {
        var error = Assert.Throws<FieldRuleViolationException>(() => Gateway().Generate("RMA-2026-00001", "ups"));

        Assert.Equal((RmaEngineErrors.CarrierUnsupported, "carrier_code"), (error.Code, error.Field));
    }

    [Fact]
    public async Task Render_NeedsAWaybillAndPrintsTheBarcodes()
    {
        var customer = new Contact(ContactTypes.Customer, "CH");
        customer.SetLegalProfile(LegalTypes.Company, "Acme <Returns>", null, null);
        var contacts = new Mock<IRepository<Contact>>();
        _ = contacts.Setup(c => c.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(customer);
        var tenant = new Tenant("Shop", "Shop AG", "CH", "CHF");
        var tenants = new Mock<IRepository<Tenant>>();
        _ = tenants.Setup(t => t.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(tenant);
        var provider = new Mock<ITenantProvider>();
        _ = provider.SetupGet(p => p.TenantId).Returns(Guid.NewGuid());
        var gateway = new LocalReturnLabelGateway(new BarcodeService(Mock.Of<FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder>()), contacts.Object, tenants.Object, provider.Object, Mock.Of<ITranslator>());
        var rma = new RmaAuthorization(Guid.NewGuid(), "RMA-2026-00001", "portal", "CH", "CHF", DateTime.UtcNow);

        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => gateway.RenderAsync(rma, CancellationToken.None));
        rma.AttachLabel("dhl", "1234567890", "RMA-2026-00001", "/label");
        var html = await gateway.RenderAsync(rma, CancellationToken.None);

        Assert.Contains("DHL - Return label", html, StringComparison.Ordinal);
        Assert.Contains("Acme &lt;Returns&gt;", html, StringComparison.Ordinal);
        Assert.Contains("Shop AG", html, StringComparison.Ordinal);
        Assert.Contains("RMA-2026-00001", html, StringComparison.Ordinal);
        Assert.Contains("1234567890", html, StringComparison.Ordinal);
        Assert.Equal(2, html.Split("<svg", StringSplitOptions.None).Length - 1);
    }

    private static LocalReturnLabelGateway Gateway() =>
        new(new BarcodeService(Mock.Of<FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder>()), Mock.Of<IRepository<Contact>>(), Mock.Of<IRepository<Tenant>>(), Mock.Of<ITenantProvider>(), Mock.Of<ITranslator>());
}
