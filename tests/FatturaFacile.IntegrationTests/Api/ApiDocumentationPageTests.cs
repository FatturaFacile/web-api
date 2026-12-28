// <copyright file="ApiDocumentationPageTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Api.Documentation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ApiDocumentationPageTests
{
    [Fact]
    public void Render_GroupsOperationsByTagAndEncodesText()
    {
        const string document = /*lang=json,strict*/ """
            {"paths":{"/a/{id}":{"get":{"tags":["<b>"],"summary":"Reads <one>."},"parameters":[]},"/b":{"post":{}}}}
            """;

        var html = ApiDocumentationPage.Render(Encoding.UTF8.GetBytes(document));

        Assert.Contains("<summary>&lt;b&gt;</summary>", html, StringComparison.Ordinal);
        Assert.Contains("GET /a/{id}", html, StringComparison.Ordinal);
        Assert.Contains("Reads &lt;one&gt;.", html, StringComparison.Ordinal);
        Assert.Contains("<summary>Other</summary>", html, StringComparison.Ordinal);
        Assert.Contains("POST /b", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_AcceptsADocumentWithoutPaths()
    {
        var html = ApiDocumentationPage.Render(Encoding.UTF8.GetBytes("{}"));

        Assert.DoesNotContain("<details>", html, StringComparison.Ordinal);
    }
}
