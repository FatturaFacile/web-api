// <copyright file="CreateSupplierContractCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateSupplierContractCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_RegistersADraftContractInTheTenant()
    {
        var supplier = _harness.AddSupplier();
        var input = new SupplierContractInput
        {
            SupplierId = ProcurementOpt.G(supplier.Id),
            ContractNumber = Opt.S(" C-9 "),
            Title = Opt.S("Master"),
            ContractType = Opt.S("blanket"),
            StartsAt = ProcurementOpt.Day("2026-01-01"),
            EndsAt = ProcurementOpt.Day("2026-12-31"),
        };

        var dto = await _harness.Send(new CreateSupplierContractCommand(input));

        var stored = Assert.Single(_harness.Repository<SupplierContract>().Items);
        Assert.Equal((_harness.Tenant, supplier.Id), (stored.TenantId, stored.SupplierId));
        Assert.Equal((stored.Id, "C-9", "draft", "EUR", 0m, 80m, false), (dto.Id, dto.ContractNumber, dto.Status, dto.Currency, dto.TotalCommittedAmount, dto.AlertThresholdPercent, dto.IsLocked));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_StoresTheOptionalFields()
    {
        var supplier = _harness.AddSupplier();
        var input = new SupplierContractInput
        {
            SupplierId = ProcurementOpt.G(supplier.Id),
            ContractNumber = Opt.S("C-9"),
            Title = Opt.S("Master"),
            ContractType = Opt.S("framework"),
            Status = Opt.S("active"),
            StartsAt = ProcurementOpt.Day("2026-01-01"),
            EndsAt = ProcurementOpt.Day("2026-12-31"),
            TotalCommittedAmount = ProcurementOpt.M(10000m),
            ConsumedAmount = ProcurementOpt.M(250m),
            MinimumSpendAmount = ProcurementOpt.M(2000m),
            AlertThresholdPercent = ProcurementOpt.M(70m),
            Currency = Opt.S("chf"),
            PaymentTermsCode = Opt.S("NET30"),
            Incoterms = Opt.S("EXW"),
        };

        var dto = await _harness.Send(new CreateSupplierContractCommand(input));

        Assert.Equal(("active", 10000m, 250m, 2000m, 70m, "CHF"), (dto.Status, dto.TotalCommittedAmount, dto.ConsumedAmount, dto.MinimumSpendAmount, dto.AlertThresholdPercent, dto.Currency));
        Assert.Equal(("NET30", "EXW"), (_harness.Repository<SupplierContract>().Items[0].PaymentTermsCode, _harness.Repository<SupplierContract>().Items[0].Incoterms));
    }
}
