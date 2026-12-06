// <copyright file="GrIrClosingReverserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrClosingReverserTests : IDisposable
{
    private static readonly DateOnly End = new(2026, 11, 30);

    private readonly ProcurementHarness _harness = new();
    private readonly GrIrTestData _data;

    public GrIrClosingReverserTests()
    {
        _data = new GrIrTestData(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Reverse_UsesThePlannedDateByDefault()
    {
        var run = _data.AddRun("2026-11", 40m, End);
        var user = Guid.NewGuid();

        _harness.Service<GrIrClosingReverser>().Reverse(run, "Invoice arrived", null, user);

        Assert.Equal((GrIrClosingStatuses.Reversed, GrIrClosingStatuses.ReversalPosted, new DateOnly(2026, 12, 1), "Invoice arrived", user, _harness.Now), (run.Status, run.ReversalStatus, run.ReversalDate, run.ReversalReason, run.ReversedBy, run.ReversedAt));
    }

    [Fact]
    public void Reverse_AcceptsAnExplicitDateAfterThePeriodEnd()
    {
        var run = _data.AddRun("2026-11", 40m, End);

        _harness.Service<GrIrClosingReverser>().Reverse(run, null, new DateOnly(2027, 1, 15), null);

        Assert.Equal(new DateOnly(2027, 1, 15), run.ReversalDate);
    }

    [Fact]
    public void Reverse_ADateOnOrBeforeThePeriodEndIsRefused()
    {
        var run = _data.AddRun("2026-11", 40m, End);

        var error = Assert.Throws<RequestValidationException>(() => _harness.Service<GrIrClosingReverser>().Reverse(run, null, End, null));

        Assert.Contains("reversal_date", error.Errors.Keys);
        Assert.Equal(GrIrClosingStatuses.Posted, run.Status);
    }

    [Fact]
    public void Reverse_AClosingWithoutAccrualIsRefused()
    {
        var run = _data.AddRun("2026-11", 0m, End);

        var error = Assert.Throws<RequestValidationException>(() => _harness.Service<GrIrClosingReverser>().Reverse(run, null, null, null));

        Assert.Contains("status", error.Errors.Keys);
    }

    [Fact]
    public void Reverse_AClosingThatWasReversedIsRefused()
    {
        var run = _data.AddRun("2026-11", 40m, End);
        var reverser = _harness.Service<GrIrClosingReverser>();
        reverser.Reverse(run, null, null, null);

        var error = Assert.Throws<RequestValidationException>(() => reverser.Reverse(run, null, null, null));

        Assert.Contains("status", error.Errors.Keys);
    }

    [Fact]
    public void ReverseWhenDue_ReversesAPendingClosingWhoseDateHasCome()
    {
        var run = _data.AddRun("2026-11", 40m, End);

        _harness.Service<GrIrClosingReverser>().ReverseWhenDue(run, new DateOnly(2026, 12, 1), null);

        Assert.Equal(GrIrClosingStatuses.ReversalPosted, run.ReversalStatus);
    }

    [Fact]
    public void ReverseWhenDue_LeavesAClosingThatIsNotDueOrNotPending()
    {
        var notDue = _data.AddRun("2026-11", 40m, End);
        var noAccrual = _data.AddRun("2026-10", 0m, new DateOnly(2026, 10, 31));
        var reverser = _harness.Service<GrIrClosingReverser>();

        reverser.ReverseWhenDue(notDue, new DateOnly(2026, 11, 30), null);
        reverser.ReverseWhenDue(noAccrual, new DateOnly(2027, 1, 1), null);

        Assert.Equal(GrIrClosingStatuses.ReversalPending, notDue.ReversalStatus);
        Assert.Equal(GrIrClosingStatuses.ReversalNotRequired, noAccrual.ReversalStatus);
    }

    [Fact]
    public void Methods_RejectANullClosing()
    {
        var reverser = _harness.Service<GrIrClosingReverser>();

        Assert.Throws<ArgumentNullException>(() => reverser.Reverse(null!, null, null, null));
        Assert.Throws<ArgumentNullException>(() => reverser.ReverseWhenDue(null!, End, null));
    }
}
