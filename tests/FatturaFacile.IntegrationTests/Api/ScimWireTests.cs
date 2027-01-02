// <copyright file="ScimWireTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Scim;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Scim;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ScimWireTests
{
    [Theory]
    [InlineData("""{ "userName": "a@example.test", "emails": [ { "value": "w@example.test" }, { "value": "p@example.test", "primary": true } ] }""", "p@example.test")]
    [InlineData("""{ "userName": "a@example.test", "emails": [ { "value": "w@example.test", "primary": false } ] }""", "w@example.test")]
    [InlineData("""{ "userName": "a@example.test", "emails": [ "plain" ] }""", "a@example.test")]
    [InlineData("""{ "userName": "a@example.test", "emails": [] }""", "a@example.test")]
    [InlineData("""{ "userName": "a@example.test", "emails": "no" }""", "a@example.test")]
    [InlineData("""{ "userName": "a@example.test" }""", "a@example.test")]
    public void ReadUser_PicksThePrimaryThenTheFirstEmailThenTheUserName(string body, string expected) =>
        Assert.Equal(expected, ScimWire.ReadUser(Json(body)).Email);

    [Theory]
    [InlineData("""{ "displayName": " Ada " }""", "Ada")]
    [InlineData("""{ "name": { "formatted": "Ada L" } }""", "Ada L")]
    [InlineData("""{ "name": { "givenName": "Ada", "familyName": "Lovelace" } }""", "Ada Lovelace")]
    [InlineData("""{ "name": { "familyName": "Lovelace", "formatted": " " } }""", "Lovelace")]
    [InlineData("""{ "name": {} }""", null)]
    [InlineData("""{ "name": "Ada" }""", null)]
    [InlineData("""{ "displayName": 5 }""", null)]
    public void ReadUser_BuildsTheDisplayName(string body, string? expected) =>
        Assert.Equal(expected, ScimWire.ReadUser(Json(body)).DisplayName);

    [Theory]
    [InlineData("""{}""", true)]
    [InlineData("""{ "active": true }""", true)]
    [InlineData("""{ "active": "True" }""", true)]
    [InlineData("""{ "active": false }""", false)]
    [InlineData("""{ "active": "False" }""", false)]
    public void ReadUser_ReadsTheActiveFlag(string body, bool expected) =>
        Assert.Equal(expected, ScimWire.ReadUser(Json(body)).Active);

    [Fact]
    public void Readers_RefuseABodyThatIsNotAnObject()
    {
        _ = Assert.Throws<BadRequestException>(() => ScimWire.ReadUser(Json("[]")));
        _ = Assert.Throws<BadRequestException>(() => ScimWire.ReadOperations(Json("5")));
        _ = Assert.Throws<BadRequestException>(() => ScimWire.ReadMembers(Json("null")));
    }

    [Fact]
    public void ReadOperations_ReadsEveryOperation()
    {
        var operations = ScimWire.ReadOperations(Json(/*lang=json,strict*/ """{ "Operations": [ { "op": "replace", "path": "active", "value": false }, { "op": "add" }, 5 ] }"""));

        Assert.Equal(3, operations.Count);
        Assert.Equal(("replace", "active"), (operations[0].Op, operations[0].Path));
        Assert.NotNull(operations[0].Value);
        Assert.Null(operations[1].Value);
        Assert.Null(operations[2].Op);
        Assert.Empty(ScimWire.ReadOperations(Json("{}")));
        Assert.Empty(ScimWire.ReadOperations(Json(/*lang=json,strict*/ """{ "Operations": 1 }""")));
    }

    [Fact]
    public void ReadMembers_SkipsValuesThatAreNotIdentifiers()
    {
        var id = Guid.NewGuid();

        var members = ScimWire.ReadMembers(Json($$"""{ "members": [ { "value": "{{id}}" }, { "value": "x" }, 5 ] }"""));

        Assert.Equal([id], members);
        Assert.Empty(ScimWire.ReadMembers(Json("{}")));
        Assert.Empty(ScimWire.ReadMembers(Json(/*lang=json,strict*/ """{ "members": {} }""")));
    }

    [Fact]
    public void Documents_CarryTheOptionalAttributesOnlyWhenKnown()
    {
        var created = new DateTime(2031, 2, 3, 4, 5, 6, DateTimeKind.Utc);
        var user = new ScimUserResource(Guid.NewGuid(), "ada", "ada@example.test", "Ada", Active: true, "member", created);

        var dated = (IReadOnlyDictionary<string, object?>)ScimWire.User(user, "/u/1")["meta"]!;
        var undated = (IReadOnlyDictionary<string, object?>)ScimWire.User(user with { CreatedAt = null }, "/u/1")["meta"]!;
        var group = ScimWire.Group(new ScimGroupResource(Guid.NewGuid(), "Staff", "member", [user]), "/g/1", "/u");

        Assert.True(dated.ContainsKey("created"));
        Assert.False(undated.ContainsKey("created"));
        Assert.Equal("Staff", group["displayName"]);
        Assert.Equal(1, ScimWire.List([group], 1, 1)["itemsPerPage"]);
        Assert.Equal("uniqueness", ScimWire.Error(409, "Taken.", "uniqueness")["scimType"]);
        Assert.False(ScimWire.Error(404, "Missing.").ContainsKey("scimType"));
    }
}
