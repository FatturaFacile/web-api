// <copyright file="GetRequisitionQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class GetRequisitionQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Get_ReturnsTheRequisitionWithItsLinesAndApprovalSteps()
    {
        var requisition = _harness.AddRequisition();
        _ = _harness.AddRequisitionLine(requisition, "Chairs", 2m, 10m);
        _harness.StartApproval(requisition);

        var dto = await _harness.Send(new GetRequisitionQuery(requisition.Id));

        Assert.Equal(requisition.Id, dto.Id);
        Assert.Equal("Chairs", Assert.Single(dto.Lines!).Description);
        var step = Assert.Single(dto.ApprovalSteps!);
        Assert.Equal(("pending", 1), (step.Status, step.Level));
    }

    [Fact]
    public async Task Get_AnUnknownRequisitionIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetRequisitionQuery(Guid.NewGuid())));

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<GetRequisitionQuery, RequisitionDto>().Handle(null!, CancellationToken.None));
}
