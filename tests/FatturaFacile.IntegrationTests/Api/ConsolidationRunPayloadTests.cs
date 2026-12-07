// <copyright file="ConsolidationRunPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Consolidation;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ConsolidationRunPayloadTests
{
    [Fact]
    public async Task Run_ReadsThePeriod()
    {
        var group = Guid.NewGuid();
        var period = Guid.NewGuid();

        var command = await ConsolidationRunPayload.ReadRunAsync(group, JsonElement.Parse($$"""{ "fiscal_period_id": "{{period}}" }"""), new PassRun(), CancellationToken.None);

        Assert.Equal(group, command.GroupId);
        Assert.Equal(period, command.FiscalPeriodId);
    }

    [Fact]
    public async Task Run_AnEmptyObjectLeavesThePeriodUnset()
    {
        var command = await ConsolidationRunPayload.ReadRunAsync(Guid.NewGuid(), JsonElement.Parse("{}"), new PassRun(), CancellationToken.None);

        Assert.Null(command.FiscalPeriodId);
    }

    [Fact]
    public async Task Run_ReportsATypeError()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            ConsolidationRunPayload.ReadRunAsync(Guid.NewGuid(), JsonElement.Parse("""{ "fiscal_period_id": 5 }"""), new PassRun(), CancellationToken.None));

        Assert.Equal(["fiscal_period_id"], error.Errors.Keys);
    }

    [Fact]
    public void List_ReadsTheOptionalPeriod()
    {
        var group = Guid.NewGuid();
        var period = Guid.NewGuid();

        var filtered = ConsolidationRunPayload.ReadList(group, Query(("fiscal_period_id", period.ToString())));
        var all = ConsolidationRunPayload.ReadList(group, Query());

        Assert.Equal(new ListConsolidationRunsQuery(group, period), filtered);
        Assert.Equal(new ListConsolidationRunsQuery(group, null), all);
    }

    [Fact]
    public void List_ReportsAPeriodThatIsNotAUuid()
    {
        var error = Assert.Throws<RequestValidationException>(() => ConsolidationRunPayload.ReadList(Guid.NewGuid(), Query(("fiscal_period_id", "x"))));

        Assert.Equal(["fiscal_period_id"], error.Errors.Keys);
    }

    [Fact]
    public void Reconciliation_ReadsThePeriod()
    {
        var group = Guid.NewGuid();
        var period = Guid.NewGuid();

        var query = ConsolidationRunPayload.ReadReconciliation(group, Query(("fiscal_period_id", period.ToString())));
        var empty = ConsolidationRunPayload.ReadReconciliation(group, Query());

        Assert.Equal((group, period), (query.GroupId, query.FiscalPeriodId));
        Assert.Null(empty.FiscalPeriodId);
    }

    [Fact]
    public void Reconciliation_ReportsAPeriodThatIsNotAUuid()
    {
        var error = Assert.Throws<RequestValidationException>(() => ConsolidationRunPayload.ReadReconciliation(Guid.NewGuid(), Query(("fiscal_period_id", "x"))));

        Assert.Equal(["fiscal_period_id"], error.Errors.Keys);
    }

    [Fact]
    public void Reclassified_ReadsTheScheme()
    {
        var run = Guid.NewGuid();
        var scheme = Guid.NewGuid();

        var query = ConsolidationRunPayload.ReadReclassified(run, Query(("scheme_id", scheme.ToString())));
        var empty = ConsolidationRunPayload.ReadReclassified(run, Query());

        Assert.Equal((run, scheme), (query.RunId, query.SchemeId));
        Assert.Null(empty.SchemeId);
    }

    [Fact]
    public void Reclassified_ReportsASchemeThatIsNotAUuid()
    {
        var error = Assert.Throws<RequestValidationException>(() => ConsolidationRunPayload.ReadReclassified(Guid.NewGuid(), Query(("scheme_id", "x"))));

        Assert.Equal(["scheme_id"], error.Errors.Keys);
    }

    private static QueryCollection Query(params (string Key, string Value)[] values) =>
        new(values.ToDictionary(v => v.Key, v => new Microsoft.Extensions.Primitives.StringValues(v.Value), StringComparer.Ordinal));

    private sealed class PassRun : AbstractValidator<RunConsolidationCommand>;
}
