// <copyright file="ClmObligationValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Obligations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Clm;

namespace FatturaFacile.UnitTests.Application.Clm;

public sealed class ClmObligationValidatorTests
{
    private static readonly CreateClmObligationCommandValidator CreateValidator = new();
    private static readonly UpdateClmObligationCommandValidator UpdateValidator = new();
    private static readonly CompleteClmObligationCommandValidator CompleteValidator = new();
    private static readonly WaiveClmObligationCommandValidator WaiveValidator = new();

    [Fact]
    public void Create_NeedsTheTitleTheKindAndTheDueDay()
    {
        var result = CreateValidator.Validate(new CreateClmObligationCommand(Guid.NewGuid()));

        Assert.Equal(new[] { "due_date", "obligation_type", "title" }, Fields(result));
    }

    [Fact]
    public void Create_AcceptsAFilledForm()
    {
        var result = CreateValidator.Validate(Filled(new CreateClmObligationCommand(Guid.NewGuid())));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Create_RejectsUnknownKindsStatesAndRules()
    {
        var command = Filled(new CreateClmObligationCommand(Guid.NewGuid())) with
        {
            ObligationType = new Optional<string?>("Nope"),
            Status = new Optional<string?>("Nope"),
            RecurrenceRule = new Optional<string?>("FREQ=HOURLY"),
        };

        var result = CreateValidator.Validate(command);

        Assert.Equal(new[] { "obligation_type", "recurrence_rule", "status" }, Fields(result));
    }

    [Fact]
    public void Create_RejectsTooLongTexts()
    {
        var command = Filled(new CreateClmObligationCommand(Guid.NewGuid())) with
        {
            Title = new Optional<string?>(new string('t', ClmContractObligation.TitleMaxLength + 1)),
            Description = new Optional<string?>(new string('d', 3001)),
            RecurrenceRule = new Optional<string?>(new string('r', 256)),
        };

        var result = CreateValidator.Validate(command);

        Assert.Equal(new[] { "description", "recurrence_rule", "title" }, Fields(result));
    }

    [Fact]
    public void Update_AcceptsAnEmptyForm_ButNotAFieldSentEmpty()
    {
        Assert.True(UpdateValidator.Validate(new UpdateClmObligationCommand(Guid.NewGuid())).IsValid);

        var result = UpdateValidator.Validate(new UpdateClmObligationCommand(Guid.NewGuid())
        {
            Title = new Optional<string?>(value: null),
            ObligationType = new Optional<string?>(value: null),
            DueDate = new Optional<DateOnly?>(value: null),
            Status = new Optional<string?>(value: null),
        });

        Assert.Equal(new[] { "due_date", "obligation_type", "status", "title" }, Fields(result));
    }

    [Fact]
    public void Update_AcceptsAValidRule_AndABlankOne()
    {
        var valid = UpdateValidator.Validate(new UpdateClmObligationCommand(Guid.NewGuid()) { RecurrenceRule = new Optional<string?>("FREQ=YEARLY;INTERVAL=2") });
        var blank = UpdateValidator.Validate(new UpdateClmObligationCommand(Guid.NewGuid()) { RecurrenceRule = new Optional<string?>("  ") });

        Assert.True(valid.IsValid);
        Assert.True(blank.IsValid);
    }

    [Fact]
    public void CompleteAndWaive_LimitTheNotes()
    {
        Assert.True(CompleteValidator.Validate(new CompleteClmObligationCommand(Guid.NewGuid(), null, new string('n', ClmObligationRules.NotesMaxLength))).IsValid);
        Assert.False(CompleteValidator.Validate(new CompleteClmObligationCommand(Guid.NewGuid(), null, new string('n', ClmObligationRules.NotesMaxLength + 1))).IsValid);
        Assert.True(WaiveValidator.Validate(new WaiveClmObligationCommand(Guid.NewGuid(), null)).IsValid);
        Assert.False(WaiveValidator.Validate(new WaiveClmObligationCommand(Guid.NewGuid(), new string('n', ClmObligationRules.NotesMaxLength + 1))).IsValid);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("   ", null)]
    [InlineData("  FREQ=DAILY ", "FREQ=DAILY")]
    public void NormalizeRule_TrimsAndDropsBlanks(string? rule, string? expected) =>
        Assert.Equal(expected, ClmObligationRules.NormalizeRule(rule));

    private static T Filled<T>(T command)
        where T : ClmObligationFields =>
        command with
        {
            Title = new Optional<string?>("Deliver"),
            ObligationType = new Optional<string?>(ClmObligationTypes.Deliverable),
            DueDate = new Optional<DateOnly?>(new DateOnly(2027, 1, 31)),
        };

    private static string[] Fields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
