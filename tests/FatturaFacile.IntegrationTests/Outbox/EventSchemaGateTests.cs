// <copyright file="EventSchemaGateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Outbox.Catalog;
using FatturaFacile.Infrastructure.Outbox;
using FatturaFacile.Infrastructure.Persistence.Seeding;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>The published event schemas may only grow by new versions, and the command of the CI gate says so.</summary>
public sealed class EventSchemaGateTests : IDisposable
{
    private const string Type = "invoicing.invoice.issued";

    private readonly string _root = Directory.CreateTempSubdirectory("event-schema-gate").FullName;

    private static string Published => EventSchemaDocument.ReadEmbedded().Single(s => string.Equals(s.EventType, Type, StringComparison.Ordinal)).Json;

    private string Base => Path.Combine(_root, "base");

    private string Current => Path.Combine(_root, "current");

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Theory]
    [InlineData("remove-required", "required field removed")]
    [InlineData("add-required", "required field added")]
    [InlineData("change-type", "type changed")]
    [InlineData("narrow-constraint", "constraint 'maxLength' changed")]
    [InlineData("add-constraint", "constraint 'minimum' added")]
    [InlineData("remove-property", "property 'due_date' removed")]
    [InlineData("add-property", "property 'note' added")]
    [InlineData("close-object", "constraint 'additionalProperties' changed")]
    public void Compatibility_RejectsEveryChangeOfAPublishedVersion(string change, string expected)
    {
        var changes = EventSchemaCompatibility.FindBreakingChanges(Published, Mutate(change));

        Assert.Contains(changes, c => c.Contains(expected, StringComparison.Ordinal));
    }

    [Fact]
    public void Compatibility_ReportsNarrowedAndWidenedEnums()
    {
        const string published = """{"type":"object","properties":{"source":{"enum":["web","manual"]}}}""";

        var changes = EventSchemaCompatibility.FindBreakingChanges(published, """{"type":"object","properties":{"source":{"enum":["web","other"]}}}""");

        Assert.Contains(changes, c => c.Contains("enum narrowed, removed value \"manual\"", StringComparison.Ordinal));
        Assert.Contains(changes, c => c.Contains("enum widened, added value \"other\"", StringComparison.Ordinal));
    }

    [Fact]
    public void Compatibility_ReportsASchemaThatStopsBeingAnObject() =>
        Assert.Single(EventSchemaCompatibility.FindBreakingChanges("{}", "true"));

    [Fact]
    public void Compatibility_AllowsAnnotationsButNotAPropertyNamedLikeOne()
    {
        var annotated = JsonNode.Parse(Published)!.AsObject();
        annotated["description"] = "Another text.";
        annotated["$comment"] = "Note.";
        annotated["properties"]!["currency"]!["examples"] = new JsonArray("CHF");
        Assert.Empty(EventSchemaCompatibility.FindBreakingChanges(Published, annotated.ToJsonString()));

        const string renamed = """{"properties":{"title":{"type":"string"}}}""";
        Assert.NotEmpty(EventSchemaCompatibility.FindBreakingChanges(renamed, """{"properties":{}}"""));
    }

    [Fact]
    public void Gate_AcceptsAnUnchangedCatalogAndANewVersion()
    {
        Write(Base, "v1", Published);
        Write(Current, "v1", Published);
        Write(Current, "v2", AtVersion(2));

        Assert.Empty(EventSchemaGate.Check(Base, Current));
    }

    [Fact]
    public void Gate_AcceptsEverythingWhenNothingIsPublished()
    {
        Write(Current, "v1", Published);

        Assert.Empty(EventSchemaGate.Check(Path.Combine(_root, "missing"), Current));
    }

    [Fact]
    public void Gate_RejectsAModifiedPublishedVersion()
    {
        Write(Base, "v1", Published);
        Write(Current, "v1", Mutate("change-type"));

        var violation = Assert.Single(EventSchemaGate.Check(Base, Current));

        Assert.StartsWith(Type + "/v1.schema.json: ", violation, StringComparison.Ordinal);
    }

    [Fact]
    public void Gate_RejectsARemovedVersionAndAVersionThatDoesNotIncrease()
    {
        Write(Base, "v3", AtVersion(3));
        Write(Current, "v2", AtVersion(2));

        var violations = EventSchemaGate.Check(Base, Current);

        Assert.Contains(violations, v => v.Contains("published version removed", StringComparison.Ordinal));
        Assert.Contains(violations, v => v.Contains("must be higher than the published version 3", StringComparison.Ordinal));
    }

    [Fact]
    public void Gate_RejectsAWrongLayout()
    {
        Write(Current, "v2", Published);
        Write(Current, "latest", Published);
        Write(Current, "v3", "not json");
        Write(Current, "v4", """{"x-event-type":"invoicing.invoice.issued","x-event-version":4,"type":"array"}""");

        var violations = EventSchemaGate.Check(Base, Current);

        Assert.Contains(violations, v => v.Contains("do not match its path", StringComparison.Ordinal));
        Assert.Contains(violations, v => v.Contains("a schema is stored as", StringComparison.Ordinal));
        Assert.Contains(violations, v => v.Contains("not a JSON Schema", StringComparison.Ordinal));
        Assert.Contains(violations, v => v.Contains("must describe an object", StringComparison.Ordinal));
        Assert.Contains(violations, v => v.Contains("'event_id' must be required", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("""{"properties":{"a":true}}""", """{"properties":{"a":false}}""", "$.properties.a: schema changed")]
    [InlineData("""{"properties":{"a":{}}}""", """{"properties":{"a":true}}""", "$.properties.a: schema changed")]
    [InlineData("""{"minimum":1}""", "{}", "constraint 'minimum' removed")]
    [InlineData("{}", """{"properties":{"a":{}}}""", "property 'a' added")]
    [InlineData("""{"properties":{"a":{}}}""", "{}", "property 'a' removed")]
    [InlineData("""{"const":1}""", """{"const":2}""", "constraint 'const' changed")]
    [InlineData("""{"items":{"type":"string"}}""", """{"items":true}""", "constraint 'items' changed")]
    [InlineData("""{"required":"a"}""", """{"required":["b"]}""", "required field added")]
    [InlineData("{}", """{"required":["b"]}""", "required field added")]
    public void Compatibility_NamesWhereASchemaChanged(string published, string candidate, string expected)
    {
        var changes = EventSchemaCompatibility.FindBreakingChanges(published, candidate);

        Assert.Contains(changes, c => c.Contains(expected, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("""{"properties":{"a":true}}""")]
    [InlineData("""{"const":1,"enum":["a"],"items":{"type":"string"}}""")]
    [InlineData("false")]
    public void Compatibility_AcceptsTheSameSchema(string schema) =>
        Assert.Empty(EventSchemaCompatibility.FindBreakingChanges(schema, schema));

    [Theory]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("""{"x-event-type":"a.b.c"}""")]
    [InlineData("""{"x-event-version":1}""")]
    [InlineData("""{"x-event-type":1,"x-event-version":1}""")]
    [InlineData("""{"x-event-type":"a.b.c","x-event-version":"1"}""")]
    [InlineData("""{"x-event-type":" ","x-event-version":1}""")]
    [InlineData("""{"x-event-type":"a.b.c","x-event-version":1.5}""")]
    [InlineData("""{"x-event-type":"a.b.c","x-event-version":0}""")]
    public void Document_RefusesWhatDoesNotIdentifyAnEvent(string json) =>
        Assert.Throws<FormatException>(() => EventSchemaDocument.Parse(json));

    [Theory]
    [InlineData("""{"x-event-type":"invoicing.invoice.issued","x-event-version":1}""")]
    [InlineData("""{"x-event-type":"invoicing.invoice.issued","x-event-version":1,"type":1,"required":"event_id"}""")]
    [InlineData("""{"x-event-type":"other.event.raised","x-event-version":2,"type":"object"}""")]
    public void Gate_RejectsADocumentThatDoesNotDescribeItsEvent(string json)
    {
        Write(Current, "v1", json);

        Assert.NotEmpty(EventSchemaGate.Check(Base, Current));
    }

    [Theory]
    [InlineData("v0")]
    [InlineData("vx")]
    public void Gate_RejectsAFileThatNamesNoVersion(string file)
    {
        Write(Base, file, Published);
        Write(Current, file, Published);

        Assert.Contains(EventSchemaGate.Check(Base, Current), v => v.Contains("a schema is stored as", StringComparison.Ordinal));
    }

    [Fact]
    public void Command_ExitsWithOneOnlyForABreakingChange()
    {
        Write(Base, "v1", Published);
        Write(Current, "v1", Published);
        var unchanged = RunCommand();
        Write(Current, "v1", Mutate("change-type"));
        var broken = RunCommand();

        Assert.Equal((0, 1), (unchanged, broken));
    }

    [Fact]
    public void Gate_NeedsTheFolderToCheck() =>
        Assert.Throws<DirectoryNotFoundException>(() => EventSchemaGate.Check(Base, Path.Combine(_root, "missing")));

    private static string AtVersion(int number)
    {
        var node = JsonNode.Parse(Published)!.AsObject();
        node["x-event-version"] = number;
        return node.ToJsonString();
    }

    private static string Mutate(string change)
    {
        var node = JsonNode.Parse(Published)!.AsObject();
        var required = node["required"]!.AsArray();
        var properties = node["properties"]!.AsObject();
        switch (change)
        {
            case "remove-required":
                required.RemoveAt(required.Count - 1);
                break;
            case "add-required":
                required.Add("due_date");
                break;
            case "change-type":
                properties["total_amount"]!["type"] = "string";
                break;
            case "narrow-constraint":
                properties["invoice_number"]!["maxLength"] = 10;
                break;
            case "add-constraint":
                properties["total_amount"]!["minimum"] = 0;
                break;
            case "remove-property":
                _ = properties.Remove("due_date");
                break;
            case "add-property":
                properties["note"] = new JsonObject { ["type"] = "string" };
                break;
            default:
                node["additionalProperties"] = false;
                break;
        }

        return node.ToJsonString();
    }

    private static void Write(string directory, string version, string json)
    {
        var folder = Directory.CreateDirectory(Path.Combine(directory, Type)).FullName;
        File.WriteAllText(Path.Combine(folder, version + EventSchemaGate.FileSuffix), json);
    }

    private int RunCommand() =>
        (int)typeof(Program).Assembly.EntryPoint!.Invoke(null, [new[] { "--check-event-schemas", Base, Current }])!;
}
