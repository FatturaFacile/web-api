// <copyright file="WorkspaceProviderHttpTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Infrastructure.CollaborationWorkspace;

namespace FatturaFacile.IntegrationTests.CollaborationWorkspace;

/// <summary>The calls shared by the collaboration adapters.</summary>
public sealed class WorkspaceProviderHttpTests
{
    private static readonly Uri Endpoint = new("https://provider.example.test/api");

    [Theory]
    [InlineData("https://provider.example.test/api", "path")]
    [InlineData("https://provider.example.test/api/", "/path")]
    public void Join_UsesOneSlash(string root, string path) =>
        Assert.Equal("https://provider.example.test/api/path", WorkspaceProviderHttp.Join(new Uri(root), path).AbsoluteUri);

    [Theory]
    [InlineData(/*lang=json,strict*/ """{"name":"Acme"}""", "Acme")]
    [InlineData(/*lang=json,strict*/ """{"name":7}""", null)]
    [InlineData("{}", null)]
    [InlineData("[]", null)]
    public void Text_ReadsOnlyTextMembers(string json, string? expected)
    {
        using var document = JsonDocument.Parse(json);

        Assert.Equal(expected, WorkspaceProviderHttp.Text(document.RootElement, "name"));
    }

    [Fact]
    public async Task Calls_SendTheMethodBodyAndBearer()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(/*lang=json,strict*/ """{"name":"Acme"}"""));
        var http = new WorkspaceProviderHttp(provider);

        var (status, body) = await http.SubmitAsync(Endpoint, new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "b c" }, CancellationToken.None);
        _ = await http.ReadAsync(Endpoint, bearer: null, CancellationToken.None);
        _ = await http.InvokeAsync(Endpoint, "token", CancellationToken.None);
        _ = await http.SendJsonAsync(HttpMethod.Put, Endpoint, "token", new JsonObject { ["x"] = 1 }, CancellationToken.None);
        _ = await http.SendJsonAsync(HttpMethod.Delete, Endpoint, bearer: null, body: null, CancellationToken.None);

        Assert.Equal(200, status);
        Assert.Equal("Acme", WorkspaceProviderHttp.Text(body, "name"));
        Assert.Equal(["POST", "GET", "POST", "PUT", "DELETE"], provider.Requests.Select(r => r.Method.Method));
        Assert.Equal("b c", provider.Requests[0].Form()["a"]);
        Assert.Null(provider.Requests[1].Authorization);
        Assert.Equal(string.Empty, provider.Requests[2].Body);
        Assert.Equal("Bearer token", provider.Requests[2].Authorization);
        Assert.Equal(1, provider.Requests[3].Json().GetProperty("x").GetInt32());
        Assert.Equal(string.Empty, provider.Requests[4].Body);
    }

    [Fact]
    public async Task ABodyThatIsNotJson_CarriesNoDetail()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer("<html>"));

        var (status, body) = await new WorkspaceProviderHttp(provider).ReadAsync(Endpoint, bearer: null, CancellationToken.None);

        Assert.Equal(200, status);
        Assert.Equal(JsonValueKind.Undefined, body.ValueKind);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UnreachableOrSlow_HasStatusZero(bool slow)
    {
        Exception failure = slow ? new TaskCanceledException("slow") : new HttpRequestException("down");
        using var provider = new ScriptedProviderHandler(_ => throw failure);

        var (status, body) = await new WorkspaceProviderHttp(provider).ReadAsync(Endpoint, bearer: null, CancellationToken.None);

        Assert.Equal(0, status);
        Assert.Equal(JsonValueKind.Undefined, body.ValueKind);
    }

    [Fact]
    public async Task ACancelledCaller_IsNotReportedAsUnreachable()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer("{}"));
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new WorkspaceProviderHttp(provider).ReadAsync(Endpoint, bearer: null, cancellation.Token));

        Assert.Empty(provider.Requests);
    }
}
