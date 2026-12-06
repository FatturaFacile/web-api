// <copyright file="SupplierContractPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierContractPresenterTests
{
    [Fact]
    public void Map_ExposesTheContractFields()
    {
        var supplier = Guid.NewGuid();
        var contract = new SupplierContract(supplier, "C-1", "Master", SupplierContractTypes.Standard, TestDays.Of("2026-01-01"), TestDays.Of("2026-12-31"));
        contract.SetAmounts(1000m, 250.5m, 100m);
        contract.SetCurrency("CHF");
        contract.ChangeStatus(SupplierContractStatuses.Active);
        contract.SetLocked(locked: true);

        var dto = SupplierContractPresenter.Map(contract);

        Assert.Equal((contract.Id, "C-1", "Master", "standard", 1000m, 250.5m, 100m, 80m), (dto.Id, dto.ContractNumber, dto.Title, dto.ContractType, dto.TotalCommittedAmount, dto.ConsumedAmount, dto.MinimumSpendAmount, dto.AlertThresholdPercent));
        Assert.Equal(("CHF", TestDays.Of("2026-01-01"), TestDays.Of("2026-12-31"), "active", true, supplier), (dto.Currency, dto.StartsAt, dto.EndsAt, dto.Status, dto.IsLocked, dto.SupplierId));
    }

    [Fact]
    public void Map_RejectsAMissingContract() =>
        Assert.Throws<ArgumentNullException>(() => SupplierContractPresenter.Map(null!));
}
