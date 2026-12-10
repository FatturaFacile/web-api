// <copyright file="AuditLogTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.AiGovernance.AuditLogs;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiGovernance;

public sealed class AuditLogTests
{
    private readonly AiGovernanceHarness _h = new();

    [Fact]
    public async Task Filter_NarrowsTheRegisterByEveryCriterion()
    {
        var user = Guid.CreateVersion7();
        var a = await _h.AddLogAsync(e => e with { Status = AuditStatuses.BlockedBudget, UserId = user, RequiresHitl = true, HitlStatus = HitlStatuses.Pending, FeatureCode = FeatureCodes.Ocr, DataSensitivityClass = DataSensitivityClasses.Confidential, ProviderUsed = "openai", CorrelationId = "req_100%_A" });
        var b = await _h.AddLogAsync();
        var all = _h.Logs.Query();

        Assert.Equal([a], new AuditLogFilter(Status: AuditStatuses.BlockedBudget).Apply(all).ToList());
        Assert.Equal([a], new AuditLogFilter(HitlStatus: HitlStatuses.Pending).Apply(all).ToList());
        Assert.Equal([a], new AuditLogFilter(FeatureCode: FeatureCodes.Ocr).Apply(all).ToList());
        Assert.Equal([a], new AuditLogFilter(DataSensitivityClass: DataSensitivityClasses.Confidential).Apply(all).ToList());
        Assert.Equal([a], new AuditLogFilter(ProviderUsed: "openai").Apply(all).ToList());
        Assert.Equal([a], new AuditLogFilter(UserId: user.ToString()).Apply(all).ToList());
        Assert.Equal([a], new AuditLogFilter(RequiresHitl: "1").Apply(all).ToList());
        Assert.Equal([b], new AuditLogFilter(RequiresHitl: "false").Apply(all).ToList());
        Assert.Equal([a], new AuditLogFilter(Q: "100%_A").Apply(all).ToList());
        Assert.Equal(2, new AuditLogFilter().Apply(all).Count());
        Assert.Equal(2, new AuditLogFilter(UserId: "junk", RequiresHitl: "junk", From: "junk", To: "junk").Apply(all).Count());
        Assert.Throws<ArgumentNullException>(() => new AuditLogFilter().Apply(null!));
    }

    [Fact]
    public async Task Filter_ReadsADayRangeIncludingTheLastDay()
    {
        var log = await _h.AddLogAsync();
        var all = _h.Logs.Query();

        Assert.Single(new AuditLogFilter(From: "2026-06-15", To: "2026-06-15").Apply(all));
        Assert.Empty(new AuditLogFilter(From: "2026-06-16").Apply(all));
        Assert.Empty(new AuditLogFilter(To: "2026-06-14").Apply(all));
        Assert.Single(new AuditLogFilter(To: "2026-06-15T09:00:00Z").Apply(all));
        Assert.Empty(new AuditLogFilter(To: "2026-06-15T08:59:59Z").Apply(all));
        Assert.Equal(log, new AuditLogFilter(From: "2026-06-01").Apply(all).Single());
    }

    [Theory]
    [InlineData("true", true, true)]
    [InlineData("TRUE", true, true)]
    [InlineData("1", true, true)]
    [InlineData("false", false, true)]
    [InlineData("0", false, true)]
    [InlineData("yes", false, false)]
    [InlineData(null, false, false)]
    public void TryParseFlag_ReadsBooleansTheWayLaravelFiltersDo(string? text, bool value, bool valid)
    {
        Assert.Equal(valid, AuditLogFilter.TryParseFlag(text, out var parsed));
        Assert.Equal(value, parsed);
    }

    [Fact]
    public async Task FilterValidator_ReportsTheFiltersItCannotRead()
    {
        var valid = new ListAuditLogsQueryValidator();

        Assert.True((await valid.ValidateAsync(new ListAuditLogsQuery(GridRequest.Default, new AuditLogFilter(UserId: Guid.NewGuid().ToString(), RequiresHitl: "true", From: "2026-01-01", To: "2026-01-31")))).IsValid);
        Assert.True((await valid.ValidateAsync(new ListAuditLogsQuery(GridRequest.Default, new AuditLogFilter()))).IsValid);
        var result = await valid.ValidateAsync(new ListAuditLogsQuery(GridRequest.Default, new AuditLogFilter(UserId: "junk", RequiresHitl: "maybe", From: "nope", To: "never")));
        string[] fields = ["user_id", "requires_hitl", "from", "to"];
        string[] fieldsActual = [.. result.Errors.Select(e => e.PropertyName)];
        Assert.Equal(fields, fieldsActual);
        var order = await valid.ValidateAsync(new ListAuditLogsQuery(GridRequest.Default, new AuditLogFilter(From: "2026-02-01", To: "2026-01-01")));
        Assert.Equal("to", Assert.Single(order.Errors).PropertyName);
        var export = await new ExportAuditLogsQueryValidator().ValidateAsync(new ExportAuditLogsQuery(new AuditLogFilter(UserId: "junk"), "csv"));
        Assert.Equal("user_id", Assert.Single(export.Errors).PropertyName);
    }

    [Fact]
    public async Task List_PagesTheRegisterNewestFirst()
    {
        for (var index = 0; index < 3; index++)
        {
            _ = await _h.AddLogAsync();
        }

        var handler = new ListAuditLogsQueryHandler(_h.Logs, new GridQuery(new FakeQueryExecutor()));
        var result = await handler.Handle(new ListAuditLogsQuery(new GridRequest(page: 1, perPage: 2), new AuditLogFilter()), default);

        var page = result.Page!;
        Assert.Equal(3, page.Total);
        int[] sequences = [3, 2];
        int[] sequencesActual = [.. page.Items.Select(l => l.ChainSequence)];
        Assert.Equal(sequences, sequencesActual);
        Assert.All(page.Items, l => Assert.True(l.ContentIntact));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Get_ReadsARecordOrFailsWith404()
    {
        var log = await _h.AddLogAsync(e => e with { PiiCounts = new Dictionary<string, int>(StringComparer.Ordinal) { ["IBAN"] = 2 }, PromptPreview = "Pay [IBAN_1]" });
        var handler = new GetAuditLogQueryHandler(_h.Logs);

        var dto = await handler.Handle(new GetAuditLogQuery(log.Id), default);

        Assert.Equal(log.Id, dto.Id);
        Assert.Equal(2, dto.PiiEntitiesDetectedCount);
        Assert.Equal(2, dto.PiiEntityTypesSummary["IBAN"]);
        Assert.Equal("Pay [IBAN_1]", dto.PromptSanitizedPreview);
        Assert.True(dto.ContentIntact);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetAuditLogQuery(Guid.NewGuid()), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
        Assert.Throws<ArgumentNullException>(() => AuditLogDto.From(null!));
    }

    [Fact]
    public async Task Verify_DelegatesToTheLogger()
    {
        _ = await _h.AddLogAsync();
        var handler = new VerifyAuditChainQueryHandler(_h.Logger);

        var chain = await handler.Handle(new VerifyAuditChainQuery(), default);

        Assert.Equal(new AuditChainDto(Valid: true, 1, BrokenAt: null), chain);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Export_WritesACsvFileWithNeutralisedCells()
    {
        _ = await _h.AddLogAsync(e => e with { CorrelationId = "=SUM(A1)", ProviderUsed = "open ai", ModelUsed = "say \"hi\"", RegionCode = "C,H" });
        var handler = new ExportAuditLogsQueryHandler(_h.Logs, _h.Logger, _h.Query, _h.Clock.Object);

        var export = await handler.Handle(new ExportAuditLogsQuery(new AuditLogFilter(), null), default);

        Assert.Null(export.Json);
        Assert.Equal("ai-audit-register-20260615-090000.csv", export.File!.FileName);
        var lines = Encoding.UTF8.GetString(export.File.Content.Span).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(string.Join(',', AuditLogExportRows.Columns), lines[0]);
        Assert.Contains("'=SUM(A1)", lines[1], StringComparison.Ordinal);
        Assert.Contains("\"open ai\"", lines[1], StringComparison.Ordinal);
        Assert.Contains("\"say \"\"hi\"\"\"", lines[1], StringComparison.Ordinal);
        Assert.Contains("\"C,H\"", lines[1], StringComparison.Ordinal);
        Assert.Equal("text/csv; charset=UTF-8", AuditLogExport.CsvContentType);
    }

    [Fact]
    public async Task Export_ReturnsTheJsonRowsWithTheVerifiedChain()
    {
        _ = await _h.AddLogAsync();
        var second = await _h.AddLogAsync(e => e with { RequiresHitl = true, HitlStatus = HitlStatuses.Pending, UserId = _h.UserId });
        second.Decide(approve: true, _h.UserId, AiGovernanceHarness.Now, "fine");
        var handler = new ExportAuditLogsQueryHandler(_h.Logs, _h.Logger, _h.Query, _h.Clock.Object);

        var export = await handler.Handle(new ExportAuditLogsQuery(new AuditLogFilter(), "JSON"), default);

        Assert.Null(export.File);
        Assert.True(export.Json!.Chain.Valid);
        Assert.Equal(2, export.Json.Rows.Count);
        Assert.Equal("2", export.Json.Rows[1]["chain_sequence"]);
        Assert.Equal("1", export.Json.Rows[1]["requires_hitl"]);
        Assert.Equal("0", export.Json.Rows[0]["requires_hitl"]);
        Assert.Equal("approved", export.Json.Rows[1]["hitl_status"]);
        Assert.Equal("2026-06-15T09:00:00+00:00", export.Json.Rows[1]["hitl_reviewed_at"]);
        Assert.Equal(string.Empty, export.Json.Rows[0]["hitl_reviewed_at"]);
        Assert.Equal(_h.UserId.ToString("D"), export.Json.Rows[1]["user_id"]);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public void ExportRows_NeutraliseFormulasAndQuoteLikeFputcsv()
    {
        Assert.Equal("'=1", AuditLogExportRows.Safe("=1"));
        Assert.Equal("'+1", AuditLogExportRows.Safe("+1"));
        Assert.Equal("'-1", AuditLogExportRows.Safe("-1"));
        Assert.Equal("'@x", AuditLogExportRows.Safe("@x"));
        Assert.Equal("'\tx", AuditLogExportRows.Safe("\tx"));
        Assert.Equal("'\rx", AuditLogExportRows.Safe("\rx"));
        Assert.Equal("plain", AuditLogExportRows.Safe("plain"));
        Assert.Equal(string.Empty, AuditLogExportRows.Safe(string.Empty));
        Assert.Throws<ArgumentNullException>(() => AuditLogExportRows.Safe(null!));
        var csv = Encoding.UTF8.GetString(AuditLogExportRows.ToCsv([["a", "b c", "d\\\"e", "x\ny"]]));
        Assert.Equal("a,\"b c\",\"d\\\"e\",\"x\ny\"\n", csv);
        Assert.Throws<ArgumentNullException>(() => AuditLogExportRows.ToCsv(null!));
        Assert.Throws<ArgumentNullException>(() => AuditLogExportRows.Cells(null!));
        Assert.Equal(20, AuditLogExportRows.Columns.Count);
    }
}
