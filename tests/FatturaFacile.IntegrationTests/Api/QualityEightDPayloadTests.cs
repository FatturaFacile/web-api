// <copyright file="QualityEightDPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Quality;
using FatturaFacile.Application.Quality.EightD;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class QualityEightDPayloadTests
{
    private static readonly Guid Id = Guid.Parse("11111111-2222-3333-4444-555555555555");

    [Fact]
    public async Task Change_ReadsTheStructuredFields()
    {
        var body = Json($$"""
            {
              "team_member_ids": ["{{Id}}", "x"],
              "problem_description": { "who": "line 2", "what": 5 },
              "ishikawa": { "man": ["tired", 2], "machine": "worn" },
              "five_whys": [ { "why": "w1", "answer": "a1" }, { "why": 3 }, "x" ]
            }
            """);

        var command = await Change(body);

        Assert.Equal([Id, Guid.Empty], command.TeamMemberIds.Value);
        Assert.Contains("line 2", command.ProblemDescription.Value!.Values);
        Assert.Equal(["tired"], command.Ishikawa.Value!["man"]);
        Assert.Empty(command.Ishikawa.Value["machine"]);
        Assert.Equal(
            [new QualityEightDFiveWhy("w1", "a1"), new QualityEightDFiveWhy(string.Empty, string.Empty), new QualityEightDFiveWhy(string.Empty, string.Empty)],
            command.FiveWhys.Value);
    }

    [Fact]
    public async Task Change_NullStructuredFieldsReadAsCleared()
    {
        var command = await Change(Json(/*lang=json,strict*/ """{ "team_member_ids": null, "problem_description": null, "ishikawa": null, "five_whys": null }"""));

        Assert.Empty(command.TeamMemberIds.Value!);
        Assert.All(command.ProblemDescription.Value!.Values, Assert.Null);
        Assert.Empty(command.Ishikawa.Value!);
        Assert.Empty(command.FiveWhys.Value!);
    }

    [Fact]
    public async Task ChangeAndOpening_LeaveUnsentFieldsAbsent()
    {
        var change = await Change(Json("{}"));
        var opening = await Opening(Json("{}"));

        Assert.False(change.TeamMemberIds.HasValue);
        Assert.False(change.ProblemDescription.HasValue);
        Assert.False(change.Ishikawa.HasValue);
        Assert.False(change.FiveWhys.HasValue);
        Assert.False(opening.NcrIds.HasValue);
    }

    [Fact]
    public async Task Opening_ReadsTheNonConformities()
    {
        var command = await Opening(Json($$"""{ "ncr_ids": ["{{Id}}", "x"] }"""));
        var cleared = await Opening(Json(/*lang=json,strict*/ """{ "ncr_ids": null }"""));

        Assert.Equal([Id, Guid.Empty], command.NcrIds.Value);
        Assert.Empty(cleared.NcrIds.Value!);
    }

    private static Task<UpdateQualityEightDCommand> Change(JsonElement body) =>
        QualityEightDPayload.ChangeAsync(Id, body, new AcceptAllValidator<UpdateQualityEightDCommand>(), CancellationToken.None);

    private static Task<OpenQualityEightDCommand> Opening(JsonElement body) =>
        QualityEightDPayload.OpeningAsync(body, new AcceptAllValidator<OpenQualityEightDCommand>(), CancellationToken.None);
}
