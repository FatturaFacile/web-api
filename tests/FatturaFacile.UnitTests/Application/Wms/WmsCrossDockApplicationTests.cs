// <copyright file="WmsCrossDockApplicationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.CrossDocks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Application.Wms;

/// <summary>
/// Unit tests of the cross-dock rules and of the claim and load unit primitives of the WMS slice 8.
/// </summary>
public sealed class WmsCrossDockApplicationTests
{
    [Theory]
    [InlineData("planned", 4, 0, 0, "unmatched")]
    [InlineData("planned", 4, 0, 4, "matched")]
    [InlineData("planned", 4, 0, 3, "partial")]
    [InlineData("received", 4, 3, 3, "matched")]
    public void MatchStatus_ComparesWithWhatArrived(string status, int inbound, int received, int outbound, string expected)
    {
        var line = new CrossDockLine(Guid.NewGuid(), Guid.NewGuid(), inbound, outbound);
        line.Receive(received);

        Assert.Equal(expected, CrossDockReader.MatchStatus(status, [line]));
    }

    [Fact]
    public void BuildLines_RefusesDuplicatesAndTooMuchOutbound()
    {
        var item = Guid.NewGuid();

        _ = Assert.Throws<FieldRuleViolationException>(() => CrossDockRules.BuildLines(Guid.NewGuid(), [Line(item, 1m, 0m), Line(item, 1m, 0m)]));
        _ = Assert.Throws<FieldRuleViolationException>(() => CrossDockRules.BuildLines(Guid.NewGuid(), [Line(item, 1m, 2m)]));
        Assert.Equal(1.5m, Assert.Single(CrossDockRules.BuildLines(Guid.NewGuid(), [Line(item, 1.5m, outbound: null)])).InboundQuantity);
    }

    [Fact]
    public async Task AdrGuard_BlocksOnlyWhenEnforced()
    {
        var item = new StockItem(Guid.NewGuid(), "SKU", "Item");
        var assessor = new Mock<IAdrLoadAssessor>();
        var violation = new AdrViolation("1090", "1402", "3", "4.3", "prohibited", "r", "reason");
        _ = assessor.Setup(a => a.AssessAsync(It.IsAny<IReadOnlyList<AdrLoadItem>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AdrAssessment(HasDangerousGoods: true, 10.555m, 1000m, RequiresFullAdr: false, Blocked: true, [violation], []));
        var items = new Mock<IRepository<StockItem>>();
        _ = items.Setup(r => r.ListAsync(It.IsAny<Expression<Func<StockItem, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([item]);
        item.Link(companyId: null, Guid.NewGuid());
        var clock = new Mock<IDateTimeProvider>();
        var guard = new CrossDockAdrGuard(assessor.Object, items.Object, clock.Object);
        var order = new CrossDockOrder(Guid.NewGuid(), "CD-1", new CrossDockHeader("A", "B", InboundDoorId: null, OutboundDoorId: null, PlannedInboundAt: null, PlannedOutboundAt: null, Notes: null));
        var lines = new[] { new CrossDockLine(order.Id, item.Id, 2m, 0m) };

        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => guard.ApplyAsync(order, lines, enforce: true, CancellationToken.None));
        await guard.ApplyAsync(order, lines, enforce: false, CancellationToken.None);

        Assert.True(order.AdrBlocked);
        Assert.Equal(10.56m, order.AdrTotalPoints);
    }

    [Fact]
    public void ClaimKey_IsStablePerCompanyAndOperator()
    {
        var tenant = Guid.NewGuid();
        var user = Guid.NewGuid();

        Assert.Equal(WmsOperatorClaim.KeyOf(tenant, companyId: null, user), new WmsOperatorClaim(tenant, companyId: null, user).Id);
        Assert.NotEqual(WmsOperatorClaim.KeyOf(tenant, companyId: null, user), WmsOperatorClaim.KeyOf(tenant, Guid.NewGuid(), user));
    }

    [Fact]
    public void ContainerTypes_KnowWhatCarries()
    {
        Assert.True(WmsContainerTypes.IsCarrier(WmsContainerTypes.EuroPallet));
        Assert.False(WmsContainerTypes.IsCarrier(WmsContainerTypes.Carton));
    }

    private static CrossDockLineInput Line(Guid item, decimal inbound, decimal? outbound) =>
        new(new Optional<Guid?>(item), new Optional<decimal?>(inbound), outbound is { } value ? new Optional<decimal?>(value) : default);
}
