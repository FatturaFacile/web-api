// <copyright file="OutboxRequestValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Catalog;
using FatturaFacile.Application.Outbox.DeadLetters;
using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.UnitTests.Outbox;

public sealed class OutboxRequestValidationTests
{
    private static readonly string LongType = new('a', DomainEventInvariants.MaxEventTypeLength + 1);

    private readonly ITranslator _translator = Mock.Of<ITranslator>();

    [Fact]
    public async Task Replay_NeedsASelectionOrAll()
    {
        var validator = new ReplayDeadLettersCommandValidator(_translator);

        Assert.False((await validator.ValidateAsync(new ReplayDeadLettersCommand())).IsValid);
        Assert.False((await validator.ValidateAsync(new ReplayDeadLettersCommand(MessageIds: []))).IsValid);
        Assert.True((await validator.ValidateAsync(new ReplayDeadLettersCommand(All: true))).IsValid);
        Assert.True((await validator.ValidateAsync(new ReplayDeadLettersCommand(EventType: "a.b"))).IsValid);
        Assert.True((await validator.ValidateAsync(new ReplayDeadLettersCommand(AggregateId: Guid.CreateVersion7()))).IsValid);
        Assert.True((await validator.ValidateAsync(new ReplayDeadLettersCommand([Guid.CreateVersion7()]))).IsValid);
    }

    [Fact]
    public async Task Replay_LimitsTheSelection()
    {
        var validator = new ReplayDeadLettersCommandValidator(_translator);
        var tooMany = Enumerable.Range(0, ReplayDeadLettersCommand.MaxMessages + 1).Select(_ => Guid.CreateVersion7()).ToList();

        var result = await validator.ValidateAsync(new ReplayDeadLettersCommand(tooMany, EventType: LongType));

        Assert.Equal(["message_ids", "event_type"], result.Errors.Select(e => e.PropertyName));
        Assert.Equal(
            [OutboxValidationKeys.TooManyMessages, OutboxValidationKeys.EventType],
            result.Errors.Select(e => ((ValidationMessageKey)e.CustomState).Key));
    }

    [Fact]
    public async Task List_LimitsTheEventType()
    {
        var validator = new ListDeadLettersQueryValidator(_translator);
        var grid = GridRequest.Parse([]);

        Assert.True((await validator.ValidateAsync(new ListDeadLettersQuery(grid))).IsValid);
        Assert.False((await validator.ValidateAsync(new ListDeadLettersQuery(grid, LongType))).IsValid);
    }

    [Theory]
    [InlineData("a.b", 1, 0)]
    [InlineData(" ", 1, 1)]
    [InlineData("a.b", 0, 1)]
    [InlineData("", -1, 2)]
    public async Task Schema_NeedsATypeAndAPositiveVersion(string type, int version, int errors)
    {
        var result = await new GetEventSchemaQueryValidator(_translator).ValidateAsync(new GetEventSchemaQuery(type, version));

        Assert.Equal(errors, result.Errors.Count);
    }

    [Fact]
    public async Task Translation_FallsBackToEnglish()
    {
        var translator = new Mock<ITranslator>();

        Assert.Equal("English", await translator.Object.MessageAsync(OutboxValidationKeys.Version, "English", CancellationToken.None));
    }

    [Fact]
    public void Refusals_CarryTheirStatusKeyAndParameters()
    {
        var breaking = OutboxErrors.SchemaBreaking("a.b", 2, ["x", "y"]);
        var missing = OutboxErrors.SchemaNotFound("a.b", 3);
        var replay = OutboxErrors.DeadLetterNotFound();

        Assert.Equal((409, "event.schema.breaking"), (breaking.Status, breaking.Code));
        Assert.Contains("x; y", breaking.Message, StringComparison.Ordinal);
        Assert.Equal((404, "event.schema.notFound"), (missing.Status, missing.Code));
        Assert.Equal((404, "outbox.deadLetterNotFound"), (replay.Status, replay.Code));
        Assert.Equal(3, missing.Parameters!["version"]);
    }
}
