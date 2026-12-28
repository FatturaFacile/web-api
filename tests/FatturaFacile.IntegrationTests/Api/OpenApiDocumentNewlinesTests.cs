// <copyright file="OpenApiDocumentNewlinesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Documentation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class OpenApiDocumentNewlinesTests
{
    [Theory]
    [InlineData("one\r\ntwo", "one\ntwo")]
    [InlineData("one\r\n\r\ntwo", "one\n\ntwo")]
    [InlineData("one\ntwo", "one\ntwo")]
    [InlineData("a path\\\r\nthen", "a path\\\nthen")]
    [InlineData("the text \\r\\n stays", "the text \\r\\n stays")]
    [InlineData("a slash \\r\nthen", "a slash \\r\nthen")]
    public void Normalize_RewritesOnlyTheNewlinesOfTheStrings(string value, string expected)
    {
        var document = JsonSerializer.Serialize(value);

        var normalized = OpenApiDocumentNewlines.Normalize(document);

        Assert.Equal(expected, JsonSerializer.Deserialize<string>(normalized));
    }

    [Fact]
    public void NormalizeFile_RewritesTheDocumentAndKeepsItsOwnLineBreaks()
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            File.WriteAllText(path, "{\r\n  \"description\": \"one\\r\\ntwo\"\r\n}");

            OpenApiDocumentNewlines.NormalizeFile(path);
            OpenApiDocumentNewlines.NormalizeFile(path);

            Assert.Equal("{\r\n  \"description\": \"one\\ntwo\"\r\n}", File.ReadAllText(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Normalize_RejectsAMissingDocument() =>
        _ = Assert.Throws<ArgumentNullException>(() => OpenApiDocumentNewlines.Normalize(null!));
}
