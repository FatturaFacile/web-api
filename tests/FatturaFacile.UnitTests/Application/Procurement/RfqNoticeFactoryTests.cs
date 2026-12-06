// <copyright file="RfqNoticeFactoryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqNoticeFactoryTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task BuildAsync_CopiesTheRfqTheRecipientAndTheExtras()
    {
        var tenant = _harness.UseTenantRecord("EUR");
        var supplier = _harness.AddOrderableSupplier();
        var contact = _harness.Repository<Contact>().Items.Single(c => c.Id == supplier.Id);
        contact.SetChannels("buyer@acme.test", null);
        var rfq = await _harness.PublishRfqAsync(supplier);
        var deadline = _harness.Now.AddDays(3);
        var extras = new RfqNoticeExtras
        {
            Token = "secret",
            Deadline = deadline,
            Reason = "changed plans",
            IsPartialAward = true,
            PurchaseOrderNumbers = ["PO-1", "PO-2"],
        };

        var notice = await Factory().BuildAsync(rfq, _harness.InvitationOf(supplier), RfqNoticeKind.Awarded, extras, CancellationToken.None);

        Assert.NotNull(notice);
        Assert.Equal((RfqNoticeKind.Awarded, rfq.Id, rfq.RfqNumber, rfq.Title), (notice.Kind, notice.RfqId, notice.RfqNumber, notice.RfqTitle));
        Assert.Equal((tenant.LegalName, supplier.Id, supplier.CompanyName), (notice.BuyerCompany, notice.SupplierId, notice.SupplierName));
        Assert.Equal(("buyer@acme.test", "de"), (notice.Email, notice.Locale));
        Assert.Equal(("secret", deadline, "changed plans", true), (notice.Token, notice.Deadline, notice.Reason, notice.IsPartialAward));
        Assert.Equal(["PO-1", "PO-2"], notice.PurchaseOrderNumbers);
    }

    [Fact]
    public async Task BuildAsync_BuildsAPlainNoticeFromEmptyExtras()
    {
        var supplier = _harness.AddOrderableSupplier();
        var rfq = await _harness.PublishRfqAsync(supplier);

        var notice = await Factory().BuildAsync(rfq, _harness.InvitationOf(supplier), RfqNoticeKind.Regret, new RfqNoticeExtras(), CancellationToken.None);

        Assert.NotNull(notice);
        Assert.Equal(RfqNoticeKind.Regret, notice.Kind);
        Assert.Null(notice.Email);
        Assert.Null(notice.Token);
        Assert.Null(notice.Deadline);
        Assert.False(notice.IsPartialAward);
        Assert.Empty(notice.PurchaseOrderNumbers);
    }

    [Fact]
    public async Task BuildAsync_HasNoNoticeForASupplierThatNoLongerExists()
    {
        var supplier = _harness.AddOrderableSupplier();
        var rfq = await _harness.PublishRfqAsync(supplier);
        var invitation = _harness.InvitationOf(supplier);
        _ = _harness.Repository<Supplier>().Items.Remove(supplier);

        var notice = await Factory().BuildAsync(rfq, invitation, RfqNoticeKind.Cancelled, new RfqNoticeExtras(), CancellationToken.None);

        Assert.Null(notice);
    }

    [Fact]
    public async Task BuyerCompanyAsync_IsTheLegalNameOfTheTenant()
    {
        var tenant = _harness.UseTenantRecord("EUR");

        Assert.Equal(tenant.LegalName, await Factory().BuyerCompanyAsync(CancellationToken.None));
    }

    [Fact]
    public async Task BuyerCompanyAsync_FallsBackToTheNameOfTheTenantWithoutALegalName()
    {
        var tenant = _harness.UseTenantRecord("EUR");
        ProcurementHarness.SetProperty(tenant, nameof(Tenant.LegalName), " ");

        Assert.Equal(tenant.Name, await Factory().BuyerCompanyAsync(CancellationToken.None));
    }

    [Fact]
    public async Task BuyerCompanyAsync_FallsBackToTheProductNameWithoutATenantRecord() =>
        Assert.Equal("FatturaFacile", await Factory().BuyerCompanyAsync(CancellationToken.None));

    [Fact]
    public async Task BuyerCompanyAsync_FallsBackToTheProductNameWithoutATenant()
    {
        _ = _harness.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        Assert.Equal("FatturaFacile", await Factory().BuyerCompanyAsync(CancellationToken.None));
    }

    [Fact]
    public async Task BuildAsync_RejectsMissingArguments()
    {
        var supplier = _harness.AddOrderableSupplier();
        var rfq = await _harness.PublishRfqAsync(supplier);
        var invitation = _harness.InvitationOf(supplier);
        var extras = new RfqNoticeExtras();

        await Assert.ThrowsAsync<ArgumentNullException>(() => Factory().BuildAsync(null!, invitation, RfqNoticeKind.Invitation, extras, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Factory().BuildAsync(rfq, null!, RfqNoticeKind.Invitation, extras, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Factory().BuildAsync(rfq, invitation, RfqNoticeKind.Invitation, null!, CancellationToken.None));
    }

    private RfqNoticeFactory Factory() => _harness.Service<RfqNoticeFactory>();
}
