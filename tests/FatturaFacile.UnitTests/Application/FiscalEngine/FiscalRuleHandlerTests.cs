// <copyright file="FiscalRuleHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.FiscalEngine;
using FatturaFacile.Application.FiscalEngine.Rules;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalEngine;

namespace FatturaFacile.UnitTests.Application.FiscalEngine;

public sealed class FiscalRuleHandlerTests
{
    private static readonly DateOnly From = new(2026, 1, 1);

    private readonly FiscalEngineHarness _harness = new();

    [Fact]
    public async Task Create_AddsACompanyRule()
    {
        var command = Command() with { Value = new Optional<JsonElement?>(JsonSerializer.SerializeToElement(new { box = "303" })) };

        var rule = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal((FiscalRuleDto.CompanyScope, "IT", "3.000000", From, true), (rule.Scope, rule.Country, rule.ValueDecimal, rule.ValidFrom, rule.IsActive));
        Assert.Equal("303", rule.Value!.Value.GetProperty("box").GetString());
        Assert.Equal(_harness.TenantId, Assert.Single(_harness.Rules.Items).TenantId);
    }

    [Theory]
    [InlineData("2025-01-01", "2025-12-31", false)]
    [InlineData("2025-01-01", "2026-01-01", true)]
    [InlineData("2027-01-01", null, true)]
    public async Task Create_RefusesAnOverlappingPeriodOfTheCompany(string from, string? to, bool overlaps)
    {
        _ = _harness.Add("IT", FiscalRuleTypes.StampDuty, "invoice_amount", 2m, (Date(from), to is null ? null : Date(to)), own: true);

        var error = await Record.ExceptionAsync(async () => _ = await CreateHandler().Handle(Command(), CancellationToken.None));

        Assert.Equal(overlaps, string.Equals((error as ConflictException)?.Code, FiscalEngineErrors.RulePeriodOverlap, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Create_IgnoresGlobalAndInactiveRulesInTheOverlapCheck()
    {
        _ = _harness.Add("IT", FiscalRuleTypes.StampDuty, "invoice_amount", 2m);
        _ = _harness.Add("IT", FiscalRuleTypes.StampDuty, "invoice_amount", 2m, own: true, active: false);

        var rule = await CreateHandler().Handle(Command(), CancellationToken.None);

        Assert.True(rule.IsActive);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheSentFields()
    {
        var rule = _harness.Add("IT", FiscalRuleTypes.StampDuty, "invoice_amount", 2m, (From, null), own: true);
        rule.Annotate("law", "note");
        var command = new UpdateFiscalRuleCommand { Id = rule.Id, ValidTo = new Optional<DateOnly?>(new DateOnly(2026, 12, 31)), Notes = new Optional<string?>(null) };

        var result = await UpdateHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("2.000000", From, new DateOnly(2026, 12, 31), "law", null), (result.ValueDecimal, result.ValidFrom, result.ValidTo, result.LegalReference, result.Notes));
    }

    [Fact]
    public async Task Update_RefusesAPeriodEndingBeforeTheStoredStart()
    {
        var rule = _harness.Add("IT", FiscalRuleTypes.StampDuty, "invoice_amount", 2m, (From, null), own: true);
        var command = new UpdateFiscalRuleCommand { Id = rule.Id, ValidTo = new Optional<DateOnly?>(new DateOnly(2025, 1, 1)) };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => UpdateHandler().Handle(command, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("valid_to"));
    }

    [Fact]
    public async Task UpdateAndDelete_RefuseStatutoryAndForeignRules()
    {
        var global = _harness.Add("IT", FiscalRuleTypes.StampDuty, "invoice_amount", 2m);
        var delete = new DeleteFiscalRuleCommandHandler(_harness.Rules, _harness.Writer, _harness.UnitOfWork.Object);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => UpdateHandler().Handle(new UpdateFiscalRuleCommand { Id = global.Id }, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => delete.Handle(new DeleteFiscalRuleCommand(global.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => delete.Handle(new DeleteFiscalRuleCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesACompanyRule()
    {
        var rule = _harness.Add("IT", FiscalRuleTypes.StampDuty, "invoice_amount", 2m, own: true);
        var delete = new DeleteFiscalRuleCommandHandler(_harness.Rules, _harness.Writer, _harness.UnitOfWork.Object);

        var done = await delete.Handle(new DeleteFiscalRuleCommand(rule.Id), CancellationToken.None);

        Assert.True(done);
        Assert.Empty(_harness.Rules.Items);
    }

    [Fact]
    public async Task Get_ReturnsTheRuleOrNotFound()
    {
        var rule = _harness.Add("IT", FiscalRuleTypes.StampDuty, "invoice_amount", 2m);
        var handler = new GetFiscalRuleQueryHandler(_harness.Rules);

        var result = await handler.Handle(new GetFiscalRuleQuery(rule.Id), CancellationToken.None);

        Assert.Equal(FiscalRuleDto.GlobalScope, result.Scope);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetFiscalRuleQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public void CreateValidator_ReportsEveryMissingField()
    {
        var result = new CreateFiscalRuleCommandValidator().Validate(new CreateFiscalRuleCommand());

        Assert.Equal(
            ["code", "country", "rule_type", "valid_from", "value_decimal"],
            result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void CreateValidator_ChecksTheRangeAndThePeriod()
    {
        var command = Command() with
        {
            ValueDecimal = new Optional<decimal?>(10_000_000_000m),
            ValidTo = new Optional<DateOnly?>(new DateOnly(2025, 1, 1)),
        };

        var result = new CreateFiscalRuleCommandValidator().Validate(command);

        Assert.Equal(["value_decimal", "valid_to"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void UpdateValidator_RefusesNullRequiredFields()
    {
        var command = new UpdateFiscalRuleCommand { ValidFrom = new Optional<DateOnly?>(null), IsActive = new Optional<bool?>(null) };

        var result = new UpdateFiscalRuleCommandValidator().Validate(command);

        Assert.Equal(["valid_from", "is_active"], result.Errors.Select(e => e.PropertyName));
    }

    [Theory]
    [InlineData("IT", "stamp_duty", "x", "2026-01-01", "100", true)]
    [InlineData("I1", null, null, null, null, false)]
    [InlineData(null, "bad", null, null, null, false)]
    [InlineData(null, null, null, "x", null, false)]
    [InlineData(null, null, null, null, "101", false)]
    [InlineData(null, null, null, null, "0", false)]
    public void ListValidator_ChecksTheFilters(string? country, string? type, string? code, string? on, string? perPage, bool valid)
    {
        var query = new ListFiscalRulesQuery(new FatturaFacile.Application.Grid.GridRequest(1, 10))
        {
            Country = country,
            RuleType = type,
            Code = code,
            On = on,
            PerPage = perPage,
        };

        Assert.Equal(valid, new ListFiscalRulesQueryValidator().Validate(query).IsValid);
    }

    [Fact]
    public void Rule_RefusesBadValues()
    {
        var rule = new FiscalRule("it", FiscalRuleTypes.VatRate, "standard");

        Assert.Equal("IT", rule.Country);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => rule.SetPeriod(From, From.AddDays(-1), isActive: true));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new FiscalRule("IT", "bad", "x"));
    }

    private static DateOnly Date(string value) => DateOnly.Parse(value, System.Globalization.CultureInfo.InvariantCulture);

    private static CreateFiscalRuleCommand Command() => new()
    {
        Country = new Optional<string?>("it"),
        RuleType = new Optional<string?>(FiscalRuleTypes.StampDuty),
        Code = new Optional<string?>("invoice_amount"),
        ValueDecimal = new Optional<decimal?>(3m),
        ValidFrom = new Optional<DateOnly?>(From),
    };

    private CreateFiscalRuleCommandHandler CreateHandler() => new(_harness.Rules, _harness.Writer, _harness.Tenant.Object, _harness.UnitOfWork.Object);

    private UpdateFiscalRuleCommandHandler UpdateHandler() => new(_harness.Rules, _harness.Writer, _harness.UnitOfWork.Object);
}
