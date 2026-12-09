// <copyright file="UsTaxExemptionCertificatePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class UsTaxExemptionCertificatePayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryFieldAndTheId()
    {
        var id = Guid.NewGuid();
        var contact = Guid.NewGuid();
        var jurisdiction = Guid.NewGuid();
        var payload = UsTaxExemptionCertificatePayload.Parse(Json($$"""{ "contact_id": "{{contact}}", "state": "CA", "jurisdiction_id": "{{jurisdiction}}", "certificate_number": "C-1", "reason": "resale", "issued_on": "2026-01-01", "expires_on": "2027-01-01", "is_active": false, "notes": "n" }"""));

        var command = await payload.ToCommandAsync(id, new Pass(), CancellationToken.None);

        Assert.Equal(id, command.Id);
        Assert.Equal((contact, "CA", jurisdiction, "C-1", "resale"), (command.ContactId.Value, command.State.Value, command.JurisdictionId.Value, command.CertificateNumber.Value, command.Reason.Value));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1), false, "n"), (command.IssuedOn.Value, command.ExpiresOn.Value, command.IsActive.Value, command.Notes.Value));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await UsTaxExemptionCertificatePayload.Parse(Json("{}")).ToCommandAsync(id: null, new Pass(), CancellationToken.None);

        Assert.Equal(new SaveUsTaxExemptionCertificateCommand(), command);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            UsTaxExemptionCertificatePayload.Parse(Json(/*lang=json,strict*/ """{ "contact_id": "x", "state": 1, "jurisdiction_id": "y", "certificate_number": 2, "reason": 3, "issued_on": "z", "expires_on": "w", "is_active": "v", "notes": 4 }""")).ToCommandAsync(id: null, new Pass(), CancellationToken.None));

        Assert.Equal(["certificate_number", "contact_id", "expires_on", "is_active", "issued_on", "jurisdiction_id", "notes", "reason", "state"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<SaveUsTaxExemptionCertificateCommand>;
}
