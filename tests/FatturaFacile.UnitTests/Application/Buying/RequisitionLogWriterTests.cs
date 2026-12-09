// <copyright file="RequisitionLogWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionLogWriterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Append_AddsTheEntryWithItsDetails()
    {
        var requisition = _harness.AddRequisition();
        var actor = Guid.NewGuid();
        var entry = new RequisitionLogEntry(2, actor, RequisitionApprovalLog.Rejected, "mobile", "Too much", "10.0.0.1", "Agent/1.0", /*lang=json,strict*/ "{\"k\":1}");

        await Writer().AppendAsync(requisition, entry, CancellationToken.None);

        var log = Assert.Single(_harness.Repository<RequisitionApprovalLog>().Items);
        Assert.Equal((requisition.Id, 2, RequisitionApprovalLog.Rejected, "mobile", _harness.Now, _harness.Tenant), (log.PurchaseRequisitionId, log.ApprovalStepLevel, log.Action, log.Channel, log.ActedAt, log.TenantId));
        Assert.Equal((actor, "Too much", "10.0.0.1", "Agent/1.0", /*lang=json,strict*/ "{\"k\":1}"), (log.ApproverUserId, log.Comment, log.IpAddress, log.UserAgent, log.Metadata));
    }

    [Fact]
    public async Task Append_ARequisitionWithoutATenantTakesTheTenantOfTheRequest()
    {
        var requisition = new PurchaseRequisition("PR-9", Guid.NewGuid());

        await Writer().AppendAsync(requisition, new RequisitionLogEntry(0, null, RequisitionApprovalLog.Submitted, "web"), CancellationToken.None);

        Assert.Equal(_harness.Tenant, Assert.Single(_harness.Repository<RequisitionApprovalLog>().Items).TenantId);
    }

    [Fact]
    public async Task Append_NullArguments_Throw()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().AppendAsync(null!, new RequisitionLogEntry(0, null, "a", "web"), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().AppendAsync(_harness.AddRequisition(), null!, CancellationToken.None));
    }

    private RequisitionLogWriter Writer() => _harness.Service<RequisitionLogWriter>();
}
