// <copyright file="IssueDropshipmentDdtCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class IssueDropshipmentDdtCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAnEmptyTransport() => Assert.Empty(await Keys(new DropshipTransportInput()));

    [Fact]
    public async Task Validate_AcceptsAFullTransport()
    {
        var transport = new DropshipTransportInput
        {
            Carrier = new string('c', 120),
            TrackingNumber = new string('t', 120),
            Packages = 1,
            GrossWeight = 0m,
            TransportBy = new string('b', 40),
            ShipmentDate = new DateOnly(2026, 12, 3),
        };

        Assert.Empty(await Keys(transport));
    }

    [Fact]
    public async Task Validate_ChecksTheLimits()
    {
        var transport = new DropshipTransportInput
        {
            Carrier = new string('c', 121),
            TrackingNumber = new string('t', 121),
            Packages = 0,
            GrossWeight = -0.5m,
            TransportBy = new string('b', 41),
        };

        var keys = await Keys(transport);

        Assert.Equal(["carrier", "gross_weight", "packages", "tracking_number", "transport_by"], keys);
    }

    private async Task<string[]> Keys(DropshipTransportInput transport) =>
        [.. (await _harness.ValidateAsync(new IssueDropshipmentDdtCommand(Guid.NewGuid(), transport))).Keys.Order(StringComparer.Ordinal)];
}
