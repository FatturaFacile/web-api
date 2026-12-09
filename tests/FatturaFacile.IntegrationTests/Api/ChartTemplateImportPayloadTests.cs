// <copyright file="ChartTemplateImportPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Templates;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ChartTemplateImportPayloadTests
{
    [Fact]
    public async Task Parse_ReadsTheFlagAndTheLocale()
    {
        var payload = ChartTemplateImportPayload.Parse(Json(/*lang=json,strict*/ """{ "include_default_mappings": false, "locale": "de" }"""));

        var command = await payload.EnsureTypesAsync("ch_kmu_pme", "it", new Pass(), CancellationToken.None);

        Assert.Equal(new ImportChartTemplateCommand("ch_kmu_pme", false, "de", "it"), command);
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesTheFieldsUnset()
    {
        var command = await ChartTemplateImportPayload.Parse(Json("{}")).EnsureTypesAsync("fr_pcg", "fr", new Pass(), CancellationToken.None);

        Assert.Equal(new ImportChartTemplateCommand("fr_pcg", null, null, "fr"), command);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            ChartTemplateImportPayload.Parse(Json(/*lang=json,strict*/ """{ "include_default_mappings": "x", "locale": 3 }""")).EnsureTypesAsync("fr_pcg", "fr", new Pass(), CancellationToken.None));

        Assert.Equal(["include_default_mappings", "locale"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<ImportChartTemplateCommand>;
}
