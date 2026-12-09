// <copyright file="UpdatePreferencesCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Settings.Preferences;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Settings;

public sealed class UpdatePreferencesCommandValidatorTests
{
    private readonly PaymentTerm _term = new("30D", "30 days");
    private readonly UpdatePreferencesCommandValidator _validator;

    public UpdatePreferencesCommandValidatorTests()
    {
        _validator = new UpdatePreferencesCommandValidator(new InMemoryRepository<PaymentTerm>(_term));
    }

    [Fact]
    public async Task ExistingPaymentTerm_Passes()
    {
        var result = await _validator.ValidateAsync(Command("invoice", Body(_term.Id.ToString("D", CultureInfo.InvariantCulture))));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task UnknownPaymentTerm_IsRejected()
    {
        var result = await _validator.ValidateAsync(Command("invoice", Body(Guid.NewGuid().ToString("D", CultureInfo.InvariantCulture))));

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, UpdatePreferencesCommandValidator.DefaultPaymentTermKey, StringComparison.Ordinal)
            && string.Equals(e.ErrorMessage, "The selected default payment term id is invalid.", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "default_payment_term_id": null }""")]
    [InlineData(/*lang=json,strict*/ """{ "default_payment_term_id": 5 }""")]
    [InlineData(/*lang=json,strict*/ """{ "default_payment_term_id": "not-a-guid" }""")]
    [InlineData(/*lang=json,strict*/ """{ "other": "x" }""")]
    public async Task NonGuidValues_SkipTheExistenceCheck(string json)
    {
        var result = await _validator.ValidateAsync(Command("invoice", JsonElement.Parse(json)));

        Assert.DoesNotContain(result.Errors, e => string.Equals(e.PropertyName, UpdatePreferencesCommandValidator.DefaultPaymentTermKey, StringComparison.Ordinal)
            && e.ErrorMessage.Contains("payment term id is invalid", StringComparison.Ordinal));
    }

    [Fact]
    public async Task OtherGroupsAndNonObjectBodies_SkipTheExistenceCheck()
    {
        var other = await _validator.ValidateAsync(Command("company", Body(Guid.NewGuid().ToString("D", CultureInfo.InvariantCulture))));
        var array = await _validator.ValidateAsync(Command("invoice", JsonElement.Parse("[]")));

        Assert.DoesNotContain(other.Errors, e => e.ErrorMessage.Contains("payment term id is invalid", StringComparison.Ordinal));
        Assert.DoesNotContain(array.Errors, e => e.ErrorMessage.Contains("payment term id is invalid", StringComparison.Ordinal));
    }

    private static UpdatePreferencesCommand Command(string group, JsonElement body) => new(group, body);

    private static JsonElement Body(string termId) => JsonElement.Parse("{ \"default_payment_term_id\": \"" + termId + "\" }");
}
