// <copyright file="ConsolidationRunDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationRunDtoTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public void From_CopiesTheRunAndKeepsTheSnapshotsAsJson()
    {
        var group = _harness.AddGroup();
        var run = _harness.AddRun(group, version: 3);
        run.Snapshot(/*lang=json,strict*/ "[{\"tenant_id\":\"x\"}]", "[]", /*lang=json,strict*/ "[{\"currency\":\"CHF\"}]", "[\"careful\"]", /*lang=json,strict*/ "{\"net_income\":\"1.0000\"}", "{}");

        var dto = ConsolidationRunDto.From(run, adjustments: null);

        Assert.Equal((run.Id, group.Id, run.FiscalPeriodId, 3, "completed", "EUR"), (dto.Id, dto.GroupId, dto.FiscalPeriodId, dto.Version, dto.Status, dto.GroupCurrency));
        Assert.Equal(("2026-01-01", "2026-01-01", "2026-01-31", "fingerprint"), (dto.YearStart, dto.PeriodStart, dto.PeriodEnd, dto.InputFingerprint));
        Assert.Equal("x", dto.Members[0].GetProperty("tenant_id").GetString());
        Assert.Equal("CHF", dto.Rates[0].GetProperty("currency").GetString());
        Assert.Equal("careful", dto.Warnings[0].GetString());
        Assert.Equal("1.0000", dto.Totals.GetProperty("net_income").GetString());
        Assert.Null(dto.Adjustments);
        Assert.Null(dto.LockedAt);
        Assert.Null(dto.LockedBy);
        Assert.Null(dto.CreatedAt);
        Assert.Null(dto.CreatedBy);
    }

    [Fact]
    public void From_ShowsTheLockAndTheAdjustments()
    {
        var run = _harness.AddRun(_harness.AddGroup(), locked: true);
        var adjustments = new List<ConsolidationAdjustmentDto>();

        var dto = ConsolidationRunDto.From(run, adjustments);

        Assert.Equal("locked", dto.Status);
        Assert.StartsWith("2026-02-01", dto.LockedAt, StringComparison.Ordinal);
        Assert.Equal(_harness.UserId, dto.LockedBy);
        Assert.Same(adjustments, dto.Adjustments);
        Assert.Equal(JsonValueKind.Array, dto.Members.ValueKind);
        Assert.Equal(JsonValueKind.Object, dto.Totals.ValueKind);
    }

    [Fact]
    public void From_RejectsANullRun() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidationRunDto.From(null!, adjustments: null));
}
