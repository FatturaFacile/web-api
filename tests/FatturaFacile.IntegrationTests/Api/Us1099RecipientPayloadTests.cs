// <copyright file="Us1099RecipientPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Us1099;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class Us1099RecipientPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryFieldAndTheId()
    {
        var id = Guid.NewGuid();
        var contact = Guid.NewGuid();
        var payload = Us1099RecipientPayload.Parse(Json($$"""{ "name": "Acme", "business_name": "Acme LLC", "contact_id": "{{contact}}", "tin_type": "ssn", "tin": "123-45-6789", "address_line": "1 Main St", "city": "Austin", "state": "TX", "zip": "78701", "default_form": "1099-MISC", "is_exempt": true, "w9_received_on": "2026-01-05" }"""));

        var command = await payload.ToCommandAsync(id, new Pass(), CancellationToken.None);

        Assert.Equal(id, command.Id);
        Assert.Equal(("Acme", "Acme LLC", contact, "ssn", "123-45-6789"), (command.Name.Value, command.BusinessName.Value, command.ContactId.Value, command.TinType.Value, command.Tin.Value));
        Assert.Equal(("1 Main St", "Austin", "TX", "78701", "1099-MISC", true, new DateOnly(2026, 1, 5)), (command.AddressLine.Value, command.City.Value, command.State.Value, command.Zip.Value, command.DefaultForm.Value, command.IsExempt.Value, command.W9ReceivedOn.Value));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await Us1099RecipientPayload.Parse(Json("{}")).ToCommandAsync(id: null, new Pass(), CancellationToken.None);

        Assert.Equal(new SaveUs1099RecipientCommand(), command);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Us1099RecipientPayload.Parse(Json(/*lang=json,strict*/ """{ "name": 1, "business_name": 2, "contact_id": "x", "tin_type": 3, "tin": 4, "address_line": 5, "city": 6, "state": 7, "zip": 8, "default_form": 9, "is_exempt": "v", "w9_received_on": "z" }""")).ToCommandAsync(id: null, new Pass(), CancellationToken.None));

        Assert.Equal(["address_line", "business_name", "city", "contact_id", "default_form", "is_exempt", "name", "state", "tin", "tin_type", "w9_received_on", "zip"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<SaveUs1099RecipientCommand>;
}
