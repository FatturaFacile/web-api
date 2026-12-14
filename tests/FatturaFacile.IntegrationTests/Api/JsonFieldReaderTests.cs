// <copyright file="JsonFieldReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Settings;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Operations.Alerts;
using FatturaFacile.Application.Settings.DocumentTemplates;
using FatturaFacile.Application.Settings.TenantSettings;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class JsonFieldReaderTests
{
    [Fact]
    public void AbsentNullAndBlankFields_AreDistinguished()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "a": null, "b": "  ", "c": " text " }""");

        var absent = reader.ReadString(body, "missing");
        var nullValue = reader.ReadString(body, "a");
        var blank = reader.ReadString(body, "b");
        var text = reader.ReadString(body, "c");

        Assert.False(absent.HasValue);
        Assert.True(nullValue.HasValue);
        Assert.Null(nullValue.Value);
        Assert.Null(blank.Value);
        Assert.Equal("text", text.Value);
        Assert.Empty(reader.TypeErrors);
    }

    [Fact]
    public void NonObjectBodies_HaveNoFields()
    {
        var reader = new JsonFieldReader();

        Assert.False(reader.ReadString(Json("[1]"), "a").HasValue);
        Assert.False(reader.ReadGuid(Json("5"), "a").HasValue);
        Assert.Empty(reader.TypeErrors);
    }

    [Fact]
    public void Guids_AreParsedStrictly()
    {
        var reader = new JsonFieldReader();
        var id = Guid.CreateVersion7();
        var body = Json($$"""{ "ok": "{{id}}", "braces": "{{{id}}}", "number": 5, "none": null }""");

        Assert.Equal(id, reader.ReadGuid(body, "ok").Value);
        Assert.False(reader.ReadGuid(body, "braces").HasValue);
        Assert.False(reader.ReadGuid(body, "number").HasValue);
        Assert.True(reader.ReadGuid(body, "none").HasValue);
        Assert.Equal(["braces", "number"], reader.TypeErrors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("The braces field must be a valid UUID.", reader.TypeErrors["braces"].Single());
    }

    [Fact]
    public void Dates_AreConvertedToUtc()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "iso": "2026-03-01T10:00:00+02:00", "plain": "2026-03-01", "bad": "yesterday", "number": 1, "none": "" }""");

        Assert.Equal(new DateTime(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc), reader.ReadDate(body, "iso").Value);
        Assert.Equal(new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc), reader.ReadDate(body, "plain").Value);
        Assert.False(reader.ReadDate(body, "bad").HasValue);
        Assert.False(reader.ReadDate(body, "number").HasValue);
        Assert.Null(reader.ReadDate(body, "none").Value);
        Assert.Equal(["bad", "number"], reader.TypeErrors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Booleans_AcceptTrueFalseAndOneZero()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "t": true, "f": false, "one": 1, "zero": 0, "sone": "1", "szero": "0", "maybe": "maybe", "two": 2, "obj": {}, "none": null }""");

        Assert.True(reader.ReadBoolean(body, "t").Value);
        Assert.False(reader.ReadBoolean(body, "f").Value);
        Assert.True(reader.ReadBoolean(body, "one").Value);
        Assert.False(reader.ReadBoolean(body, "zero").Value);
        Assert.True(reader.ReadBoolean(body, "sone").Value);
        Assert.False(reader.ReadBoolean(body, "szero").Value);
        Assert.False(reader.ReadBoolean(body, "maybe").HasValue);
        Assert.False(reader.ReadBoolean(body, "two").HasValue);
        Assert.False(reader.ReadBoolean(body, "obj").HasValue);
        Assert.True(reader.ReadBoolean(body, "none").HasValue);
        Assert.Equal(["maybe", "obj", "two"], reader.TypeErrors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("The maybe field must be true or false.", reader.TypeErrors["maybe"].Single());
    }

    [Fact]
    public void Strings_RejectNonStringValues()
    {
        var reader = new JsonFieldReader();

        _ = reader.ReadString(Json(/*lang=json,strict*/ """{ "title": 5 }"""), "title");

        Assert.Equal("The title field must be a string.", reader.TypeErrors["title"].Single());
    }

    [Fact]
    public void Readers_RejectANullFieldName()
    {
        var reader = new JsonFieldReader();
        var body = Json("{}");

        Assert.Throws<ArgumentNullException>(() => reader.ReadString(body, null!));
        Assert.Throws<ArgumentNullException>(() => reader.ReadGuid(body, null!));
        Assert.Throws<ArgumentNullException>(() => reader.ReadDate(body, null!));
        Assert.Throws<ArgumentNullException>(() => reader.ReadBoolean(body, null!));
    }

    [Fact]
    public void EnsureTypes_WithoutTypeErrors_ReturnsTheCommandWithoutValidating()
    {
        var reader = new JsonFieldReader();
        var validator = new ThrowingValidator();
        var command = new SaveDocumentTemplateCommand("invoice");

        Assert.Same(command, reader.EnsureTypes(command, validator));
        Assert.Throws<ArgumentNullException>(() => reader.EnsureTypes(command, null!));
    }

    [Fact]
    public void EnsureTypes_MergesTypeErrorsWithRuleErrors_KeepingTheTypeErrorOfAField()
    {
        var reader = new JsonFieldReader();
        _ = reader.ReadString(Json(/*lang=json,strict*/ """{ "primary_color": 7 }"""), "primary_color");
        var command = new SaveDocumentTemplateCommand("receipt") { PrimaryColor = new Optional<string?>("red") };

        var error = Assert.Throws<RequestValidationException>(() => reader.EnsureTypes(command, new SaveDocumentTemplateCommandValidator()));

        Assert.Equal("The primary color field must be a string.", error.Errors["primary_color"].Single());
        Assert.True(error.Errors.ContainsKey("type"));
    }

    [Fact]
    public void AlertPayload_ReadsEveryField_AndBuildsTheCommands()
    {
        var target = Guid.CreateVersion7();
        var payload = AlertPayload.Parse(Json($$"""{ "title": " Due ", "message": "m", "severity": "warning", "alertable_type": "contact", "alertable_id": "{{target}}", "starts_at": "2026-01-01", "ends_at": "2026-02-01", "is_active": false }"""));
        var alertId = Guid.CreateVersion7();

        var create = payload.ToCreateCommand();
        var update = payload.ToUpdateCommand(alertId);

        Assert.Empty(payload.TypeErrors);
        Assert.Equal("Due", create.Title.Value);
        Assert.Equal(target, create.AlertableId.Value);
        Assert.False(create.IsActive.Value);
        Assert.Equal(alertId, update.Id);
        Assert.Equal("warning", update.Severity.Value);
        Assert.Equal("contact", update.AlertableType.Value);
        Assert.Equal("m", update.Message.Value);
        Assert.Equal(new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc), update.EndsAt.Value);
        Assert.Equal(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), update.StartsAt.Value);
    }

    [Fact]
    public void AlertPayload_CollectsTypeErrors_AndEnsureTypesFails()
    {
        var payload = AlertPayload.Parse(Json(/*lang=json,strict*/ """{ "title": 5, "is_active": "maybe" }"""));

        var error = Assert.Throws<RequestValidationException>(() => payload.EnsureTypes(payload.ToCreateCommand(), new CreateAlertCommandValidator()));

        Assert.Equal(["is_active", "title"], payload.TypeErrors.Keys.Order(StringComparer.Ordinal));
        Assert.True(error.Errors.ContainsKey("title"));
        Assert.True(error.Errors.ContainsKey("is_active"));
    }

    [Fact]
    public void AlertPayload_EnsureTypesWithoutErrors_ReturnsTheCommand()
    {
        var payload = AlertPayload.Parse(Json(/*lang=json,strict*/ """{ "title": "ok" }"""));
        var command = payload.ToCreateCommand();

        Assert.Same(command, payload.EnsureTypes(command, new CreateAlertCommandValidator()));
        Assert.False(command.Message.HasValue);
    }

    [Fact]
    public void DocumentTemplatePayload_ReadsTheFields_AndBuildsTheCommand()
    {
        var payload = DocumentTemplatePayload.Parse(Json(/*lang=json,strict*/ """{ "logo_base64": "abc", "primary_color": "#112233", "secondary_color": null, "footer_text": " f " }"""));

        var command = payload.ToCommand("quote");

        Assert.Empty(payload.TypeErrors);
        Assert.Equal("quote", command.DocumentType);
        Assert.Equal("abc", command.LogoBase64.Value);
        Assert.Equal("#112233", command.PrimaryColor.Value);
        Assert.True(command.SecondaryColor.HasValue);
        Assert.Null(command.SecondaryColor.Value);
        Assert.Equal("f", command.FooterText.Value);
    }

    [Fact]
    public void DocumentTemplatePayload_TypeErrorsFailEnsureTypes()
    {
        var payload = DocumentTemplatePayload.Parse(Json(/*lang=json,strict*/ """{ "footer_text": 5 }"""));

        _ = Assert.Throws<RequestValidationException>(() => payload.EnsureTypes(payload.ToCommand("invoice"), new SaveDocumentTemplateCommandValidator()));
        Assert.Single(payload.TypeErrors);
    }

    [Fact]
    public void ReadObject_ReturnsDetachedCopiesAndDistinguishesAbsentNullAndWrongTypes()
    {
        var reader = new JsonFieldReader();
        var body = Json(/*lang=json,strict*/ """{ "map": { "a": 1, "b": { "c": [true] } }, "none": null, "text": "x", "list": [1] }""");

        var map = reader.ReadObject(body, "map");
        var absent = reader.ReadObject(body, "missing");
        var none = reader.ReadObject(body, "none");
        var text = reader.ReadObject(body, "text");
        var list = reader.ReadObject(body, "list");

        Assert.Equal(["a", "b"], map.Value!.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(1, map.Value["a"].GetInt32());
        Assert.True(map.Value["b"].GetProperty("c")[0].GetBoolean());
        Assert.False(absent.HasValue);
        Assert.True(none.HasValue);
        Assert.Null(none.Value);
        Assert.False(text.HasValue);
        Assert.False(list.HasValue);
        Assert.Equal(["list", "text"], reader.TypeErrors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("The text field must be an array.", reader.TypeErrors["text"].Single());
        Assert.Throws<ArgumentNullException>(() => reader.ReadObject(body, null!));
    }

    [Fact]
    public async Task EnsureTypesAsync_WithoutTypeErrors_ReturnsTheCommandWithoutValidating()
    {
        var reader = new JsonFieldReader();
        var command = new SaveDocumentTemplateCommand("invoice");

        Assert.Same(command, await reader.EnsureTypesAsync(command, new ThrowingValidator(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => reader.EnsureTypesAsync(command, null!, CancellationToken.None));
    }

    [Fact]
    public async Task EnsureTypesAsync_MergesTypeErrorsWithAsyncRuleErrors()
    {
        var reader = new JsonFieldReader();
        _ = reader.ReadString(Json(/*lang=json,strict*/ """{ "primary_color": 7 }"""), "primary_color");
        var command = new SaveDocumentTemplateCommand("receipt") { PrimaryColor = new Optional<string?>("red") };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => reader.EnsureTypesAsync(command, new SaveDocumentTemplateCommandValidator(), CancellationToken.None));

        Assert.Equal("The primary color field must be a string.", error.Errors["primary_color"].Single());
        Assert.True(error.Errors.ContainsKey("type"));
    }

    [Fact]
    public void TenantSettingsPayload_ReadsEveryField_AndBuildsTheCommand()
    {
        var payload = TenantSettingsPayload.Parse(Json(
                                 /*lang=json,strict*/
                                 """{ "name": " N ", "legal_name": "L", "fiscal_code": "F", "vat_number": "V", "uid_number": "U", "country": "CH", "default_currency": "CHF", "iban": "I", "qr_iban": "Q", "qrr_prefix": "1", "default_reference_type": "QRR", "qr_bill_perforation": "NONE", "sdi_code": "S", "pec_email": "p@p.it", "customs_approved_exporter_number": "C", "rex_exporter_number": "R", "eori_number": null, "settings": { "k": 1 } }"""));

        var command = payload.ToCommand();

        Assert.Empty(payload.TypeErrors);
        Assert.Equal("N", command.Name.Value);
        Assert.Equal("L", command.LegalName.Value);
        Assert.Equal("F", command.FiscalCode.Value);
        Assert.Equal("V", command.VatNumber.Value);
        Assert.Equal("U", command.UidNumber.Value);
        Assert.Equal("CH", command.Country.Value);
        Assert.Equal("CHF", command.DefaultCurrency.Value);
        Assert.Equal("I", command.Iban.Value);
        Assert.Equal("Q", command.QrIban.Value);
        Assert.Equal("1", command.QrrPrefix.Value);
        Assert.Equal("QRR", command.DefaultReferenceType.Value);
        Assert.Equal("NONE", command.QrBillPerforation.Value);
        Assert.Equal("S", command.SdiCode.Value);
        Assert.Equal("p@p.it", command.PecEmail.Value);
        Assert.Equal("C", command.CustomsApprovedExporterNumber.Value);
        Assert.Equal("R", command.RexExporterNumber.Value);
        Assert.True(command.EoriNumber.HasValue);
        Assert.Null(command.EoriNumber.Value);
        Assert.Equal(1, command.Settings.Value!["k"].GetInt32());
    }

    [Fact]
    public async Task TenantSettingsPayload_TypeErrorsFailEnsureTypesAsync()
    {
        var payload = TenantSettingsPayload.Parse(Json(/*lang=json,strict*/ """{ "name": 5, "settings": "x" }"""));
        var command = payload.ToCommand();
        var validator = new UpdateTenantSettingsCommandValidator(new Mock<IRepository<Tenant>>().Object, new Mock<ITenantProvider>().Object, new Mock<ITranslator>().Object);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => payload.EnsureTypesAsync(command, validator, CancellationToken.None));

        Assert.Equal(["name", "settings"], payload.TypeErrors.Keys.Order(StringComparer.Ordinal));
        Assert.True(error.Errors.ContainsKey("name"));
        Assert.True(error.Errors.ContainsKey("settings"));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class ThrowingValidator : AbstractValidator<SaveDocumentTemplateCommand>
    {
        public override ValidationResult Validate(ValidationContext<SaveDocumentTemplateCommand> context) =>
            throw new InvalidOperationException("The validator must not run without type errors.");
    }
}
