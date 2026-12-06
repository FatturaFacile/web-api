// <copyright file="RecomputeDropshipmentVatSchemeCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RecomputeDropshipmentVatSchemeCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ResolvesTheSchemeAgainAndDiscardsAManualOverride()
    {
        _harness.GrantVatRole(TenantRoles.Accountant);
        var (dropship, _, _) = _harness.AddDropshipment(recipientCountry: "IT");
        dropship.ApplyVat(DropshipVatSchemeResolver.ForScheme(DropshipVatSchemes.Domestic, "IT", "IT", "IT", "IT"), DropshipVatSchemes.SourceManual);
        dropship.RecordVatOverride("Agreed with the auditor", Guid.NewGuid(), _harness.Now);

        var dto = await Recompute(dropship.Id);

        Assert.Equal((DropshipVatSchemes.Import, "auto", null, null, true), (dto.VatScheme, dto.VatSchemeSource, dto.VatOverrideReason, dto.VatOverriddenAt, dto.VatImport));
        Assert.Equal(("IT", "CH", "IT"), (dto.VatBuyerCountry, dto.VatSupplierCountry, dto.VatCustomerCountry));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_TheCountryOfTheCustomerComesFromTheSalesOrder()
    {
        _harness.GrantVatRole(TenantRoles.Owner);
        var (dropship, _, _) = _harness.AddDropshipment(recipientCountry: "IT");
        var customer = _harness.Repository<FatturaFacile.Domain.Crm.Contact>().Items.Single(c => string.Equals(c.Country, "IT", StringComparison.Ordinal));
        customer.ChangeCountry("DE");

        var dto = await Recompute(dropship.Id);

        Assert.Equal(("DE", "IT"), (dto.VatCustomerCountry, dto.RecipientCountryCode));
        Assert.Equal("CH", dto.VatSupplierCountry);
    }

    [Fact]
    public async Task Handle_WithoutASalesOrderTheCustomerIsWhereTheGoodsGo()
    {
        _harness.GrantVatRole(TenantRoles.Owner);
        var (dropship, _, _) = _harness.AddDropshipment(recipientCountry: "DE", withSalesOrder: false);

        var dto = await Recompute(dropship.Id);

        Assert.Equal(("DE", DropshipVatSchemes.Import, true), (dto.VatCustomerCountry, dto.VatScheme, dto.VatRequiresForeignRegistration));
    }

    [Fact]
    public async Task Handle_JournalsTheChange()
    {
        _harness.GrantVatRole(TenantRoles.Owner);
        var (dropship, _, _) = _harness.AddDropshipment();
        var before = dropship.VatScheme;

        var dto = await Recompute(dropship.Id);

        var (_, _, name, payload) = Assert.Single(_harness.Events);
        Assert.Equal("dropship_vat_scheme_recomputed", name);
        Assert.Equal((before, dto.VatScheme), (payload!["before"], payload!["vat_scheme"]));
    }

    [Theory]
    [InlineData("owner")]
    [InlineData("admin")]
    [InlineData("cfo")]
    [InlineData("procurement_manager")]
    public async Task Handle_IsAllowedForTheRolesThatDecideOnTaxes(string role)
    {
        _harness.GrantVatRole(role);
        var (dropship, _, _) = _harness.AddDropshipment();

        var dto = await Recompute(dropship.Id);

        Assert.Equal("auto", dto.VatSchemeSource);
    }

    [Fact]
    public async Task Handle_IsForbiddenForAMember()
    {
        _harness.GrantVatRole(TenantRoles.Member);
        var (dropship, _, _) = _harness.AddDropshipment();

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Recompute(dropship.Id));

        Assert.Equal(DropshipmentErrors.VatOverrideForbidden, error.Code);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_AnUnknownDropshipmentIsNotFound()
    {
        _harness.GrantVatRole(TenantRoles.Owner);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Recompute(Guid.NewGuid()));
    }

    [Fact]
    public async Task Handle_RefusesAMissingRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<RecomputeDropshipmentVatSchemeCommand, DropshipmentDto>().Handle(null!, CancellationToken.None));

    private Task<DropshipmentDto> Recompute(Guid id) => _harness.Send(new RecomputeDropshipmentVatSchemeCommand(id));
}
