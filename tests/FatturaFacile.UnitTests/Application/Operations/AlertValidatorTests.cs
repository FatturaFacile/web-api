// <copyright file="AlertValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Operations.Alerts;

namespace FatturaFacile.UnitTests.Application.Operations;

public sealed class AlertValidatorTests
{
    private static readonly DateTime Start = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_MinimalValidPayload_Passes() =>
        Assert.True(new CreateAlertCommandValidator().Validate(new CreateAlertCommand { Title = Set<string?>("VAT due") }).IsValid);

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    [InlineData(true, "   ")]
    public void Create_TitleIsRequired(bool supplied, string? title)
    {
        var command = new CreateAlertCommand { Title = supplied ? Set(title) : default };

        Assert.Equal(["title"], ErrorFields(new CreateAlertCommandValidator().Validate(command)));
    }

    [Fact]
    public void Update_EmptyPayload_Passes() =>
        Assert.True(new UpdateAlertCommandValidator().Validate(new UpdateAlertCommand(Guid.NewGuid())).IsValid);

    [Fact]
    public void Update_SuppliedTitle_MustBeFilled() =>
        Assert.Equal(["title"], ErrorFields(new UpdateAlertCommandValidator().Validate(new UpdateAlertCommand(Guid.NewGuid()) { Title = Set<string?>(null) })));

    [Fact]
    public void LengthsAreLimited()
    {
        var command = new CreateAlertCommand { Title = Set<string?>(new string('t', 256)), Message = Set<string?>(new string('m', 2001)) };

        Assert.Equal(["message", "title"], ErrorFields(new CreateAlertCommandValidator().Validate(command)));
        Assert.True(new CreateAlertCommandValidator().Validate(command with { Title = Set<string?>(new string('t', 255)), Message = Set<string?>(new string('m', 2000)) }).IsValid);
        Assert.True(new CreateAlertCommandValidator().Validate(command with { Title = Set<string?>("ok"), Message = Set<string?>(null) }).IsValid);
    }

    [Theory]
    [InlineData("info", true)]
    [InlineData("critical", true)]
    [InlineData("urgent", false)]
    [InlineData(null, false)]
    public void Severity_MustBeKnownWhenSupplied(string? severity, bool valid)
    {
        var command = new CreateAlertCommand { Title = Set<string?>("ok"), Severity = Set<string?>(severity) };

        Assert.Equal(valid, new CreateAlertCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void Target_TypeAndIdGoTogether()
    {
        var validator = new CreateAlertCommandValidator();
        var baseCommand = new CreateAlertCommand { Title = Set<string?>("ok") };

        Assert.True(validator.Validate(baseCommand with { AlertableType = Set<string?>("contact"), AlertableId = Set<Guid?>(Guid.NewGuid()) }).IsValid);
        Assert.Equal(["alertable_id"], ErrorFields(validator.Validate(baseCommand with { AlertableType = Set<string?>("contact") })));
        Assert.Equal(["alertable_type"], ErrorFields(validator.Validate(baseCommand with { AlertableId = Set<Guid?>(Guid.NewGuid()) })));
        Assert.Equal(["alertable_type"], ErrorFields(validator.Validate(baseCommand with { AlertableType = Set<string?>("customer"), AlertableId = Set<Guid?>(Guid.NewGuid()) })));
        Assert.True(validator.Validate(baseCommand with { AlertableType = Set<string?>(null), AlertableId = Set<Guid?>(null) }).IsValid);
    }

    [Fact]
    public void EndsAt_MustFollowStartsAt()
    {
        var validator = new UpdateAlertCommandValidator();
        var command = new UpdateAlertCommand(Guid.NewGuid());

        Assert.True(validator.Validate(command with { StartsAt = Set<DateTime?>(Start), EndsAt = Set<DateTime?>(Start.AddDays(1)) }).IsValid);
        Assert.True(validator.Validate(command with { StartsAt = Set<DateTime?>(Start), EndsAt = Set<DateTime?>(null) }).IsValid);
        Assert.Equal(["ends_at"], ErrorFields(validator.Validate(command with { StartsAt = Set<DateTime?>(Start), EndsAt = Set<DateTime?>(Start) })));
        Assert.Equal(["ends_at"], ErrorFields(validator.Validate(command with { EndsAt = Set<DateTime?>(Start) })));
    }

    [Fact]
    public void Optional_TracksPresenceAndFallback()
    {
        var absent = default(Optional<string?>);
        var nullValue = new Optional<string?>(null);
        var blank = new Optional<string?>(" ");
        var filled = new Optional<string?>("x");

        Assert.False(absent.HasValue);
        Assert.Equal("fallback", absent.Or("fallback"));
        Assert.True(nullValue.HasValue);
        Assert.Null(nullValue.Or("fallback"));
        Assert.False(absent.IsFilled());
        Assert.False(nullValue.IsFilled());
        Assert.False(blank.IsFilled());
        Assert.True(filled.IsFilled());
        Assert.Equal(filled, new Optional<string?>("x"));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] ErrorFields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
