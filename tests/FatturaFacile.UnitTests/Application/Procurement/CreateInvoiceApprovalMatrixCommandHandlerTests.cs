// <copyright file="CreateInvoiceApprovalMatrixCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateInvoiceApprovalMatrixCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_StoresAMatrixForPassiveInvoicesWithThePiPrefix()
    {
        var center = Guid.NewGuid();
        var input = new ApprovalMatrixInput
        {
            Name = Opt.S("Invoices"),
            CostCenterId = ProcurementOpt.G(center),
            Tiers = new Optional<IReadOnlyList<ApprovalMatrixTierInput>?>([new ApprovalMatrixTierInput(1, "role", "admin", null, 500m, null)]),
        };

        var dto = await _harness.Send(new CreateInvoiceApprovalMatrixCommand(input));

        var matrix = Assert.Single(_harness.Repository<ApprovalMatrix>().Items);
        Assert.StartsWith("PI-", matrix.Code, StringComparison.Ordinal);
        Assert.Equal(@"App\Models\PassiveInvoice", matrix.TargetEntityType);
        Assert.Equal((center, "500.0000"), (dto.CostCenterId, dto.Tiers[0].ThresholdMax));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
