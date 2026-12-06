// <copyright file="OverrideDropshipmentVatSchemeCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class OverrideDropshipmentVatSchemeCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ForcesTheSchemeAndDerivesTheFlagsFromTheCountries()
    {
        _harness.GrantVatRole(TenantRoles.Accountant);
        var (dropship, _, _) = _harness.AddDropshipment(recipientCountry: "DE");

        var dto = await Override(dropship.Id, DropshipVatSchemes.NationalTriangulation);

        Assert.Equal((DropshipVatSchemes.NationalTriangulation, "manual", "Agreed with the auditor", _harness.Now), (dto.VatScheme, dto.VatSchemeSource, dto.VatOverrideReason, dto.VatOverriddenAt));
        Assert.Equal((true, true, "dispatches", "art. 58 c.1 DL 331/93"), (dto.VatReverseChargeSale, dto.VatZeroRatedSale, dto.IntrastatFlow, dto.VatLegalReference));
        Assert.Equal(_harness.ActingUser, dropship.VatOverriddenBy);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_KeepsTheCountriesOfTheResolution()
    {
        _harness.GrantVatRole(TenantRoles.Owner);
        var (dropship, _, _) = _harness.AddDropshipment(recipientCountry: "DE");

        var dto = await Override(dropship.Id, DropshipVatSchemes.Domestic);

        Assert.Equal(("IT", "CH", "DE"), (dto.VatBuyerCountry, dto.VatSupplierCountry, dto.VatCustomerCountry));
        Assert.False(dto.VatImport);
    }

    [Fact]
    public async Task Handle_TrimsTheSchemeAndTheReason()
    {
        _harness.GrantVatRole(TenantRoles.Owner);
        var (dropship, _, _) = _harness.AddDropshipment();

        var dto = await Override(dropship.Id, " export ", "  Because we say so  ");

        Assert.Equal((DropshipVatSchemes.Export, "Because we say so"), (dto.VatScheme, dto.VatOverrideReason));
    }

    [Fact]
    public async Task Handle_JournalsTheChange()
    {
        _harness.GrantVatRole(TenantRoles.Owner);
        var (dropship, _, _) = _harness.AddDropshipment();
        var before = dropship.VatScheme;

        _ = await Override(dropship.Id);

        var (_, _, name, payload) = Assert.Single(_harness.Events);
        Assert.Equal("dropship_vat_scheme_overridden", name);
        Assert.Equal((before, "export", "Agreed with the auditor"), (payload!["before"], payload!["vat_scheme"], payload!["reason"]));
    }

    [Fact]
    public async Task Handle_IsRefusedOnceTheInvoicingIsAuthorized()
    {
        _harness.GrantVatRole(TenantRoles.Owner);
        var (dropship, _, _) = _harness.AddDropshipment();
        dropship.RecordDelivery(true, _harness.Now, null, null, _harness.Now, "DSB-1");
        var before = dropship.VatScheme;

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Override(dropship.Id));

        Assert.Equal(["vat_scheme"], error.Errors.Keys);
        Assert.Equal(before, dropship.VatScheme);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("member")]
    [InlineData("accountant_readonly")]
    public async Task Handle_IsForbiddenForARoleThatDoesNotDecideOnTaxes(string role)
    {
        _harness.GrantVatRole(role);
        var (dropship, _, _) = _harness.AddDropshipment();

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Override(dropship.Id));

        Assert.Equal(DropshipmentErrors.VatOverrideForbidden, error.Code);
        Assert.Equal("auto", dropship.VatSchemeSource);
    }

    [Fact]
    public async Task Handle_AnUnknownDropshipmentIsNotFound()
    {
        _harness.GrantVatRole(TenantRoles.Owner);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Override(Guid.NewGuid()));
    }

    [Fact]
    public async Task Handle_RefusesAMissingRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<OverrideDropshipmentVatSchemeCommand, DropshipmentDto>().Handle(null!, CancellationToken.None));

    private Task<DropshipmentDto> Override(Guid id, string scheme = DropshipVatSchemes.Export, string reason = "Agreed with the auditor") =>
        _harness.Send(new OverrideDropshipmentVatSchemeCommand(id, scheme, reason));
}
