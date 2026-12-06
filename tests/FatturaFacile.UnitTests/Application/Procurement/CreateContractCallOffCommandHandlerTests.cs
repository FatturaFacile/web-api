// <copyright file="CreateContractCallOffCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateContractCallOffCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_WritesTheOrderThenReleasesTheQuantityAndConsumesTheAmount()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, configure: c => c.SetAmounts(1000m, 100m, null));
        contract.ChangeStatus("active");
        var line = _harness.AddContractLine(contract.Id, "Bolts", 10m, configure: l => l.SetCommittedQuantity(100m));
        var order = new CallOffOrderDto(Guid.NewGuid(), "PO-1", "blanket_release", "draft", supplier.Id, contract.Id, TestDays.Of("2026-12-01"), TestDays.Of("2026-12-20"), "EUR", 50m);
        _ = _harness.CallOffWriter.Setup(w => w.CreateAsync(It.IsAny<CallOffOrderDraft>(), It.IsAny<CancellationToken>())).ReturnsAsync(order);

        var result = await _harness.Send(new CreateContractCallOffCommand(contract.Id, Input(line.Id, 5m)));

        Assert.Same(order, result);
        Assert.Equal((5m, 150m), (line.ReleasedQuantity, contract.ConsumedAmount));
        _harness.CallOffWriter.Verify(w => w.CreateAsync(It.Is<CallOffOrderDraft>(d => d.NetAmount == 50m && d.SupplierContractId == contract.Id && d.SupplierId == supplier.Id && d.Lines.Count == 1), It.IsAny<CancellationToken>()), Times.Once);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ARuleOfTheAgreementStopsBeforeTheOrderIsWritten()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id);
        var line = _harness.AddContractLine(contract.Id, "Bolts", 10m);

        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CreateContractCallOffCommand(contract.Id, Input(line.Id, 5m))));

        _harness.CallOffWriter.Verify(w => w.CreateAsync(It.IsAny<CallOffOrderDraft>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.Equal((0m, 0m), (line.ReleasedQuantity, contract.ConsumedAmount));
    }

    [Fact]
    public async Task Handle_AWriterFailureLeavesTheAgreementUntouched()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, configure: c => c.ChangeStatus("active"));
        var line = _harness.AddContractLine(contract.Id, "Bolts", 10m);
        _ = _harness.CallOffWriter.Setup(w => w.CreateAsync(It.IsAny<CallOffOrderDraft>(), It.IsAny<CancellationToken>())).ThrowsAsync(new ServiceUnavailableException("contract_call_off_unavailable", "Unavailable."));

        await Assert.ThrowsAsync<ServiceUnavailableException>(() => _harness.Send(new CreateContractCallOffCommand(contract.Id, Input(line.Id, 5m))));

        Assert.Equal((0m, 0m), (line.ReleasedQuantity, contract.ConsumedAmount));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_MarksTheReleasedLineAsChangedSoThatTheReleaseIsSaved()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, configure: c => c.ChangeStatus("active"));
        var line = _harness.AddContractLine(contract.Id, "Bolts", 10m, configure: l => l.SetCommittedQuantity(100m));
        IReadOnlyList<SupplierContractLine> rows = [line];
        var lines = new Mock<IRepository<SupplierContractLine>>();
        _ = lines.Setup(r => r.ListAsync(It.IsAny<Expression<Func<SupplierContractLine, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(rows);
        var order = new CallOffOrderDto(Guid.NewGuid(), "PO-1", "blanket_release", "draft", supplier.Id, contract.Id, TestDays.Of("2026-12-01"), TestDays.Of("2026-12-20"), "EUR", 50m);
        _ = _harness.CallOffWriter.Setup(w => w.CreateAsync(It.IsAny<CallOffOrderDraft>(), It.IsAny<CancellationToken>())).ReturnsAsync(order);
        var handler = new CreateContractCallOffCommandHandler(_harness.Service<SupplierContractAccess>(), lines.Object, _harness.CallOffWriter.Object, _harness.Calendar.Object, _harness.UnitOfWork.Object);

        _ = await handler.Handle(new CreateContractCallOffCommand(contract.Id, Input(line.Id, 5m)), CancellationToken.None);

        lines.Verify(r => r.Update(line), Times.Once);
        Assert.Equal(5m, line.ReleasedQuantity);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_FailsForAMissingContract() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new CreateContractCallOffCommand(Guid.NewGuid(), Input(Guid.NewGuid(), 1m))));

    private static ContractCallOffInput Input(Guid line, decimal quantity) => new()
    {
        ExpectedDeliveryDate = ProcurementOpt.Day("2026-12-20"),
        Lines = new Optional<IReadOnlyList<ContractCallOffLineInput>?>([new ContractCallOffLineInput(line, quantity, null)]),
    };
}
