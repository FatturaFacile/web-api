// <copyright file="CreateProcurementApprovalMatrixCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateProcurementApprovalMatrixCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_StoresTheMatrixWithTheClassOfTheTargetAndSaves()
    {
        _ = _harness.UseTenantRecord("CHF");
        var input = new ApprovalMatrixInput
        {
            Target = Opt.S(" purchase_order "),
            Name = Opt.S("Big spend"),
            Tiers = new Optional<IReadOnlyList<ApprovalMatrixTierInput>?>([new ApprovalMatrixTierInput(1, "role", "admin", 100m, null, null)]),
        };

        var dto = await _harness.Send(new CreateProcurementApprovalMatrixCommand(input));

        var matrix = Assert.Single(_harness.Repository<ApprovalMatrix>().Items);
        Assert.StartsWith("PURCHASE-", matrix.Code, StringComparison.Ordinal);
        Assert.Equal(@"Modules\Procurement\Models\PurchaseOrder", matrix.TargetEntityType);
        Assert.Equal(("purchase_order", "100.0000", "CHF"), (dto.Target, dto.Tiers[0].ThresholdMin, dto.Tiers[0].Currency));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
