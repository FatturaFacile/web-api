// <copyright file="PasskeyValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Iam.Passkeys;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class PasskeyValidatorTests
{
    public static TheoryData<string, bool> Shapes => new()
    {
        { /*lang=json,strict*/ "{\"id\":\"abc\",\"response\":{}}", true },
        { /*lang=json,strict*/ "{\"id\":\"\",\"response\":{}}", false },
        { /*lang=json,strict*/ "{\"id\":5,\"response\":{}}", false },
        { /*lang=json,strict*/ "{\"response\":{}}", false },
        { /*lang=json,strict*/ "{\"id\":\"abc\"}", false },
        { /*lang=json,strict*/ "{\"id\":\"abc\",\"response\":\"x\"}", false },
        { "[]", false },
    };

    [Theory]
    [MemberData(nameof(Shapes))]
    public void CredentialShape_RequiresAnIdAndAResponse(string json, bool expected)
        => Assert.Equal(expected, PasskeyCredentialShape.IsValid(Parse(json)));

    [Fact]
    public void CredentialShape_RejectsAnUndefinedValue()
        => Assert.False(PasskeyCredentialShape.IsValid(default));

    [Fact]
    public void Register_RequiresCeremonyNameAndCredential()
    {
        var validator = new RegisterPasskeyCommandValidator();

        var empty = validator.Validate(new RegisterPasskeyCommand(null, null, default));
        var tooLong = validator.Validate(new RegisterPasskeyCommand(Guid.NewGuid(), new string('x', 121), Parse(/*lang=json,strict*/ "{\"id\":\"a\",\"response\":{}}")));
        var emptyGuid = validator.Validate(new RegisterPasskeyCommand(Guid.Empty, "Key", Parse(/*lang=json,strict*/ "{\"id\":\"a\",\"response\":{}}")));
        var valid = validator.Validate(new RegisterPasskeyCommand(Guid.NewGuid(), "Key", Parse(/*lang=json,strict*/ "{\"id\":\"a\",\"response\":{}}")));

        Assert.Equal(["ceremony_id", "name", "credential"], empty.Errors.Select(e => e.PropertyName).Distinct());
        Assert.Equal(["name"], tooLong.Errors.Select(e => e.PropertyName));
        Assert.Equal(["ceremony_id"], emptyGuid.Errors.Select(e => e.PropertyName).Distinct());
        Assert.True(valid.IsValid);
    }

    [Fact]
    public void Rename_RequiresANameOfAtMost120Characters()
    {
        var validator = new RenamePasskeyCommandValidator();

        Assert.False(validator.Validate(new RenamePasskeyCommand(Guid.NewGuid(), null)).IsValid);
        Assert.False(validator.Validate(new RenamePasskeyCommand(Guid.NewGuid(), new string('x', 121))).IsValid);
        Assert.True(validator.Validate(new RenamePasskeyCommand(Guid.NewGuid(), "Key")).IsValid);
    }

    [Fact]
    public void Login_RequiresCeremonyAndCredential()
    {
        var validator = new PasskeyLoginCommandValidator();

        var empty = validator.Validate(new PasskeyLoginCommand(null, default, null));
        var valid = validator.Validate(new PasskeyLoginCommand(Guid.NewGuid(), Parse(/*lang=json,strict*/ "{\"id\":\"a\",\"response\":{}}"), null));

        Assert.Equal(["ceremony_id", "credential"], empty.Errors.Select(e => e.PropertyName).Distinct());
        Assert.True(valid.IsValid);
    }

    private static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
