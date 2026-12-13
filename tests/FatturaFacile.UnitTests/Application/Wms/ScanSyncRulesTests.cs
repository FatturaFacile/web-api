// <copyright file="ScanSyncRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Scanning.Sync;
using FatturaFacile.Application.Wms.Scanning.Workflows;

namespace FatturaFacile.UnitTests.Application.Wms;

/// <summary>
/// Subject keys and event validation.
/// </summary>
public sealed class ScanSyncRulesTests
{
    [Fact]
    public void SubjectKey_NamesWhatIsWritten()
    {
        var session = Guid.NewGuid();

        Assert.Equal($"inventory_count|session:{session}@A1", ScanSubjectKey.For("inventory_count", new ScanFlowData { SessionId = session, BinCode = "A1" }));
        Assert.Null(ScanSubjectKey.For("transfer", new ScanFlowData()));
        Assert.StartsWith(
            "inventory_count|h:",
            ScanSubjectKey.For("inventory_count", new ScanFlowData { SessionId = session, BinCode = new string('x', 120) }),
            StringComparison.Ordinal);
    }

    [Fact]
    public void EventRules_ReportEveryInvalidField()
    {
        var fields = ScanEventRules.Check(new ScanEventInput { ClientEventUuid = "a b", SequenceNumber = -1, Workflow = "lookup", Operation = "burst" })
            .Select(f => f.Field)
            .ToList();

        Assert.Equal(["client_event_uuid", "device_uid", "sequence_number", "workflow", "operation", "payload"], fields);
    }

    [Fact]
    public void EventRules_AcceptATransferShipmentWithoutAScan()
    {
        var input = new ScanEventInput { ClientEventUuid = "e-1", DeviceUid = "d", Workflow = "transfer", Payload = new ScanFlowData { Leg = "ship" } };

        Assert.Empty(ScanEventRules.Check(input));
        Assert.Contains(ScanEventRules.Check(input with { Payload = new ScanFlowData { Mode = "x", Quantity = -1m } }), f => string.Equals(f.Field, "payload.mode", StringComparison.Ordinal));
    }
}
