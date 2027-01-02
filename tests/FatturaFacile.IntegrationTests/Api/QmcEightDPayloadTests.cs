// <copyright file="QmcEightDPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.QualityMaintenance;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class QmcEightDPayloadTests
{
    private static readonly Guid Id = Guid.Parse("11111111-2222-3333-4444-555555555555");

    [Fact]
    public async Task Discipline_ReadsTheTeamTheActionsAndThePreventionItems()
    {
        var user = Id.ToString("D");
        var body = Json($$"""
            {
              "members": [ { "user_id": "{{user}}", "role": "champion" }, 5 ],
              "actions": [ { "description": "Block", "responsible_id": "{{user}}", "due_date": "2031-05-06", "done": true }, "x" ],
              "items": [ { "type": "fmea", "description": "Update", "done": false }, null ]
            }
            """);

        var team = await Discipline(1, body);
        var containment = await Discipline(3, body);
        var prevention = await Discipline(7, body);

        Assert.Equal([new EightDTeamMember(Id, "champion"), new EightDTeamMember(null, null)], team.Members);
        Assert.Equal([new EightDContainmentStep("Block", Id, new DateOnly(2031, 5, 6), true), new EightDContainmentStep(null, null, null, null)], containment.Steps);
        Assert.Equal([new EightDPreventionItem("fmea", "Update", false), new EightDPreventionItem(null, null, null)], prevention.Items);
    }

    [Fact]
    public async Task Discipline_ReadsTheRootCauseAnalysis()
    {
        var command = await Discipline(4, Json(/*lang=json,strict*/ """{ "why_chain": ["a", 5, "b"], "ishikawa": { "man": ["tired", 2], "machine": "worn" }, "escape_point": "gate" }"""));
        var empty = await Discipline(4, Json("{}"));

        Assert.Equal(["a", "b"], command.WhyChain);
        Assert.Equal(["tired"], command.Ishikawa["man"]);
        Assert.Empty(command.Ishikawa["machine"]);
        Assert.Equal("gate", command.EscapePoint.Value);
        Assert.Empty(empty.WhyChain);
        Assert.Empty(empty.Ishikawa);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    public async Task Discipline_AnEmptyBodyReadsNothing(int discipline)
    {
        var command = await Discipline(discipline, Json("{}"));

        Assert.Equal((Id, discipline), (command.Id, command.Discipline));
        Assert.Empty(command.Members);
        Assert.Empty(command.Steps);
        Assert.Empty(command.Items);
    }

    [Fact]
    public async Task Discipline_ReportsTheRowFieldsOfTheWrongType()
    {
        var body = Json(/*lang=json,strict*/ """{ "members": [ { "user_id": "nope" } ] }""");

        Assert.Equal(["members.0.user_id"], await RefusedAsync(() => Discipline(1, body)));
    }

    [Fact]
    public async Task Opening_ReadsTheNonConformitiesAndKeepsAnUnknownOneAsEmpty()
    {
        var command = await Opening(Json($$"""{ "title": "Leak", "ncr_ids": ["{{Id}}", "x", 5] }"""));
        var cleared = await Opening(Json(/*lang=json,strict*/ """{ "ncr_ids": null }"""));
        var untouched = await Opening(Json("{}"));

        Assert.Equal([Id, Guid.Empty, Guid.Empty], command.NcrIds.Value);
        Assert.Empty(cleared.NcrIds.Value!);
        Assert.False(untouched.NcrIds.HasValue);
    }

    [Fact]
    public async Task ClosureAndCancellation_AcceptNoBody()
    {
        var none = default(JsonElement);
        var body = Json(/*lang=json,strict*/ """{ "recognition_notes": "thanks", "closure_notes": "done", "reason": "duplicate" }""");

        var bare = await QmcEightDPayload.ClosureAsync(Id, none, new AcceptAllValidator<CloseEightDReportCommand>(), CancellationToken.None);
        var closed = await QmcEightDPayload.ClosureAsync(Id, body, new AcceptAllValidator<CloseEightDReportCommand>(), CancellationToken.None);
        var unexplained = await QmcEightDPayload.CancellationAsync(Id, none, new AcceptAllValidator<CancelEightDReportCommand>(), CancellationToken.None);
        var cancelled = await QmcEightDPayload.CancellationAsync(Id, body, new AcceptAllValidator<CancelEightDReportCommand>(), CancellationToken.None);

        Assert.False(bare.ClosureNotes.HasValue);
        Assert.Equal(("thanks", "done"), (closed.RecognitionNotes.Value, closed.ClosureNotes.Value));
        Assert.False(unexplained.Reason.HasValue);
        Assert.Equal("duplicate", cancelled.Reason.Value);
    }

    private static Task<SaveEightDDisciplineCommand> Discipline(int discipline, JsonElement body) =>
        QmcEightDPayload.DisciplineAsync(Id, discipline, body, new AcceptAllValidator<SaveEightDDisciplineCommand>(), CancellationToken.None);

    private static Task<OpenEightDReportCommand> Opening(JsonElement body) =>
        QmcEightDPayload.OpeningAsync(body, new AcceptAllValidator<OpenEightDReportCommand>(), CancellationToken.None);
}
