// <copyright file="SwissVatFlowBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Returns;

public sealed class SwissVatFlowBuilderTests
{
    [Fact]
    public void ADraft_StartsWithTheCalculation()
    {
        var flow = SwissVatFlowBuilder.Build(Draft(), []);

        Assert.Equal(("prepare", "calculate", null), (flow.CurrentStep, flow.NextAction, flow.Form));
        Assert.Equal(["current", "pending", "pending", "pending"], flow.Steps.Select(s => s.Status));
    }

    [Fact]
    public async Task AFailedQuadratura_AsksForANewCalculation()
    {
        var swissReturn = await new SwissVatHarness().CalculateAsync(new CalculateSwissVatPeriodCommand { FiscalYear = 2026, PeriodNumber = 1, ReductionsBox235 = 5m });

        var flow = SwissVatFlowBuilder.Build(swissReturn, []);

        Assert.Equal(("validate", "recalculate"), (flow.CurrentStep, flow.NextAction));
        Assert.Equal(["completed", "current", "pending", "pending"], flow.Steps.Select(s => s.Status));
    }

    [Fact]
    public async Task AFinalizedReturn_IsExportedAndThenComplete()
    {
        var swissReturn = await new SwissVatHarness().CalculateAsync();
        swissReturn.Finalize(null, DateTime.UtcNow);
        var failed = Export(swissReturn, valid: false);

        var open = SwissVatFlowBuilder.Build(swissReturn, [failed]);
        var done = SwissVatFlowBuilder.Build(swissReturn, [failed, Export(swissReturn, valid: true)]);

        Assert.Equal(("export", "export-xml"), (open.CurrentStep, open.NextAction));
        Assert.Null(done.CurrentStep);
        Assert.Null(done.NextAction);
        Assert.All(done.Steps, s => Assert.True(s.Completed));
        Assert.Throws<ArgumentNullException>(() => SwissVatFlowBuilder.Build(null!, []));
        Assert.Throws<ArgumentNullException>(() => SwissVatFlowBuilder.Build(swissReturn, null!));
    }

    private static SwissVatReturn Draft() => new(2026, "quarterly", 1, "2026-Q1", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));

    private static SwissVatXmlExport Export(SwissVatReturn swissReturn, bool valid)
    {
        var export = new SwissVatXmlExport(swissReturn.Id, "effective", "2026-Q1", "f.xml", "<x/>", new string('a', 64), DateTime.UtcNow);
        export.RecordValidation(valid, true, "[]");
        return export;
    }
}
