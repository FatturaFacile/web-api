// <copyright file="ProcurementToleranceRulePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementToleranceRulePayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var supplier = Guid.NewGuid();
        var payload = ToleranceRulePayload.Parse(Json($$"""{ "name": "Rule", "scope": "supplier", "supplier_id": "{{supplier}}", "item_category": "Steel", "match_type": "3_way", "priority": 4, "price_tolerance_percent": 2.5, "price_tolerance_amount": 3, "quantity_tolerance_percent": 1, "quantity_tolerance_amount": 0.5, "currency": "EUR", "is_active": false, "notes": "Note" }"""));

        var create = await payload.EnsureCreateAsync(new Pass<CreateToleranceRuleCommand>(), CancellationToken.None);
        var update = await payload.EnsureUpdateAsync(Route, new Pass<UpdateToleranceRuleCommand>(), CancellationToken.None);

        Assert.Equal(("Rule", "supplier", supplier, "Steel", "3_way", 4), (create.Input.Name, create.Input.Scope, create.Input.SupplierId, create.Input.ItemCategory, create.Input.MatchType, create.Input.Priority));
        Assert.Equal((2.5m, 3m, 1m, 0.5m), (create.Input.PriceTolerancePercent, create.Input.PriceToleranceAmount, create.Input.QuantityTolerancePercent, create.Input.QuantityToleranceAmount));
        Assert.Equal(("EUR", false, "Note"), (create.Input.Currency, create.Input.IsActive, create.Input.Notes));
        Assert.Equal(Route, update.Id);
    }

    [Fact]
    public async Task Parse_AnEmptyObjectHasNoFields()
    {
        var create = await ToleranceRulePayload.Parse(Json("{}")).EnsureCreateAsync(new Pass<CreateToleranceRuleCommand>(), CancellationToken.None);

        Assert.Null(create.Input.Name);
        Assert.Null(create.Input.IsActive);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ToleranceRulePayload.Parse(Json(/*lang=json,strict*/ """{ "name": 1, "priority": "x", "price_tolerance_percent": "y", "is_active": "z" }""")).EnsureCreateAsync(new Pass<CreateToleranceRuleCommand>(), CancellationToken.None));

        Assert.Equal(["is_active", "name", "price_tolerance_percent", "priority"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass<T> : AbstractValidator<T>;
}
