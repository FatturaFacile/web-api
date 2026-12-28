// <copyright file="StatutoryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.StatutoryFinancials;

namespace FatturaFacile.UnitTests.Application.StatutoryFinancials;

public sealed class StatutoryValidatorTests
{
    [Fact]
    public void Save_RequiresYearAndStandardOnCreation()
    {
        var errors = Errors(new SaveStatutoryDossierCommand());

        Assert.Contains("fiscal_year_id", errors);
        Assert.Contains("accounting_standard", errors);
        Assert.Empty(Errors(new SaveStatutoryDossierCommand { Id = Guid.NewGuid() }));
    }

    [Fact]
    public void Save_RejectsValuesOutsideTheLimits()
    {
        var errors = Errors(new SaveStatutoryDossierCommand
        {
            Id = Guid.NewGuid(),
            Title = new Optional<string?>(new string('x', 161)),
            Currency = new Optional<string?>("EURO"),
            Locale = new Optional<string?>("es"),
            ShareCapital = new Optional<decimal?>(-1m),
            Options = new Optional<JsonElement?>(Json(/*lang=json,strict*/ """{"cogs_allocation":{"personnel":101}}""")),
            HiddenReservesConfig = new Optional<JsonElement?>(Json(/*lang=json,strict*/ """{"enabled":true,"items":[{"label":"a"}]}""")),
        });

        Assert.Equal(["currency", "hidden_reserves_config", "locale", "options", "share_capital", "title"], errors.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Save_AcceptsValidOptions() =>
        Assert.Empty(Errors(new SaveStatutoryDossierCommand
        {
            Id = Guid.NewGuid(),
            Options = new Optional<JsonElement?>(Json(/*lang=json,strict*/ """{"cogs_allocation":{"personnel":10}}""")),
            HiddenReservesConfig = new Optional<JsonElement?>(Json(/*lang=json,strict*/ """{"enabled":true,"tax_rate_percent":15,"items":[{"label":"a","book_value":1,"fer_value":2}]}""")),
        }));

    [Fact]
    public void OtherRequests_AreValidated()
    {
        Assert.False(new TransitionStatutoryDossierCommandValidator().Validate(new TransitionStatutoryDossierCommand(Guid.NewGuid(), "validated", null)).IsValid);
        Assert.False(new GenerateStatutoryCashFlowCommandValidator().Validate(new GenerateStatutoryCashFlowCommand(Guid.NewGuid(), "x")).IsValid);
        Assert.False(new GetStatutoryLookupsQueryValidator().Validate(new GetStatutoryLookupsQuery("es")).IsValid);
        Assert.False(new ListStatutoryDossiersQueryValidator().Validate(new ListStatutoryDossiersQuery(new GridRequest(), "x", "y", "z", "101")).IsValid);
        Assert.False(new UpdateStatutoryNotesCommandValidator().Validate(new UpdateStatutoryNotesCommand(Guid.NewGuid(), Json("[]"), [Json("{}")])).IsValid);
        Assert.True(new UpdateStatutoryNotesCommandValidator().Validate(new UpdateStatutoryNotesCommand(Guid.NewGuid(), Json(/*lang=json,strict*/ """{"equity":{}}"""), [Json(/*lang=json,strict*/ """{"key":"k","body":"b"}""")])).IsValid);
    }

    private static List<string> Errors(SaveStatutoryDossierCommand command) =>
        [.. new SaveStatutoryDossierCommandValidator().Validate(command).Errors.Select(e => e.PropertyName)];

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
